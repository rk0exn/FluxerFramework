---
uid: Home.Landing
title: FluxerSharp
_disableToc: true
_disableBreadcrumb: true
---

# FluxerSharp

![logo](marketing/logo/FluxerSharp.png)

FluxerSharpは公式Discord.NET **3.20.2**を基準にした、Fluxer Bot向けSDKです。対象は.NET SDK **10.0.403** / .NET **10.0.14**（`net10.0`）です。パッケージ・アセンブリ名は`FluxerSharp.*`、公開namespaceは`Fluxer.*`です。`DiscordSocketClient`等のclass名はソース互換のため保持しています。現在は署名・外部公開を行っていないローカル開発版`0.1.0-dev`です。

起動方法は[最初のBot](guides/getting_started/first-bot.md)とリポジトリの`README.md`、`samples/Fluxer.PingBot`を参照してください。FAQは接続・基本操作・プレフィックスコマンド・型変換を説明します。APIリファレンスには互換用メンバーも含み、掲載だけでサービス機能の提供を判断できません。

## 外部ライブラリからの移行

`FluxerSharp.Interop`が`ToFluxer()`を提供し、Core、Rest、WebSocket、Commands、Interactions、Webhook、Daveの公式7依存を正確な`[3.20.2]`へ固定します。2026年11月10日の宣言検査では、基準の公開1048型すべてに対応型があり、static41型を除く1007型すべてに正確なreceiverと期待するtarget戻り値の宣言があります。1059 overloadには公開enum127型・属性81型の変換を含みます。

値・設定・結果、REST/Socket監査ログ、incoming interaction data、command/service/modalのmetadata、Localizationを扱います。live entityはtarget client・ID対応から実在対象を解決します。独立したclient・音声pipeline・native handleへのbindingとtarget実行動作のbindingは、状態の自動コピーと区別しています。元session・暗号状態・外部コードは自動移植せず、元transportの利用にも明示指定が必要です。型ごとの方式と宣言gateは[互換性対応表](COMPATIBILITY.md)で確認できます。

## 実行検証と機能の境界

ビルド、単体テスト、HTTP/Gatewayモック、Interop smoke、NativeAOTの結果・警告数・再実行方法は[検証記録](VALIDATION.md)にまとめています。実Botの通信記録と、ローカルの変換fixture・宣言検査を区別しています。

NativeAOTはCore、固定schemaのローカル通信、Interopの値・内部accessorを分けて検査します。限定したservice graph変換と整数readerによるCommands実行も検証対象です。全Commands、任意provider、rich応答、全Interop変換、音声までのSDK全体の互換性を保証するものではありません。

音声はLivekit.Rtc.Dotnet **0.1.9**を使い、実Bot間で通常・直接送信のPCMとOpus入力、相手側のPCM受信を確認しました。依存先の補助data channelのエラーログは残っています。暗号化、実環境の全切断条件等は別途検証が必要です。

2026年12月9日に確認した[Fluxer公式案内](https://fluxer.com/help/slash-commands)では、Botのslash command・button・modal等は未提供です。型・metadataの変換でserver機能は追加されません。仕様は[公式APIドキュメント](https://docs.fluxer.com/)も参照してください。
