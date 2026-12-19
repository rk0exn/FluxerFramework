using System;
using System.Collections.Generic;
using System.Net;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;

namespace FluxerFramework.Tests;

public class InteropClientAndTransportTests
{
    [Fact]
    public async Task ClientBindingChecksReferenceAccountTypeAndCancellationWithoutLoggingIn()
    {
        var source = Substitute.For<Discord.IDiscordClient>();
        var target = Substitute.For<FluxerFramework.IDiscordClient>();
        var originalUser = Substitute.For<Discord.ISelfUser>();
        var targetUser = Substitute.For<FluxerFramework.ISelfUser>();
        originalUser.Id.Returns(1UL); targetUser.Id.Returns(10UL);
        source.CurrentUser.Returns(originalUser); target.CurrentUser.Returns(targetUser);
        var ids = Ids(new Dictionary<ulong, ulong> { [1] = 10 });
        var binding = new FluxerClientBinding(source, target, ids);
        Assert.Same(target, await source.ToFluxer(binding));
        targetUser.Id.Returns(11UL);
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(binding));
        await Assert.ThrowsAsync<FluxerMappingException>(() => Substitute.For<Discord.IDiscordClient>().ToFluxer(binding));
        targetUser.Id.Returns(10UL);
        using var canceled = new CancellationTokenSource(); canceled.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => source.ToFluxer(binding, new FluxerFramework.RequestOptions { CancelToken = canceled.Token }));
        await Assert.ThrowsAsync<ArgumentNullException>(() => source.ToFluxer((FluxerClientBinding)null));
    }

    [Fact]
    public async Task StandardClientBindingsPreserveSocketKindAndItsRestFacade()
    {
        using var source = new Discord.WebSocket.DiscordSocketClient();
        using var target = new FluxerFramework.WebSocket.DiscordSocketClient(new() { DisplayInitialLog = false });
        var binding = new FluxerClientBinding(source, target, Ids());
        Assert.Same(target, await source.ToFluxer(binding));
        Assert.Same(target.Rest, await source.Rest.ToFluxer(binding));
        using var wrong = new FluxerFramework.Rest.DiscordRestClient(new() { DisplayInitialLog = false });
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(new FluxerClientBinding(source, wrong, Ids())));
        target.Dispose();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => source.ToFluxer(binding));
        await Assert.ThrowsAsync<ObjectDisposedException>(() => source.Rest.ToFluxer(binding));
    }

    [Fact]
    public async Task RestAdapterTransfersResponseAndBorrowsUploadsWithoutClosingTheirStreams()
    {
        var source = Substitute.For<Discord.Net.Rest.IRestClient>();
        using var upload = new MemoryStream(new byte[] { 1, 2, 3 });
        var response = new MemoryStream(new byte[] { 4, 5 });
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["x-test"] = "before" };
        IReadOnlyDictionary<string, object> received = null;
        source.SendAsync("POST", "path", Arg.Any<IReadOnlyDictionary<string, object>>(), Arg.Any<CancellationToken>(), false, null, null)
            .Returns(call =>
            {
                received = call.ArgAt<IReadOnlyDictionary<string, object>>(2);
                ((Stream)received["upload"]).Dispose();
                return Task.FromResult(new Discord.Net.Rest.RestResponse(HttpStatusCode.OK, headers, response));
            });
        Assert.Throws<ArgumentException>(() => source.ToFluxer(false));
        var target = source.ToFluxer(true);
        var data = new byte[] { 9 };
        var result = await target.SendAsync("POST", "path", new Dictionary<string, object> { ["upload"] = upload, ["bytes"] = data }, default);
        Assert.True(upload.CanRead);
        Assert.Same(response, result.Stream);
        Assert.NotSame(data, received["bytes"]);
        headers["x-test"] = "changed";
        Assert.Equal("before", result.Headers["X-TEST"]);
        target.Dispose(); target.Dispose();
        source.DidNotReceive().Dispose();
        Assert.Throws<ObjectDisposedException>(() => target.SetHeader("x", "v"));
        result.Stream.Dispose();
    }

    [Fact]
    public void StandardRestAdapterRetainsHttpSettingsWithAnIndependentWrapperLifetime()
    {
        using var source = Discord.Net.Rest.DefaultRestClientProvider.Instance("https://example.invalid/");
        source.SetHeader("x-test", "before");
        var target = source.ToFluxer(true);
        target.SetHeader("x-test", "after");
        target.Dispose();
        Assert.Throws<ObjectDisposedException>(() => target.SetHeader("x-test", "closed"));
        source.SetHeader("x-test", "source still alive");
        var owned = source.ToFluxer(true, leaveOpen: false);
        owned.Dispose(); owned.Dispose();
        Assert.Throws<ObjectDisposedException>(() => source.ToFluxer(true));
    }

    [Fact]
    public void ProviderFactoriesAreLazyAndFactoryProductsAreOwnedByTheirAdapters()
    {
        var source = Substitute.For<Discord.Net.Rest.IRestClient>();
        var calls = 0;
        Discord.Net.Rest.RestClientProvider provider = url => { calls++; Assert.Equal("https://target.test/api/", url); return source; };
        var target = provider.ToFluxer(true);
        Assert.Equal(0, calls);
        using (var instance = target("https://target.test/api/")) { Assert.Equal(1, calls); }
        source.Received(1).Dispose();
        Discord.Net.Udp.UdpSocketProvider udpProvider = () => null;
        Assert.Throws<FluxerMappingException>(() => udpProvider.ToFluxer(true)());
    }

    [Fact]
    public async Task SocketAndUdpEventsReachEveryHandlerAndDetachOnDispose()
    {
        var source = new TestSocket();
        var target = source.ToFluxer(true);
        var order = new List<string>();
        target.TextMessage += text => { order.Add("one:" + text); return Task.CompletedTask; };
        target.TextMessage += text => { order.Add("two:" + text); return Task.CompletedTask; };
        Exception closed = null;
        target.Closed += error => { closed = error; return Task.CompletedTask; };
        await source.Emit("data");
        Assert.Equal(new[] { "one:data", "two:data" }, order);
        var originalError = new Discord.Net.WebSocketClosedException(1006, "closed");
        await source.Close(originalError);
        Assert.Same(originalError, Assert.IsType<FluxerFramework.Net.WebSocketClosedException>(closed).InnerException);
        target.Dispose();
        await source.Emit("ignored");
        Assert.Equal(2, order.Count);
        Assert.Equal(0, source.Disposals);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => target.ConnectAsync("https://target.test"));
        var udp = Substitute.For<Discord.Net.Udp.IUdpSocket>();
        var convertedUdp = udp.ToFluxer(true, leaveOpen: false);
        var count = 0;
        convertedUdp.ReceivedDatagram += (_, _, size) => { count += size; return Task.CompletedTask; };
        udp.ReceivedDatagram += Raise.Event<Func<byte[], int, int, Task>>(new byte[] { 1, 2 }, 0, 2);
        Assert.Equal(2, count);
        convertedUdp.Dispose(); convertedUdp.Dispose();
        udp.Received(1).Dispose();
        udp.ReceivedDatagram += Raise.Event<Func<byte[], int, int, Task>>(new byte[] { 1 }, 0, 1);
        Assert.Equal(2, count);
    }

    private static FluxerIdMap Ids(IReadOnlyDictionary<ulong, ulong> users = null)
        => new(users ?? new Dictionary<ulong, ulong>(), new Dictionary<ulong, ulong>(), new Dictionary<ulong, ulong>(),
            new Dictionary<(ulong, ulong), ulong>());

    private sealed class TestSocket : Discord.Net.WebSockets.IWebSocketClient
    {
        public event Func<byte[], int, int, Task> BinaryMessage;
        public event Func<string, Task> TextMessage;
        public event Func<Exception, Task> Closed;
        public int Disposals;
        public Task Emit(string text) => TextMessage?.Invoke(text) ?? Task.CompletedTask;
        public Task Close(Exception exception) => Closed?.Invoke(exception) ?? Task.CompletedTask;
        public void SetHeader(string key, string value) { }
        public void SetCancelToken(CancellationToken token) { }
        public Task ConnectAsync(string host) => Task.CompletedTask;
        public Task DisconnectAsync(int code = 1000) => Task.CompletedTask;
        public Task SendAsync(byte[] bytes, int offset, int count, bool text) => BinaryMessage?.Invoke(bytes, offset, count) ?? Task.CompletedTask;
        public void Dispose() => Disposals++;
    }
}
