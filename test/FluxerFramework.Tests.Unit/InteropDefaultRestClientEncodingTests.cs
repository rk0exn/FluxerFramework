using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class InteropDefaultRestClientEncodingTests
{
    [Fact]
    public async Task BuiltInAdapterUsesTheConfiguredHttpClientAndTargetEncodersWithoutClosingBorrowedUploadsOrResponsesEarly()
    {
        using var source = Discord.Net.Rest.DefaultRestClientProvider.Instance("https://offline.invalid/api/");
        var handler = new RecordingHandler();
        var configuredHttp = new HttpClient(handler);
        configuredHttp.DefaultRequestHeaders.Add("X-Configured", "preserved");
        SourceHttpClient(source).Dispose();
        SourceHttpClient(source) = configuredHttp;
        source.SetHeader("X-Source", "source-value");
        var target = source.ToFluxer(useOriginalTransport: true);
        var requestHeaders = new Dictionary<string, IEnumerable<string>> { ["X-Request"] = new[] { "one", "two" } };
        const string json = "{\"content\":\"日本語\"}";
        const string auditReason = "  更新理由\r\n検証  ";

        var jsonResponse = await target.SendAsync("POST", "channels/12/messages", json, CancellationToken.None,
            reason: auditReason, requestHeaders: requestHeaders);
        var jsonRequest = handler.Requests[0];
        Assert.Equal(HttpMethod.Post, jsonRequest.Method);
        Assert.Equal("https://offline.invalid/api/channels/12/messages", jsonRequest.Uri.AbsoluteUri);
        Assert.Equal("application/json; charset=utf-8", jsonRequest.ContentType);
        Assert.Equal(Encoding.UTF8.GetBytes(json), jsonRequest.Body);
        Assert.Equal(new[] { "preserved" }, jsonRequest.Headers["X-Configured"]);
        Assert.Equal(new[] { "source-value" }, jsonRequest.Headers["X-Source"]);
        Assert.Equal(new[] { "one", "two" }, jsonRequest.Headers["X-Request"]);
        Assert.Equal(new[] { "更新理由検証" }, jsonRequest.Headers["X-Audit-Log-Reason"]);
        Assert.Equal("response-1", jsonResponse.Headers["X-Reply"]);
        Assert.False(handler.Responses[0].Disposed);
        using (var responseBytes = new MemoryStream())
        {
            await jsonResponse.Stream.CopyToAsync(responseBytes);
            Assert.Equal(Encoding.UTF8.GetBytes("response-1"), responseBytes.ToArray());
        }
        jsonResponse.Stream.Dispose();
        jsonResponse.Stream.Dispose();
        Assert.True(handler.Responses[0].Disposed);
        Assert.Equal(1, handler.Responses[0].DisposeCalls);

        var uploadBytes = new byte[] { 0, 1, 127, 128, 255 };
        using var upload = new MemoryStream(uploadBytes);
        upload.Position = 2;
        var multipart = new Dictionary<string, object>
        {
            ["payload_json"] = json,
            ["files[0]"] = new FluxerFramework.Net.Rest.MultipartFile(upload, "sample.bin", "application/octet-stream")
        };
        var uploadResponse = await target.SendAsync("POST", "channels/12/messages", multipart, CancellationToken.None,
            reason: auditReason, requestHeaders: requestHeaders);
        var uploadRequest = handler.Requests[1];
        Assert.StartsWith("multipart/form-data; boundary=", uploadRequest.ContentType);
        Assert.Equal("https://offline.invalid/api/channels/12/messages", uploadRequest.Uri.AbsoluteUri);
        Assert.Equal(new[] { "更新理由検証" }, uploadRequest.Headers["X-Audit-Log-Reason"]);
        Assert.Equal(new[] { "one", "two" }, uploadRequest.Headers["X-Request"]);
        Assert.Equal(2, uploadRequest.Parts.Count);
        var jsonPart = Assert.Single(uploadRequest.Parts, part => part.Name == "payload_json");
        Assert.Equal(Encoding.UTF8.GetBytes(json), jsonPart.Body);
        Assert.Equal("text/plain; charset=utf-8", jsonPart.ContentType);
        var filePart = Assert.Single(uploadRequest.Parts, part => part.Name == "files[0]");
        Assert.Equal("sample.bin", filePart.FileName);
        Assert.Equal("application/octet-stream", filePart.ContentType);
        Assert.Equal(uploadBytes, filePart.Body);
        Assert.True(upload.CanRead);
        Assert.False(handler.Responses[1].Disposed);
        uploadResponse.Stream.Dispose();
        Assert.True(handler.Responses[1].Disposed);
        Assert.True(upload.CanRead);

        target.Dispose();
        Assert.Equal(0, handler.DisposeCalls);
        source.SetHeader("X-Still-Open", "yes");
        var owner = source.ToFluxer(useOriginalTransport: true, leaveOpen: false);
        owner.Dispose();
        owner.Dispose();
        Assert.Equal(1, handler.DisposeCalls);
        Assert.Throws<ObjectDisposedException>(() => source.ToFluxer(useOriginalTransport: true));
        Assert.Equal(2, handler.Requests.Count);
    }

    private sealed class RecordedRequest
    {
        public HttpMethod Method;
        public Uri Uri;
        public string ContentType;
        public byte[] Body;
        public Dictionary<string, string[]> Headers;
        public List<RecordedPart> Parts = new();
    }

    private sealed class RecordedPart
    {
        public string Name;
        public string FileName;
        public string ContentType;
        public byte[] Body;
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public List<RecordedRequest> Requests = new();
        public List<TrackedResponseContent> Responses = new();
        public int DisposeCalls;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var snapshot = new RecordedRequest
            {
                Method = request.Method,
                Uri = request.RequestUri,
                ContentType = request.Content?.Headers.ContentType?.ToString(),
                Body = request.Content is null ? Array.Empty<byte>() : await request.Content.ReadAsByteArrayAsync(cancellationToken),
                Headers = request.Headers.ToDictionary(header => header.Key, header => header.Value.ToArray(), StringComparer.OrdinalIgnoreCase)
            };
            if (request.Content is MultipartFormDataContent parts)
            {
                foreach (var part in parts)
                    snapshot.Parts.Add(new RecordedPart
                    {
                        Name = part.Headers.ContentDisposition?.Name?.Trim('"'),
                        FileName = part.Headers.ContentDisposition?.FileName?.Trim('"'),
                        ContentType = part.Headers.ContentType?.ToString(),
                        Body = await part.ReadAsByteArrayAsync(cancellationToken)
                    });
            }
            Requests.Add(snapshot);
            var content = new TrackedResponseContent(Encoding.UTF8.GetBytes("response-" + Requests.Count));
            Responses.Add(content);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
            response.Headers.Add("X-Reply", "response-" + Requests.Count);
            return response;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) DisposeCalls++;
            base.Dispose(disposing);
        }
    }

    private sealed class TrackedResponseContent(byte[] bytes) : HttpContent
    {
        public bool Disposed;
        public int DisposeCalls;
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
            => stream.WriteAsync(bytes, 0, bytes.Length);
        protected override bool TryComputeLength(out long length)
        {
            length = bytes.Length;
            return true;
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Disposed = true;
                DisposeCalls++;
            }
            base.Dispose(disposing);
        }
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_client")]
    private static extern ref HttpClient SourceHttpClient(
        [UnsafeAccessorType("Discord.Net.Rest.DefaultRestClient, Discord.Net.Rest")] object value);
}
