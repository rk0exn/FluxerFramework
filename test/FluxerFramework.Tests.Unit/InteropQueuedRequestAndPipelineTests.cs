using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using DQ = Discord.Net.Queue;
using FQ = FluxerFramework.Net.Queue;

namespace FluxerFramework.Tests;

public sealed class InteropQueuedRequestAndPipelineTests
{
    [Fact]
    public async Task RestRequestPreservesDeadlineAndTransfersCompletionWhileRebindingItsTransportAndEndpoint()
    {
        var originalClient = Substitute.For<Discord.Net.Rest.IRestClient>();
        var destination = new RecordingRestClient();
        using var cancellation = new CancellationTokenSource();
        var originalOptions = new Discord.RequestOptions
        {
            Timeout = 12345,
            CancelToken = cancellation.Token,
            RetryMode = Discord.RetryMode.Retry502,
            AuditLogReason = "reason",
            UseSystemClock = false
        };
        SourceHeaderOnly(originalOptions) = true;
        var originalHeaderValues = new List<string> { "first", "second" };
        SourceHeaders(originalOptions).Add("x-example", originalHeaderValues);
        var original = new DQ.RestRequest(originalClient, "GET", "old/channels/1", originalOptions);
        var mapping = RestMapping(originalClient, destination);

        var converted = original.ToFluxer(mapping);
        Assert.IsType<FQ.RestRequest>(converted);
        Assert.Same(destination, converted.Client);
        Assert.Equal("new/channels/10", converted.Endpoint);
        Assert.Equal("GET", converted.Method);
        Assert.Equal(original.TimeoutAt, converted.TimeoutAt);
        Assert.Same(original.Promise, converted.Promise);
        Assert.NotSame(originalOptions, converted.Options);
        Assert.Equal(12345, converted.Options.Timeout);
        Assert.Equal(cancellation.Token, converted.Options.CancelToken);
        Assert.Equal(FluxerFramework.RetryMode.Retry502, converted.Options.RetryMode);
        Assert.False(converted.Options.UseSystemClock);
        Assert.True(converted.Options.HeaderOnly);
        originalHeaderValues.Add("later");
        Assert.Equal(new[] { "first", "second" }, converted.Options.RequestHeaders["x-example"]);
        Assert.Equal(0, destination.Requests);
        Assert.Empty(originalClient.ReceivedCalls());

        var response = await converted.SendAsync();
        Assert.Equal(1, destination.Requests);
        Assert.Equal("new/channels/10", destination.Endpoint);
        Assert.Equal("GET", destination.Method);
        Assert.Equal(cancellation.Token, destination.Cancellation);
        Assert.True(destination.HeaderOnly);
        Assert.Equal("reason", destination.Reason);
        Assert.Equal(new[] { "first", "second" }, destination.Headers["x-example"]);
        Assert.Empty(originalClient.ReceivedCalls());

        using var completedStream = new MemoryStream(new byte[] { 4, 5 });
        converted.Promise.SetResult(completedStream);
        Assert.Same(completedStream, await original.Promise.Task);
        Assert.False(converted.Promise.TrySetResult(response.Stream));
    }

    [Fact]
    public async Task JsonRequestDispatchPreservesConcreteTypeAndRequiresAnExplicitPayloadMapping()
    {
        var originalClient = Substitute.For<Discord.Net.Rest.IRestClient>();
        var destination = new RecordingRestClient();
        var originalOptions = new Discord.RequestOptions();
        SourceHeaders(originalOptions).Add("x-json", new[] { "json-header" });
        var original = new DQ.JsonRestRequest(originalClient, "POST", "old/channels/1", "{\"channel_id\":\"1\"}", originalOptions);
        var mapping = new FluxerQueuedRequestMapping
        {
            TransferCompletion = true,
            RestClient = client => ReferenceEquals(client, originalClient) ? destination : throw new InvalidOperationException(),
            Endpoint = endpoint => endpoint.Replace("old/", "new/").Replace("/1", "/10"),
            Json = json => json.Replace("\"1\"", "\"10\"")
        };
        DQ.RestRequest originalBase = original;
        Discord.Net.IRequest originalInterface = original;
        var converted = Assert.IsType<FQ.JsonRestRequest>(originalBase.ToFluxer(mapping));
        var viaInterface = Assert.IsType<FQ.JsonRestRequest>(originalInterface.ToFluxer(mapping));
        Assert.Equal("{\"channel_id\":\"10\"}", converted.Json);
        Assert.Equal(original.TimeoutAt, converted.TimeoutAt);
        Assert.Same(original.Promise, converted.Promise);
        Assert.Same(original.Promise, viaInterface.Promise);
        Assert.Equal(0, destination.Requests);
        await converted.SendAsync();
        Assert.Equal(converted.Json, destination.Json);
        Assert.Equal("new/channels/10", destination.Endpoint);
        Assert.Equal(new[] { "json-header" }, destination.Headers["x-json"]);
        Assert.Empty(originalClient.ReceivedCalls());
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(RestMapping(originalClient, destination)));
    }

    [Fact]
    public async Task MultipartRequestCopiesContainersAndUsesKeyedFileMetadataWithoutTransferringUploadOwnership()
    {
        var originalClient = Substitute.For<Discord.Net.Rest.IRestClient>();
        var destination = new RecordingRestClient();
        using var upload = new MemoryStream(new byte[] { 1, 2, 3 });
        using var bareStream = new MemoryStream(new byte[] { 6, 7 });
        var originalBytes = new byte[] { 8, 9 };
        var opaqueFile = new object();
        var originalValues = new Dictionary<string, object>
        {
            ["text"] = "payload",
            ["bytes"] = originalBytes,
            ["stream"] = bareStream,
            ["files[0]"] = opaqueFile
        };
        var originalOptions = new Discord.RequestOptions();
        SourceHeaders(originalOptions).Add("x-multipart", new[] { "multipart-header" });
        var original = new DQ.MultipartRestRequest(originalClient, "POST", "old/channels/1", originalValues, originalOptions);
        var mapping = new FluxerQueuedRequestMapping
        {
            TransferCompletion = true,
            RestClient = _ => destination,
            Endpoint = _ => "new/channels/10",
            MultipartValue = (key, value) => key == "files[0]"
                ? ReferenceEquals(value, opaqueFile) ? new FluxerMultipartValue(upload, "sample.bin", "application/octet-stream") : throw new InvalidOperationException()
                : value
        };
        var converted = Assert.IsType<FQ.MultipartRestRequest>(((Discord.Net.IRequest)original).ToFluxer(mapping));
        Assert.Same(original.Promise, converted.Promise);
        Assert.Equal(original.TimeoutAt, converted.TimeoutAt);
        Assert.NotSame(originalValues, converted.MultipartParams);
        Assert.NotSame(originalBytes, converted.MultipartParams["bytes"]);
        originalBytes[0] = 99;
        originalValues["text"] = "changed";
        Assert.Equal("payload", converted.MultipartParams["text"]);
        Assert.Equal(new byte[] { 8, 9 }, Assert.IsType<byte[]>(converted.MultipartParams["bytes"]));
        Assert.Same(bareStream, converted.MultipartParams["stream"]);
        var targetFile = Assert.IsType<FluxerFramework.Net.Rest.MultipartFile>(converted.MultipartParams["files[0]"]);
        Assert.Same(upload, targetFile.Stream);
        Assert.Equal("sample.bin", targetFile.Filename);
        Assert.Equal("application/octet-stream", targetFile.ContentType);
        Assert.Equal(0, destination.Requests);
        await converted.SendAsync();
        Assert.Same(converted.MultipartParams, destination.Multipart);
        Assert.Equal(new[] { "multipart-header" }, destination.Headers["x-multipart"]);
        Assert.True(upload.CanRead);
        Assert.True(bareStream.CanRead);
        Assert.Empty(originalClient.ReceivedCalls());
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(RestMapping(originalClient, destination)));
    }

    [Fact]
    public async Task WebSocketRequestClonesMappedBytesAndKeepsBothCancellationTokensAndCompletion()
    {
        var originalClient = Substitute.For<Discord.Net.WebSockets.IWebSocketClient>();
        var destination = Substitute.For<FluxerFramework.Net.WebSockets.IWebSocketClient>();
        destination.SendAsync(Arg.Any<byte[]>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>()).Returns(Task.CompletedTask);
        using var optionCancellation = new CancellationTokenSource();
        using var queueCancellation = new CancellationTokenSource();
        var options = new Discord.RequestOptions { Timeout = 4321, CancelToken = optionCancellation.Token };
        var original = new DQ.WebSocketRequest(originalClient, new byte[] { 1, 2 }, true, true, options);
        SourceQueueCancellation(original) = queueCancellation.Token;
        var payload = new byte[] { 10, 20, 30 };
        var mapping = new FluxerQueuedRequestMapping
        {
            TransferCompletion = true,
            WebSocketClient = client => ReferenceEquals(client, originalClient) ? destination : throw new InvalidOperationException(),
            WebSocketData = bytes =>
            {
                Assert.Equal(new byte[] { 1, 2 }, bytes.ToArray());
                return payload;
            }
        };
        var converted = Assert.IsType<FQ.WebSocketRequest>(((Discord.Net.IRequest)original).ToFluxer(mapping));
        Assert.Same(destination, converted.Client);
        Assert.NotSame(payload, converted.Data);
        payload[0] = 99;
        Assert.Equal(new byte[] { 10, 20, 30 }, converted.Data);
        Assert.Equal(original.TimeoutAt, converted.TimeoutAt);
        Assert.Equal(optionCancellation.Token, converted.Options.CancelToken);
        Assert.Equal(queueCancellation.Token, converted.CancelToken);
        Assert.True(converted.IsText);
        Assert.True(converted.IgnoreLimit);
        Assert.Same(original.Promise, converted.Promise);
        Assert.Empty(originalClient.ReceivedCalls());
        Assert.Empty(destination.ReceivedCalls());
        await converted.SendAsync();
        await destination.Received(1).SendAsync(converted.Data, 0, 3, true);
        Assert.Empty(originalClient.ReceivedCalls());
        queueCancellation.Cancel();
        converted.Promise.SetCanceled(queueCancellation.Token);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => original.Promise.Task);
    }

    [Fact]
    public void QueuedRequestConversionRejectsImplicitOwnershipMissingComponentsUnknownRequestsAndNulls()
    {
        var originalClient = Substitute.For<Discord.Net.Rest.IRestClient>();
        var destination = new RecordingRestClient();
        var original = new DQ.RestRequest(originalClient, "GET", "old/channels/1", new Discord.RequestOptions());
        Assert.Throws<ArgumentNullException>(() => original.ToFluxer((FluxerQueuedRequestMapping)null));
        Assert.Throws<ArgumentException>(() => original.ToFluxer(new FluxerQueuedRequestMapping()));
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(new FluxerQueuedRequestMapping { TransferCompletion = true }));
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(new FluxerQueuedRequestMapping { TransferCompletion = true, RestClient = _ => destination }));
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(new FluxerQueuedRequestMapping { TransferCompletion = true, RestClient = _ => null, Endpoint = _ => "target" }));
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(new FluxerQueuedRequestMapping { TransferCompletion = true, RestClient = _ => destination, Endpoint = _ => null }));
        Assert.Throws<ArgumentNullException>(() => ((DQ.RestRequest)null).ToFluxer(RestMapping(originalClient, destination)));
        Assert.Throws<ArgumentNullException>(() => ((DQ.JsonRestRequest)null).ToFluxer(RestMapping(originalClient, destination)));
        Assert.Throws<ArgumentNullException>(() => ((DQ.MultipartRestRequest)null).ToFluxer(RestMapping(originalClient, destination)));
        Assert.Throws<ArgumentNullException>(() => ((DQ.WebSocketRequest)null).ToFluxer(RestMapping(originalClient, destination)));
        Assert.Throws<ArgumentNullException>(() => ((Discord.Net.IRequest)null).ToFluxer(RestMapping(originalClient, destination)));
        Assert.Throws<NotSupportedException>(() => Substitute.For<Discord.Net.IRequest>().ToFluxer(RestMapping(originalClient, destination)));
        var custom = new CustomRestRequest(originalClient);
        Assert.Throws<NotSupportedException>(() => custom.ToFluxer(RestMapping(originalClient, destination)));
        var socket = new DQ.WebSocketRequest(Substitute.For<Discord.Net.WebSockets.IWebSocketClient>(), new byte[] { 1 }, false, false, new Discord.RequestOptions());
        Assert.Throws<FluxerMappingException>(() => socket.ToFluxer(new FluxerQueuedRequestMapping { TransferCompletion = true }));
        Assert.Throws<FluxerMappingException>(() => socket.ToFluxer(new FluxerQueuedRequestMapping { TransferCompletion = true, WebSocketClient = _ => Substitute.For<FluxerFramework.Net.WebSockets.IWebSocketClient>() }));
        Assert.Throws<FluxerMappingException>(() => socket.ToFluxer(new FluxerQueuedRequestMapping { TransferCompletion = true, WebSocketClient = _ => Substitute.For<FluxerFramework.Net.WebSockets.IWebSocketClient>(), WebSocketData = _ => null }));
        Assert.Empty(originalClient.ReceivedCalls());
        Assert.Equal(0, destination.Requests);
    }

    [Fact]
    public async Task PipelineBindingSelectsAnIndependentInputWithoutCopyingQueuedFramesOrChangingLifetimes()
    {
        using var original = new Discord.Audio.Streams.InputStream();
        using var destination = new FluxerFramework.Audio.Streams.InputStream();
        original.WriteHeader(7, 11, true);
        await original.WriteAsync(new byte[] { 1, 2 }, 0, 2, CancellationToken.None);
        var binding = new FluxerAudioPipelineBinding(original, destination);
        Assert.Same(original, binding.Original);
        Assert.Same(destination, binding.Target);
        Assert.Same(destination, original.ToFluxer(binding));
        Assert.Equal(1, original.AvailableFrames);
        Assert.Equal(0, destination.AvailableFrames);
        destination.WriteHeader(17, 21, false);
        await destination.WriteAsync(new byte[] { 3, 4, 5 }, 0, 3, CancellationToken.None);
        Assert.Equal(1, original.AvailableFrames);
        Assert.True(destination.TryReadFrame(default, out var targetFrame));
        Assert.Equal((ushort)17, targetFrame.Sequence);
        Assert.Equal(new byte[] { 3, 4, 5 }, targetFrame.Payload);
        Assert.True(original.TryReadFrame(default, out var sourceFrame));
        Assert.Equal((ushort)7, sourceFrame.Sequence);
        Assert.True(sourceFrame.Missed);
        Assert.Equal(new byte[] { 1, 2 }, sourceFrame.Payload);
        original.Dispose();
        Assert.True(destination.CanRead);
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(binding));
    }

    [Fact]
    public async Task ConcreteRtpBindingsUseTheDestinationsOwnDownstreamAndPacketConfiguration()
    {
        using var originalReadInput = new Discord.Audio.Streams.InputStream();
        using var destinationReadInput = new FluxerFramework.Audio.Streams.InputStream();
        using var originalRead = new Discord.Audio.Streams.RTPReadStream(originalReadInput);
        using var destinationRead = new FluxerFramework.Audio.Streams.RTPReadStream(destinationReadInput);
        var convertedRead = originalRead.ToFluxer(new FluxerAudioPipelineBinding(originalRead, destinationRead));
        Assert.Same(destinationRead, convertedRead);
        var packet = new byte[] { 0x80, 0x78, 0, 3, 0, 0, 0, 5, 0, 0, 0, 9, 10, 11 };
        await convertedRead.WriteAsync(packet, 0, packet.Length, CancellationToken.None);
        Assert.Equal(0, originalReadInput.AvailableFrames);
        Assert.True(destinationReadInput.TryReadFrame(default, out var decoded));
        Assert.Equal((ushort)3, decoded.Sequence);
        Assert.Equal(5U, decoded.Timestamp);
        Assert.Equal(new byte[] { 10, 11 }, decoded.Payload);

        using var originalWriteInput = new Discord.Audio.Streams.InputStream();
        using var destinationWriteInput = new FluxerFramework.Audio.Streams.InputStream();
        using var originalWrite = new Discord.Audio.Streams.RTPWriteStream(originalWriteInput, 9);
        using var destinationWrite = new FluxerFramework.Audio.Streams.RTPWriteStream(destinationWriteInput, 95);
        var convertedWrite = originalWrite.ToFluxer(new FluxerAudioPipelineBinding(originalWrite, destinationWrite));
        Assert.Same(destinationWrite, convertedWrite);
        convertedWrite.WriteHeader(17, 32, false);
        await convertedWrite.WriteAsync(new byte[] { 7, 8 }, 0, 2, CancellationToken.None);
        Assert.Equal(0, originalWriteInput.AvailableFrames);
        Assert.True(destinationWriteInput.TryReadFrame(default, out var encoded));
        Assert.Equal(new byte[] { 0, 0, 0, 95 }, encoded.Payload[8..12]);
        Assert.Equal(new byte[] { 7, 8 }, encoded.Payload[12..]);
    }

    [Fact]
    public void PipelineBindingRequiresTheExactOriginalAndMatchingStandardConcreteCapabilities()
    {
        using var original = new Discord.Audio.Streams.InputStream();
        using var otherOriginal = new Discord.Audio.Streams.InputStream();
        using var destination = new FluxerFramework.Audio.Streams.InputStream();
        var binding = new FluxerAudioPipelineBinding(original, destination);
        Assert.Throws<FluxerMappingException>(() => otherOriginal.ToFluxer(binding));
        Assert.Throws<ArgumentNullException>(() => original.ToFluxer((FluxerAudioPipelineBinding)null));
        Assert.Throws<ArgumentNullException>(() => ((Discord.Audio.Streams.InputStream)null).ToFluxer(binding));
        Assert.Throws<ArgumentNullException>(() => new FluxerAudioPipelineBinding(null, destination));
        Assert.Throws<ArgumentNullException>(() => new FluxerAudioPipelineBinding(original, null));
        using var mismatched = new FluxerFramework.Audio.Streams.RTPReadStream(new FluxerFramework.Audio.Streams.InputStream());
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(new FluxerAudioPipelineBinding(original, mismatched)));
        using var customOriginal = new CustomInputStream();
        Assert.Throws<FluxerMappingException>(() => customOriginal.ToFluxer(new FluxerAudioPipelineBinding(customOriginal, destination)));
        using var customDestination = new CustomTargetInputStream();
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(new FluxerAudioPipelineBinding(original, customDestination)));
        destination.Dispose();
        Assert.Throws<FluxerMappingException>(() => original.ToFluxer(binding));
        Assert.True(original.CanRead);
    }

    private static FluxerQueuedRequestMapping RestMapping(Discord.Net.Rest.IRestClient original, RecordingRestClient target)
        => new()
        {
            TransferCompletion = true,
            RestClient = client => ReferenceEquals(client, original) ? target : throw new InvalidOperationException(),
            Endpoint = endpoint => endpoint.Replace("old/", "new/").Replace("/1", "/10")
        };

    private sealed class CustomRestRequest(Discord.Net.Rest.IRestClient client)
        : DQ.RestRequest(client, "GET", "custom", new Discord.RequestOptions()) { }
    private sealed class CustomInputStream : Discord.Audio.Streams.InputStream { }
    private sealed class CustomTargetInputStream : FluxerFramework.Audio.Streams.InputStream { }

    private sealed class RecordingRestClient : FluxerFramework.Net.Rest.IRestClient
    {
        public int Requests;
        public string Method;
        public string Endpoint;
        public string Json;
        public IReadOnlyDictionary<string, object> Multipart;
        public CancellationToken Cancellation;
        public bool HeaderOnly;
        public string Reason;
        public Dictionary<string, IEnumerable<string>> Headers;
        public void SetHeader(string key, string value) => throw new InvalidOperationException("No transport configuration is needed in these tests.");
        public void SetCancelToken(CancellationToken token) => throw new InvalidOperationException("No transport configuration is needed in these tests.");
        public Task<FluxerFramework.Net.Rest.RestResponse> SendAsync(string method, string endpoint, CancellationToken token, bool headerOnly = false, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
            => Record(method, endpoint, token, headerOnly, reason, requestHeaders);
        public Task<FluxerFramework.Net.Rest.RestResponse> SendAsync(string method, string endpoint, string json, CancellationToken token, bool headerOnly = false, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
        {
            Json = json;
            return Record(method, endpoint, token, headerOnly, reason, requestHeaders);
        }
        public Task<FluxerFramework.Net.Rest.RestResponse> SendAsync(string method, string endpoint, IReadOnlyDictionary<string, object> values, CancellationToken token,
            bool headerOnly = false, string reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
        {
            Multipart = values;
            return Record(method, endpoint, token, headerOnly, reason, requestHeaders);
        }
        private Task<FluxerFramework.Net.Rest.RestResponse> Record(string method, string endpoint, CancellationToken token, bool headerOnly, string reason,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders)
        {
            Requests++;
            Method = method;
            Endpoint = endpoint;
            Cancellation = token;
            HeaderOnly = headerOnly;
            Reason = reason;
            Headers = requestHeaders is null ? new() : new(requestHeaders);
            return Task.FromResult(new FluxerFramework.Net.Rest.RestResponse(HttpStatusCode.OK, new Dictionary<string, string>(), Stream.Null));
        }
        public void Dispose() => throw new InvalidOperationException("Converting a request must not dispose its explicit target transport.");
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RequestHeaders>k__BackingField")]
    private static extern ref IDictionary<string, IEnumerable<string>> SourceHeaders(Discord.RequestOptions value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<HeaderOnly>k__BackingField")]
    private static extern ref bool SourceHeaderOnly(Discord.RequestOptions value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CancelToken>k__BackingField")]
    private static extern ref CancellationToken SourceQueueCancellation(DQ.WebSocketRequest value);
}
