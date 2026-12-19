# FluxerFramework

[日本語](README.md) | **English**

> [!WARNING]
> FluxerFramework is **not distributed on NuGet.org**. Any package named `FluxerFramework` on NuGet.org or elsewhere is **not official and should be treated as fake**. Do not install it. Get the packages from [GitHub Releases](https://github.com/rk0exn/FluxerFramework/releases) or build them from this repository.
>
> Up to 1.0.1 this project was named **FluxerSharp**. The `FluxerSharp.*` packages on NuGet.org belong to another author and are unrelated.

![FluxerFramework](assets/branding/FluxerFramework.png)

FluxerFramework is an SDK for building Fluxer bots, based on the public API of Discord.NET **3.20.2**: move `using Discord.*` to `using FluxerFramework.*` to port a bot. Package names, assembly names and public namespaces are all `FluxerFramework.*`. Type names such as `DiscordSocketClient` are kept for source compatibility with the original library.

The target is **.NET SDK 10.0.403 / .NET 10.0.14**, `net10.0`. `global.json` allows any 10.0 SDK from 10.0.403 onward (`rollForward: latestFeature`). The current version is **1.0.2**. The packages carry no author signature. Types and runtime behavior of external assemblies, and feature differences on the service side, need the corresponding conversions and bindings.

## Build and verification

```powershell
dotnet build FluxerFramework.slnx -c Release
dotnet test test/FluxerFramework.Tests.Unit/FluxerFramework.Tests.Unit.csproj -c Release --no-build
dotnet test test/FluxerFramework.Tests.Mock/FluxerFramework.Tests.Mock.csproj -c Release --no-build
dotnet run --project test/FluxerFramework.Interop.Smoke/FluxerFramework.Interop.Smoke.csproj -c Release --no-build
dotnet run --project tools/FluxerFramework.CompatibilityAudit -c Release --no-build -- --require-targets --require-enums --require-attributes --require-converters --require-members
```

Regular .NET execution is the priority. On December 19, 2026, the mapping was checked for all 1,048 public types of the baseline and 9,670 public or protected declarations, including constructors, methods, accessors and fields. The 9 original sample projects built after changing only their target framework and SDK references, and, in C#, only their using declarations. See the [compatibility table](docs/COMPATIBILITY.md) for the scope of the comparison.

Results and warning counts for the build, unit tests, HTTP/Gateway mocks, Interop smoke and NativeAOT are summarized in the [validation record](docs/VALIDATION.md). The live bot record covers connecting to both servers, channel and role operations, search, two-way messaging, public threads, reactions, pins, audit logs, byte-exact attachments, webhooks, and PCM/Opus input with PCM reception between bots. Evidence from declaration checks, local tests and live service tests is kept separate.

The [polls guide](docs/guides/polls/polls.md) covers sending anonymous polls, when results are visible, and reading result notifications. Creating polls, fetching voters, and ending polls with result notifications were confirmed on both test servers. The legacy `HasPolls` value does not indicate availability.

## Starting a bot

```csharp
using FluxerFramework;
using FluxerFramework.WebSocket;

var token = Environment.GetEnvironmentVariable("FLUXER_BOT_TOKEN")
    ?? throw new InvalidOperationException("FLUXER_BOT_TOKEN is required.");
using var client = new DiscordSocketClient(new DiscordSocketConfig
{
    InstanceOrigin = "https://fluxer.app"
});
client.Log += log => { Console.WriteLine(log); return Task.CompletedTask; };
client.MessageReceived += async message =>
{
    if (!message.Author.IsBot && message.Content == "!ping")
        await message.Channel.SendMessageAsync("pong");
};
await client.LoginAsync(TokenType.Bot, token);
await client.StartAsync();
await Task.Delay(Timeout.Infinite);
```

A runnable example is in [Fluxer.PingBot](samples/Fluxer.PingBot/Program.cs). See the [sample list](samples/README.md) for how far the other samples work on Fluxer and which environment variables they need. Pass the token through an environment variable. For a self-hosted instance, change `InstanceOrigin`.

![FluxerFramework startup flow](docs/images/fluxerframework-startup.svg)

The SDK uses the API, Gateway and media URLs returned by `/.well-known/fluxer`. REST authenticates with the `Bot` prefix, and the Gateway uses the raw token. Discord Gateway intents are not sent. Links to images and messages also use the discovered instance settings.

## Discord.NET types from external libraries

For `Discord.*` types exposed by external assemblies, add `FluxerFramework.Interop` and `using FluxerFramework.Interop;`, then call `ToFluxer()`.

```csharp
using FluxerFramework.Interop;

Discord.EmbedBuilder source = GetEmbedFromExternalLibrary();
FluxerFramework.EmbedBuilder converted = source.ToFluxer();
```

In the declaration check of November 10, 2026, **all 1,048 public types** of the baseline have a matching Fluxer type, and **all 1,007 types** other than the 41 static types have a `ToFluxer` that takes the exact type or generic definition and returns the matching type. There are **1,059** declarations in total. They include conversions for 127 public enums and 81 attributes, and a type does not count as covered merely through a signature inherited from a base type.

Interop pins **all 7 dependencies** on the official `Discord.Net.Core`, `Rest`, `WebSocket`, `Commands`, `Interactions`, `Webhook` and `Dave` packages **to `[3.20.2]`**. It handles values, configuration, results and attributes, REST/Socket audit logs, incoming interaction data, the metadata graphs of commands, services and modals, and localization. Live entities are resolved to real objects through the target client and an ID mapping, with their concrete type, owner, membership and references verified.

The 1,059 declarations also include per-part mappings, bindings to independently initialized clients, audio pipelines and native handles, and bindings of runtime behavior on the target side. They do not imply automatic copying of the original token, session, event subscriptions, audio queues or encryption state. Adapters that use the original transport require `useOriginalTransport: true`. One type, a custom `IAuditLogInfoModel` implementation that exposes no state, is classified separately as a conversion contract on the application side.

`ToFluxer` never rewrites the method signatures, implementations or endpoints of external assemblies. External APIs that require Discord types need a matching adapter in the other direction. See the [Interop guide](src/FluxerFramework.Interop/README.md) for required arguments and ownership, and the [compatibility table](docs/COMPATIBILITY.md) for the classification of each type and the declaration gate.

## JSON and NativeAOT

![FluxerFramework runtime structure](docs/images/fluxerframework-runtime.svg)

The Newtonsoft.Json dependency has been removed from Core. JSON whose shape is known for certain, such as discovery, simple REST/Gateway entities, control packets and search, uses System.Text.Json source generation. The remaining paths fall back to the previous serializer so that unknown fields and complex models are not lost.

```powershell
dotnet publish test/FluxerFramework.NativeAot.Smoke/FluxerFramework.NativeAot.Smoke.csproj -c Release -r win-x64
./test/FluxerFramework.NativeAot.Smoke/bin/Release/net10.0/win-x64/publish/FluxerFramework.NativeAot.Smoke.exe
dotnet publish test/FluxerFramework.NativeAot.SocketSmoke/FluxerFramework.NativeAot.SocketSmoke.csproj -c Release -r win-x64
./test/FluxerFramework.NativeAot.SocketSmoke/bin/Release/net10.0/win-x64/publish/FluxerFramework.NativeAot.SocketSmoke.exe

dotnet publish test/FluxerFramework.NativeAot.InteropSmoke/FluxerFramework.NativeAot.InteropSmoke.csproj -c Release -r win-x64
./test/FluxerFramework.NativeAot.InteropSmoke/bin/Release/net10.0/win-x64/publish/FluxerFramework.NativeAot.InteropSmoke.exe
```

The Core check AOT-compiles all of Core with nothing trimmed and runs value operations. The Socket check disables System.Text.Json reflection and covers discovery, REST, Gateway control, READY for DMs and groups, messages, reactions and more over local HTTP/WebSocket servers. The Interop check covers values and internal accessors, plus a limited service-graph conversion and Commands execution with integer readers. See the [validation record](docs/VALIDATION.md) for publish and run results, analyzer warnings and scope. These limited paths do not guarantee NativeAOT compatibility for the whole SDK, including all Commands execution, arbitrary rich responses, every Interop conversion, or LiveKit audio.

## Audio and service-side differences

Audio uses `Livekit.Rtc.Dotnet` **0.1.9** and its native runtime. `ConnectAsync`, PCM and Opus input through regular and direct streams, PCM reception, and waiting for sends to complete were confirmed between live bots. Opus input streams additionally require `libopus` (`opus.dll` on Windows). The receive-compatible `RTPFrame` carries the PCM payload with synthesized sequence numbers and timestamps; custom RTP headers are not forwarded to LiveKit. `Latency` and `UdpLatency` are the RTT of the ICE connection.

Between live bots on TestSV2, Gateway session resume, LiveKit signaling reconnects, and full reconnects of both the sending and the receiving side were verified. The same `IAudioClient` can keep sending and receiving audio. Because resubscribing replaces the receive stream, handle `StreamCreated` and `StreamDestroyed`. The disconnects were triggered with a test Gateway disconnect and LiveKit's simulation feature.

`_data_track closed unexpectedly` may be logged for the auxiliary data channel. PCM send and receive succeeded, but the cause of the auxiliary channel closing, recovery from long network outages, and E2EE have not been verified.

According to the [official notice](https://fluxer.com/help/slash-commands) checked on December 14, 2026, Fluxer does not provide slash commands, buttons, selects or modals for bots. The corresponding types can be used for porting and building values, but they do not add server features. Use prefix-style commands such as `FluxerFramework.Commands`.

### Sending audio on a stage

The following example assumes a stage that has already started and a bot with permission to become a speaker. Pass 48 kHz, 16-bit, stereo, little-endian PCM. There is a delay between being shown as a speaker and receiving permission to send, so check that the built-in LiveKit client is ready with `CanPublishAudio`.

```csharp
using FluxerFramework.Audio;
using FluxerFramework.WebSocket;

static async Task SpeakAsync(SocketStageChannel stage, byte[] stereoPcm, CancellationToken token)
{
    using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
    deadline.CancelAfter(TimeSpan.FromSeconds(60));
    try
    {
        var audio = await stage.ConnectAsync(selfDeaf: true).WaitAsync(deadline.Token);
        await stage.BecomeSpeakerAsync().WaitAsync(deadline.Token);
        while (!stage.CanPublishAudio)
            await Task.Delay(50, deadline.Token);

        using var output = audio.CreatePCMStream(AudioApplication.Music);
        await output.WriteAsync(stereoPcm, deadline.Token);
        await output.FlushAsync(deadline.Token);
    }
    finally
    {
        await stage.DisconnectAsync();
    }
}
```

If joining is rejected, `VoiceStateUpdateException.Code` tells you why. The SDK retries while waiting to be admitted. If the caller times out, cancel the join request with `DisconnectAsync()` as well. External audio implementations should subscribe to `VoiceServerUpdated` and `VoiceStateUpdateFailed`.

`RequestToSpeakAsync()` raises a hand and `ClearRequestToSpeakAsync()` lowers it. Calling the latter while an invitation is pending accepts the invitation; use `StopSpeakingAsync()` to decline. If an audience member is not in the cache, fetch them with `await ((IGuild)stage.Guild).GetUserAsync(userId)` before passing them to `MoveToSpeakerAsync`. See the [official stage specification](https://docs.fluxer.com/voice/) and [voice state operations](https://docs.fluxer.com/http-api/guild-voice-states/).

## Packages and documentation

```powershell
./tools/pack.ps1 -Release
./tools/verify-packages.ps1 -ExpectedVersion 1.0.2
```

With `-Release`, the script builds the stable `1.0.2`; without it, the development version `1.0.2-dev`. Old nupkgs in the output directory are deleted before packing.

The output is 10 nupkgs in `artifacts/packages/FluxerFramework/`. All include the same NuGet icon. The verification script checks IDs, dependencies, README/LICENSE, that the icons match, and that nothing is signed. PowerShell 7.2 or later is required.

The [documentation](docs/index.md) and image assets have been updated for FluxerFramework. The 90 inherited images were replaced, and the content and references of the Markdown files were checked. The site can be generated with `./tools/build-docs.ps1`, using the [new brand assets](assets/branding/README.md) and diagrams.

`python tools/verify-docs.py` compares against a hash list pinned to 3.20.2 to check that Markdown and images were replaced and that local references resolve. It also works on a source archive without Git history.

This SDK is based on the source of [Discord.NET 3.20.2](https://github.com/discord-net/Discord.Net/tree/3.20.2). It keeps the original copyright notice and is distributed under the [MIT License](LICENSE).
