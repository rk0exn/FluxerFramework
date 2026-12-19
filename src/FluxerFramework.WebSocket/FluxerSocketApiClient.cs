using FluxerFramework.API.Gateway;
using FluxerFramework.Net.Queue;
using FluxerFramework.Net.Rest;
using FluxerFramework.Net.WebSockets;
using FluxerFramework.WebSocket;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GameModel = FluxerFramework.API.Game;

namespace FluxerFramework.API
{
    internal class DiscordSocketApiClient : DiscordRestApiClient
    {
        private const int MaxGatewayPayloadBytes = 16_384;

        public event Func<GatewayOpCode, Task> SentGatewayMessage { add { _sentGatewayMessageEvent.Add(value); } remove { _sentGatewayMessageEvent.Remove(value); } }
        private readonly AsyncEvent<Func<GatewayOpCode, Task>> _sentGatewayMessageEvent = new AsyncEvent<Func<GatewayOpCode, Task>>();
        public event Func<GatewayOpCode, int?, string, object, Task> ReceivedGatewayEvent { add { _receivedGatewayEvent.Add(value); } remove { _receivedGatewayEvent.Remove(value); } }
        private readonly AsyncEvent<Func<GatewayOpCode, int?, string, object, Task>> _receivedGatewayEvent = new AsyncEvent<Func<GatewayOpCode, int?, string, object, Task>>();

        public event Func<Exception, Task> Disconnected { add { _disconnectedEvent.Add(value); } remove { _disconnectedEvent.Remove(value); } }
        private readonly AsyncEvent<Func<Exception, Task>> _disconnectedEvent = new AsyncEvent<Func<Exception, Task>>();

        private readonly bool _isExplicitUrl;
        private CancellationTokenSource _connectCancelToken;
        private string _gatewayUrl;
        private string _resumeGatewayUrl;

        internal IWebSocketClient WebSocketClient { get; }

        public ConnectionState ConnectionState { get; private set; }

        /// <summary>
        ///     Sets the gateway URL used for identifies.
        /// </summary>
        /// <remarks>
        ///     If a custom URL is set, setting this property does nothing.
        /// </remarks>
        public string GatewayUrl
        {
            set
            {
                // Makes the sharded client not override the custom value.
                if (_isExplicitUrl)
                    return;

                _gatewayUrl = FormatGatewayUrl(value);
            }
        }

        /// <summary>
        ///     Sets the gateway URL used for resumes.
        /// </summary>
        public string ResumeGatewayUrl
        {
            set => _resumeGatewayUrl = FormatGatewayUrl(value);
        }

        public DiscordSocketApiClient(RestClientProvider restClientProvider, WebSocketProvider webSocketProvider, string userAgent,
            string url = null, RetryMode defaultRetryMode = RetryMode.AlwaysRetry, JsonSerializer serializer = null,
            bool useSystemClock = true, Func<IRateLimitInfo, Task> defaultRatelimitCallback = null, string instanceOrigin = "https://fluxer.app")
            : base(restClientProvider, userAgent, defaultRetryMode, serializer, useSystemClock, defaultRatelimitCallback, instanceOrigin)
        {
            _gatewayUrl = FormatGatewayUrl(url);
            if (url != null)
                _isExplicitUrl = true;
            WebSocketClient = webSocketProvider();
            //WebSocketClient.SetHeader("user-agent", DiscordConfig.UserAgent); (Causes issues in .NET Framework 4.6+)

            // This client negotiates uncompressed JSON. Custom WebSocket providers
            // may expose the UTF-8 bytes through their binary message callback.
            WebSocketClient.BinaryMessage += (data, index, count) => ReceiveFrameAsync(Encoding.UTF8.GetString(data, index, count));
            WebSocketClient.TextMessage += ReceiveFrameAsync;
            WebSocketClient.Closed += async ex =>
            {
#if DEBUG_PACKETS
                Console.WriteLine(ex);
#endif

                await DisconnectAsync().ConfigureAwait(false);
                await _disconnectedEvent.InvokeAsync(ex).ConfigureAwait(false);
            };
        }

        private Task ReceiveFrameAsync(string text)
        {
            var message = FluxerGatewayJson.DeserializeFrame(text);
            if (message == null)
                return Task.CompletedTask;

#if DEBUG_PACKETS
            Console.WriteLine(message.Type == "VOICE_SERVER_UPDATE"
                ? "<- Dispatch [VOICE_SERVER_UPDATE]: [REDACTED]"
                : $"<- {(GatewayOpCode)message.Operation} [{message.Type ?? "none"}] : {(message.Payload as Newtonsoft.Json.Linq.JToken)}");
#endif

            return _receivedGatewayEvent.InvokeAsync((GatewayOpCode)message.Operation, message.Sequence, message.Type, message.Payload);
        }

        internal override void Dispose(bool disposing)
        {
            if (!_isDisposed)
            {
                if (disposing)
                {
                    _connectCancelToken?.Dispose();
                    (WebSocketClient as IDisposable)?.Dispose();
                }
            }

            base.Dispose(disposing);
        }

        internal override ValueTask DisposeAsync(bool disposing)
        {
            if (!_isDisposed)
            {
                if (disposing)
                {
                    _connectCancelToken?.Dispose();
                    (WebSocketClient as IDisposable)?.Dispose();
                }
            }

            return base.DisposeAsync(disposing);
        }

        /// <summary>
        ///     Appends necessary query parameters to the specified gateway URL.
        /// </summary>
        private static string FormatGatewayUrl(string gatewayUrl)
        {
            if (gatewayUrl == null)
                return null;

            var builder = new UriBuilder(gatewayUrl);
            var query = new List<string>();
            foreach (var part in builder.Query.TrimStart('?').Split('&'))
            {
                if (string.IsNullOrEmpty(part)) continue;
                var key = part.Split('=')[0];
                if (key != "v" && key != "encoding" && key != "compress" && key != "stream") query.Add(part);
            }
            query.Add($"v={DiscordConfig.APIVersion}");
            query.Add("encoding=json");
            builder.Query = string.Join("&", query);
            return builder.Uri.ToString();
        }

        public async Task ConnectAsync()
        {
            await _stateLock.WaitAsync().ConfigureAwait(false);
            try
            {
                await ConnectInternalAsync().ConfigureAwait(false);
            }
            finally { _stateLock.Release(); }
        }
        /// <exception cref="InvalidOperationException">The client must be logged in before connecting.</exception>
        /// <exception cref="NotSupportedException">This client is not configured with WebSocket support.</exception>
        internal override async Task ConnectInternalAsync()
        {
            if (LoginState != LoginState.LoggedIn)
                throw new InvalidOperationException("The client must be logged in before connecting.");
            if (WebSocketClient == null)
                throw new NotSupportedException("This client is not configured with WebSocket support.");

            RequestQueue.ClearGatewayBuckets();

            ConnectionState = ConnectionState.Connecting;
            try
            {
                _connectCancelToken?.Dispose();
                _connectCancelToken = new CancellationTokenSource();
                if (WebSocketClient != null)
                    WebSocketClient.SetCancelToken(_connectCancelToken.Token);

                var gatewayUrl = _resumeGatewayUrl ?? _gatewayUrl ?? FormatGatewayUrl(DiscoveredGatewayUrl);

#if DEBUG_PACKETS
                Console.WriteLine("Connecting to gateway: " + gatewayUrl);
#endif

                await WebSocketClient.ConnectAsync(gatewayUrl).ConfigureAwait(false);

                ConnectionState = ConnectionState.Connected;
            }
            catch
            {
                await DisconnectInternalAsync().ConfigureAwait(false);
                throw;
            }
        }

        public async Task DisconnectAsync(Exception ex = null, bool preserveSession = false)
        {
            await _stateLock.WaitAsync().ConfigureAwait(false);
            try
            {
                await DisconnectInternalAsync(ex, preserveSession).ConfigureAwait(false);
            }
            finally { _stateLock.Release(); }
        }
        /// <exception cref="NotSupportedException">This client is not configured with WebSocket support.</exception>
        internal override Task DisconnectInternalAsync(Exception ex = null)
            => DisconnectInternalAsync(ex, preserveSession: false);

        private async Task DisconnectInternalAsync(Exception ex, bool preserveSession)
        {
            if (WebSocketClient == null)
                throw new NotSupportedException("This client is not configured with WebSocket support.");

            if (ConnectionState == ConnectionState.Disconnected)
                return;
            ConnectionState = ConnectionState.Disconnecting;

            if (preserveSession || ex is GatewayReconnectException)
                await WebSocketClient.DisconnectAsync(4000).ConfigureAwait(false);
            else
                await WebSocketClient.DisconnectAsync().ConfigureAwait(false);

            try
            {
                _connectCancelToken?.Cancel(false);
            }
            catch { }

            ConnectionState = ConnectionState.Disconnected;
        }

        #region Core
        public Task SendGatewayAsync(GatewayOpCode opCode, object payload, RequestOptions options = null)
            => SendGatewayInternalAsync(opCode, payload, options);
        private async Task SendGatewayInternalAsync(GatewayOpCode opCode, object payload, RequestOptions options)
        {
            CheckState();

            // Keep dynamically shaped or not-yet-migrated packets on the existing path.
            if (!FluxerGatewayJson.TrySerialize(opCode, payload, out byte[] bytes))
                bytes = Encoding.UTF8.GetBytes(SerializeJson(new SocketFrame { Operation = (int)opCode, Payload = payload }));

            if (bytes.Length > MaxGatewayPayloadBytes)
                throw new ArgumentException($"Fluxer Gateway payloads cannot exceed {MaxGatewayPayloadBytes} bytes.", nameof(payload));

            options.IsGatewayBucket = true;
            if (options.BucketId == null)
                options.BucketId = GatewayBucket.Get(GatewayBucketType.Unbucketed).Id;
            await RequestQueue.SendAsync(new WebSocketRequest(WebSocketClient, bytes, true, opCode == GatewayOpCode.Heartbeat, options)).ConfigureAwait(false);
            await _sentGatewayMessageEvent.InvokeAsync(opCode).ConfigureAwait(false);

#if DEBUG_PACKETS
            Console.WriteLine(opCode == GatewayOpCode.Identify || opCode == GatewayOpCode.Resume
                ? $"-> {opCode}: [REDACTED]" : $"-> {opCode}:\n{Encoding.UTF8.GetString(bytes)}");
#endif
        }

        public Task SendIdentifyAsync(int largeThreshold = 100, int shardID = 0, int totalShards = 1, GatewayIntents gatewayIntents = GatewayIntents.AllUnprivileged, (UserStatus, bool, long?, GameModel)? presence = null, RequestOptions options = null)
        {
            options = RequestOptions.CreateOrClone(options);
            var props = new Dictionary<string, object>
            {
                ["device"] = "FluxerFramework",
                ["os"] = Environment.OSVersion.Platform.ToString(),
                ["browser"] = "FluxerFramework",
                ["e2ee_capable"] = true
            };
            var msg = new IdentifyParams()
            {
                Token = AuthToken,
                Properties = props
            };
            if (totalShards > 1)
                msg.ShardingParams = new int[] { shardID, totalShards };

            options.BucketId = GatewayBucket.Get(GatewayBucketType.Identify).Id;

            if (presence.HasValue)
            {
                var game = presence.Value.Item4;
                msg.Presence = new PresenceUpdateParams
                {
                    Status = presence.Value.Item1,
                    IsAFK = presence.Value.Item2,
                    CustomStatus = game?.State.GetValueOrDefault() is string text && text.Length > 0
                        ? new CustomStatusParams { Text = text } : Optional<CustomStatusParams>.Unspecified
                };
            }

            return SendGatewayAsync(GatewayOpCode.Identify, msg, options: options);
        }

        public Task SendResumeAsync(string sessionId, int lastSeq, RequestOptions options = null)
        {
            options = RequestOptions.CreateOrClone(options);
            var msg = new ResumeParams()
            {
                Token = AuthToken,
                SessionId = sessionId,
                Sequence = lastSeq
            };
            return SendGatewayAsync(GatewayOpCode.Resume, msg, options: options);
        }

        public Task SendHeartbeatAsync(int? lastSeq, RequestOptions options = null)
        {
            options = RequestOptions.CreateOrClone(options);
            return SendGatewayAsync(GatewayOpCode.Heartbeat, lastSeq, options: options);
        }

        public Task SendPresenceUpdateAsync(UserStatus status, bool isAFK, long? since, GameModel game, bool updateCustomStatus = false, RequestOptions options = null)
        {
            options = RequestOptions.CreateOrClone(options);
            var args = new PresenceUpdateParams
            {
                Status = status,
                IsAFK = isAFK
            };
            if (updateCustomStatus)
                args.CustomStatus = game?.State.GetValueOrDefault() is string text && text.Length > 0
                    ? new CustomStatusParams { Text = text } : (CustomStatusParams)null;
            options.BucketId = GatewayBucket.Get(GatewayBucketType.PresenceUpdate).Id;
            return SendGatewayAsync(GatewayOpCode.PresenceUpdate, args, options: options);
        }

        public async Task SendRequestMembersAsync(IEnumerable<ulong> guildIds, RequestOptions options = null)
        {
            foreach (var guildId in guildIds)
            {
                var requestOptions = RequestOptions.CreateOrClone(options);
                await SendGatewayAsync(GatewayOpCode.RequestGuildMembers,
                    new RequestMembersParams { GuildId = guildId, Query = "", Limit = 0 }, options: requestOptions).ConfigureAwait(false);
            }
        }

        public Task SendVoiceStateUpdateAsync(ulong guildId, ulong? channelId, bool selfDeaf, bool selfMute, RequestOptions options = null)
        {
            var payload = new VoiceStateUpdateParams
            {
                GuildId = guildId,
                ChannelId = channelId,
                SelfDeaf = selfDeaf,
                SelfMute = selfMute
            };
            options = RequestOptions.CreateOrClone(options);
            return SendGatewayAsync(GatewayOpCode.VoiceStateUpdate, payload, options: options);
        }

        public Task SendVoiceStateUpdateAsync(VoiceStateUpdateParams payload, RequestOptions options = null)
        {
            options = RequestOptions.CreateOrClone(options);
            return SendGatewayAsync(GatewayOpCode.VoiceStateUpdate, payload, options: options);
        }

        #endregion
    }
}
