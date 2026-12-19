# FluxerFramework

**日本語** | [English](README.EN.md)

> [!WARNING]
> FluxerFrameworkは **NuGet.orgでは配布していません**。NuGet.orgなどに `FluxerFramework` という名前のパッケージがあっても、それは公式のものではない **偽物** です。インストールしないでください。パッケージは [GitHubのReleases](https://github.com/rk0exn/FluxerFramework/releases) から入手するか、このリポジトリから作成してください。
>
> 1.0.1までの名前は **FluxerSharp** でした。NuGet.orgにある `FluxerSharp.*` は別の作者による無関係なパッケージです。

![FluxerFramework](assets/branding/FluxerFramework.png)

Discord.NET **3.20.2** の公開APIを基準に、`using Discord.*` を `using FluxerFramework.*` に移してFluxer Botを開発するためのSDKです。パッケージ名・アセンブリ名・公開名前空間は、すべて `FluxerFramework.*` です。`DiscordSocketClient` などの型名は移植元とのソース互換性を保つために残しています。

対象は **.NET SDK 10.0.403 / .NET 10.0.14**、`net10.0` です。`global.json` は10.0.403以上の10.0系SDK（`rollForward: latestFeature`）を許可します。現在の版は **1.0.2** です。パッケージに作成者署名はありません。外部アセンブリの型や実行動作、サービス側の機能差には、対応する変換・bindingが必要です。

## ビルドと検証

```powershell
dotnet build FluxerFramework.slnx -c Release
dotnet test test/FluxerFramework.Tests.Unit/FluxerFramework.Tests.Unit.csproj -c Release --no-build
dotnet test test/FluxerFramework.Tests.Mock/FluxerFramework.Tests.Mock.csproj -c Release --no-build
dotnet run --project test/FluxerFramework.Interop.Smoke/FluxerFramework.Interop.Smoke.csproj -c Release --no-build
dotnet run --project tools/FluxerFramework.CompatibilityAudit -c Release --no-build -- --require-targets --require-enums --require-attributes --require-converters --require-members
```

通常の.NET実行を優先しています。2026年12月19日に、基準の公開型1,048件と、コンストラクター・メソッド・アクセサー・フィールドなど公開または保護された宣言9,670件の対応を確認しました。元サンプル9プロジェクトは、対象フレームワークとSDK参照を変更し、C#ではusing宣言だけを置換してビルドできました。比較範囲は[互換性対応表](docs/COMPATIBILITY.md)を参照してください。

ビルド、単体テスト、HTTP/Gatewayモック、Interop smoke、NativeAOTの実行結果と警告数は[検証記録](docs/VALIDATION.md)にまとめています。実Botの記録は、両サーバーの接続・チャンネル/役職操作・検索・双方向メッセージ・公開スレッド・リアクション・ピン・監査ログ、添付のバイト一致、Webhook、Bot間のPCM・Opus入力とPCM受信の範囲です。宣言検査、ローカル検証、実サービス検証の根拠を区別しています。

[投票ガイド](docs/guides/polls/polls.md)に、匿名投票の送信、集計の公開条件、結果通知の読み取りをまとめました。両テストサーバーで投票の作成、投票者一覧の取得、終了と結果通知を確認しました。旧 `HasPolls` の値は利用可否を示しません。

## Botの起動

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

実行用の例は [Fluxer.PingBot](samples/Fluxer.PingBot/Program.cs) にあります。ほかのサンプルがFluxerで動く範囲と環境変数は[サンプル一覧](samples/README.md)を参照してください。トークンは環境変数から渡します。自己ホスト先では `InstanceOrigin` を変更してください。

![FluxerFrameworkの起動フロー](docs/images/fluxerframework-startup.svg)

`/.well-known/fluxer` が返すAPI・Gateway・メディアURLを使います。RESTは `Bot` プレフィックス付き認証、Gatewayは生トークンです。DiscordのGateway intentsは送信しません。画像・メッセージへのリンクも、取得したインスタンス設定を利用します。

## 外部ライブラリのDiscord.NET型

外部アセンブリが公開する `Discord.*` 型には、`FluxerFramework.Interop` と `using FluxerFramework.Interop;` を追加して `ToFluxer()` を使います。

```csharp
using FluxerFramework.Interop;

Discord.EmbedBuilder source = GetEmbedFromExternalLibrary();
FluxerFramework.EmbedBuilder converted = source.ToFluxer();
```

2026年11月10日の宣言検査では、基準の公開**1048型すべて**に対応するFluxer型があり、static41型を除く**1007型すべて**に、正確な型またはジェネリック定義を受け取り、対応型を返す`ToFluxer`があります。宣言数は**1059**です。公開enum127型・属性81型の変換も含み、継承元の署名だけで対応済みとは数えません。

Interopは公式の`Discord.Net.Core`、`Rest`、`WebSocket`、`Commands`、`Interactions`、`Webhook`、`Dave`の**7依存すべてを`[3.20.2]`**へ固定します。値・設定・結果・属性、REST/Socket監査ログ、受信interaction data、command/service/modalのmetadataグラフ、Localizationを扱います。live entityはtarget clientとID対応から実在対象を解決し、具体型・所有者・所属・参照関係を検証します。

1059宣言には、部品ごとのmapping、独立して初期化したclient・音声pipeline・native handleへのbinding、target側の実行動作bindingも含まれます。元のtoken、session、event購読、音声queue、暗号状態の自動コピーを意味しません。元transportを使うadapterには`useOriginalTransport: true`が必要です。状態を公開しない`IAuditLogInfoModel`の独自実装1型は、アプリ側の変換契約として別分類にしています。

外部アセンブリのメソッド署名・実装・通信先を`ToFluxer`が書き換えることはありません。Discord型を要求する外部APIには対応する逆方向adapter等が必要です。[Interopの説明](src/FluxerFramework.Interop/README.md)で必須引数と所有権、[互換性対応表](docs/COMPATIBILITY.md)で型ごとの分類と宣言gateを確認できます。

## JSONとNativeAOT

![FluxerFrameworkの実行構成](docs/images/fluxerframework-runtime.svg)

CoreからNewtonsoft.Json依存を除去しました。Discovery、単純なREST/Gatewayエンティティ、制御パケット、検索など、形を確実に決められるJSONにはSystem.Text.Jsonのソース生成を使います。未知の項目や複雑なモデルを失わないため、残る経路は従来のシリアライザーへ戻します。

```powershell
dotnet publish test/FluxerFramework.NativeAot.Smoke/FluxerFramework.NativeAot.Smoke.csproj -c Release -r win-x64
./test/FluxerFramework.NativeAot.Smoke/bin/Release/net10.0/win-x64/publish/FluxerFramework.NativeAot.Smoke.exe
dotnet publish test/FluxerFramework.NativeAot.SocketSmoke/FluxerFramework.NativeAot.SocketSmoke.csproj -c Release -r win-x64
./test/FluxerFramework.NativeAot.SocketSmoke/bin/Release/net10.0/win-x64/publish/FluxerFramework.NativeAot.SocketSmoke.exe

dotnet publish test/FluxerFramework.NativeAot.InteropSmoke/FluxerFramework.NativeAot.InteropSmoke.csproj -c Release -r win-x64
./test/FluxerFramework.NativeAot.InteropSmoke/bin/Release/net10.0/win-x64/publish/FluxerFramework.NativeAot.InteropSmoke.exe
```

Coreチェックは全Coreを保持してAOTコンパイルし、値操作を実行します。SocketチェックはSTJのリフレクションを無効にし、ローカルHTTP/WebSocketでDiscovery・REST・Gateway制御・DM/グループのREADY・メッセージ・リアクション等を扱います。Interopチェックは値・内部アクセサーに加え、限定したservice graph変換と整数readerによるCommands実行を対象にします。publish・実行結果、解析警告と対象範囲は[検証記録](docs/VALIDATION.md)を参照してください。これらの限定経路で、全Commands実行、任意のrich応答、全Interop変換、LiveKit音声を含むSDK全体のNativeAOT互換性を保証するものではありません。

## 音声とサービス側の機能差

音声は `Livekit.Rtc.Dotnet` **0.1.9** とネイティブランタイムを使います。`ConnectAsync`、通常・直接送信のPCMとOpus入力、PCM受信、送信完了待ちを実Bot間で確認しました。Opus入力ストリームには別途 `libopus`（Windowsでは `opus.dll`）が必要です。受信互換 `RTPFrame` はPCMペイロードと合成したシーケンス番号/タイムスタンプを持ち、独自RTPヘッダーはLiveKitへ転送しません。`Latency` と `UdpLatency` はICE接続のRTTです。

TestSV2の実Bot間で、Gatewayのセッション再開、LiveKitのシグナリング再接続、送信側・受信側それぞれの完全再接続を検証しました。同じ `IAudioClient` を使って音声を再送・受信できます。再購読で受信ストリームが入れ替わるため、`StreamCreated` と `StreamDestroyed` を処理してください。切断の発生には検証用のGateway切断とLiveKitのシミュレーション機能を使いました。

補助データチャネルの `_data_track closed unexpectedly` が記録されることがあります。PCMの送受信は成功しましたが、補助チャネルの閉鎖原因、長時間の回線断からの復帰とE2EEは未確認です。

2026年12月14日に確認した[公式案内](https://fluxer.com/help/slash-commands)では、FluxerはBot用スラッシュコマンド・ボタン・セレクト・モーダルを未提供です。対応型は移植や値の構築に利用できますが、サーバー機能を追加するものではありません。コマンドは `FluxerFramework.Commands` 等のプレフィックス方式を使います。

### ステージで音声を送る

以下は開始済みのステージで、Bot自身が話者になれる権限を持つ場合の例です。音声は48 kHz、16 bit、ステレオのリトルエンディアンPCMを渡します。話者として表示されてから送信許可が届くまで時間差があるため、内蔵LiveKitクライアントの準備を `CanPublishAudio` で確認します。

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

参加が拒否されると `VoiceStateUpdateException.Code` で原因を判別できます。入場待ちの再試行はSDKが行います。呼び出し側が時間切れになった場合も `DisconnectAsync()` で参加要求を取り消してください。外部の音声実装では `VoiceServerUpdated` と `VoiceStateUpdateFailed` を購読します。

`RequestToSpeakAsync()` は挙手、`ClearRequestToSpeakAsync()` は挙手の取り消しです。招待が届いた状態で後者を呼ぶと招待を承諾します。辞退には `StopSpeakingAsync()` を使います。聴衆がキャッシュにいない場合は `await ((IGuild)stage.Guild).GetUserAsync(userId)` で取得してから `MoveToSpeakerAsync` に渡します。[ステージの公式仕様](https://docs.fluxer.com/voice/)と[ボイス状態の操作](https://docs.fluxer.com/http-api/guild-voice-states/)を参照してください。

## 配布用パッケージとドキュメント

```powershell
./tools/pack.ps1 -Release
./tools/verify-packages.ps1 -ExpectedVersion 1.0.2
```

`-Release` を付けると正式版の `1.0.2`、付けない場合は開発版の `1.0.2-dev` を作成します。出力先の古いnupkgは作成前に削除します。

成果物は `artifacts/packages/FluxerFramework/` の10個のnupkgです。すべて同じNuGetアイコンを同梱します。検査スクリプトはID・依存関係・README/LICENSE・アイコンの一致・署名がないことを確認します。PowerShell 7.2以降が必要です。

[ドキュメント](docs/index.md) と画像資産をFluxerFramework向けに更新しました。継承した画像90点を置き換え、Markdownファイルの内容・参照を確認しています。[新しいブランド資産](assets/branding/README.md) と処理図を使い、`./tools/build-docs.ps1` でサイトを生成できます。

`python tools/verify-docs.py` は、3.20.2に固定したハッシュ一覧と比較してMarkdown・画像の置き換えとローカル参照を検査します。Git履歴のないソースアーカイブでも実行できます。

本SDKは [Discord.NET 3.20.2](https://github.com/discord-net/Discord.Net/tree/3.20.2) のソースを基にしています。元の著作権表示を保持し、[MITライセンス](LICENSE) で配布します。
