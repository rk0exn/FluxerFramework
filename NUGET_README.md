# FluxerFramework

.NET SDK **10.0.403** / .NET **10.0.14**（`net10.0`）向けのFluxer Bot SDKです。公式Discord.NET **3.20.2**の公開APIを基準に、名前空間・パッケージ名・アセンブリ名を`FluxerFramework.*`へ変更しています。ソース互換のため`DiscordSocketClient`などの公開class名は維持しています。

**NuGet.orgでは配布していません。** NuGet.orgなどに `FluxerFramework` という名前のパッケージがあっても、それは公式のものではない偽物です。インストールしないでください。[GitHubのReleases](https://github.com/rk0exn/FluxerFramework/releases)から入手するか、[GitHubのリポジトリ](https://github.com/rk0exn/FluxerFramework)で `./tools/pack.ps1 -Release` を実行し、出力先をパッケージソースに追加してから参照します。1.0.1までの名前はFluxerSharpでした。NuGet.orgの `FluxerSharp.*` は別の作者による無関係なパッケージです。

```powershell
dotnet add package FluxerFramework --version 1.0.2
```

`FluxerFramework`はCore、REST、WebSocket、Commands、Webhook、Interactionsを参照するメタパッケージです。`FluxerFramework.WebSocket.DiscordSocketClient`でイベントを購読し、`LoginAsync(TokenType.Bot, token)`、`StartAsync()`で起動します。トークンは環境変数などから渡し、自己ホスト先は`InstanceOrigin`で指定します。

## 外部ライブラリの型変換

別パッケージ`FluxerFramework.Interop`が`using FluxerFramework.Interop;`と`ToFluxer()`を提供します。公式の`Discord.Net.Core`、`Rest`、`WebSocket`、`Commands`、`Interactions`、`Webhook`、`Dave`の7依存をすべて正確な`[3.20.2]`へ固定し、対応するFluxerFrameworkの7コンポーネントを参照します。

2026年12月14日の宣言検査では、基準の公開1048型に対応型があり、static41型を除く1007型すべてに、正確なreceiverまたはジェネリック定義と対応する戻り値を持つ変換宣言があります。1059 overloadには、公開enum127型・属性81型、値・設定・結果、REST/Socket監査ログ、incoming interaction data、command/service/modalのmetadata、Localizationを含みます。

公開・保護された宣言9,670件の署名を照合し、元のサンプル9プロジェクトをnet10.0とローカルパッケージに切り替えてビルドしました。C#ソースの変更はusing宣言のみです。アプリ固有の設定、URLや実行時の文字列には別途対応が必要です。

live entityはtarget clientと明示ID対応から解決し、具体型・所属・所有関係を検証します。独立したclient・音声pipeline・native handleへのbinding、target側実行動作のbinding、アプリ独自の空marker契約も別分類で含まれます。元のtoken・接続session・購読・音声queue・暗号状態を自動複製する意味ではありません。元transportのadapterは`useOriginalTransport: true`で明示選択します。

外部assemblyのメソッド署名・実装・通信先はusing変更や`ToFluxer`で書き換わりません。Discord型を要求する外部APIには逆方向adapter等が必要です。型ごとの必須mappingと所有権は、ソースリポジトリの`docs/COMPATIBILITY.md`と`src/FluxerFramework.Interop/README.md`に記載しています。

## 投票

[Fluxerの投票API](https://docs.fluxer.com/http-api/polls/)ではギルドの `POLLS` フラグは廃止されました。ギルド内では `SendMessages` と `SendPolls` が必要です。`PollProperties` で匿名設定と集計の公開時期を指定できます。Botは作成・締め切りができます。Bot自身は投票できません。非公開の票は `PollVoteChanged` のユーザーIDや回答IDが null になる場合があります。

## JSON、NativeAOTと音声

CoreからNewtonsoft.Json依存を除去し、固定schemaにはSystem.Text.Jsonのsource generationを使います。未知項目や複雑なpayloadには既存のserializer経路を保持します。NativeAOTのチェックはCore、限定したローカルHTTP/Gateway通信、Interopの値・内部accessor・service graph・整数readerによるCommands実行に分けています。全Commands実行、全Interop変換、任意provider、rich応答、音声を含むSDK全体のNativeAOT互換性を保証するものではありません。実行結果と警告数はリポジトリの`docs/VALIDATION.md`を参照してください。

音声はLivekit.Rtc.Dotnet **0.1.9**を使用し、Windows x64の実Bot間でPCM・Opus入力とPCM受信を通常・直接送信の両方で確認しました。同じチャンネルへの再参加、Gatewayの再開、LiveKitでシグナリングと接続全体の再接続を発生させた後にも、PCM受信を確認しました。再購読時は `StreamCreated` で新しい受信ストリームを取得してください。Opus入力には追加のlibopusが必要です。補助データチャネルのエラーログが残っています。長時間の回線断とE2EEは未検証です。ネイティブWebRTCの詳細ログには一時的なICE認証情報が含まれる場合があります。

2026年12月14日に確認した[Fluxer公式案内](https://fluxer.com/help/slash-commands)では、Bot用slash command・button・modal等は未提供です。型やmetadataを変換してもserver機能は追加されません。プレフィックスコマンドには`FluxerFramework.Commands`を使えます。

## ステージ

ステージの開始・取得・編集・終了、挙手、話者の変更とBot間のPCM受信を実環境で確認しました。`SocketStageChannel.IsSpeaker` は話者の状態を示します。内蔵音声クライアントで送信するときは、接続の切り替えとマイク権限の反映が済んで `CanPublishAudio` が真になるまで待ちます。入場待ちの再試行は自動です。取り消しには `DisconnectAsync()`、参加拒否の判定には `VoiceStateUpdateException.Code` を使います。

## 配布状態

版は**1.0.2**です。パッケージに作成者署名はありません。共通のFluxerFrameworkアイコン、README、元の著作権表示を含むMIT LICENSEを同梱しています。FluxerはBotのslash command・button・modalを提供していないため、`FluxerFramework.Interactions`は既存コードのビルドと型変換のために含めています。
