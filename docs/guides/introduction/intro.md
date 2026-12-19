---
uid: Guides.Introduction
title: FluxerFrameworkを使う
---

# FluxerFrameworkを使う

FluxerFrameworkは、Discord.NET 3.20.2からFluxer Botへコードを移すための.NET 10 SDKです。公開名前空間とパッケージ名は、どちらも`FluxerFramework.*`です。既存のソースと合わせるため、クライアントの型名は`DiscordSocketClient`を維持しています。

最初に[インストール](xref:Guides.GettingStarted.Installation)と[最初のBot](xref:Guides.GettingStarted.FirstBot)を確認し、接続・メッセージ受信・送信を動かします。コマンドを増やす場合は[テキストコマンド](xref:Guides.TextCommands.Intro)を使います。

![起動の流れ](../../images/fluxerframework-startup.svg)

## APIとサービスの境界

Coreには値やビルダー、RESTにはHTTP操作、WebSocketにはGatewayとキャッシュ、Commandsにはプレフィックスコマンド処理があります。Interactionsに残る型やメソッドは移行元との互換性のためのもので、Fluxer側がBot用スラッシュコマンド・ボタン・モーダルを提供するという意味ではありません。

外部ライブラリが返すDiscord.NET型には`FluxerFramework.Interop`の`ToFluxer()`を使います。ライブのリソースには明示的なID対応表が必要です。接続済みクライアントや任意の独自型を含む完全な変換には達していません。

REST/Socket設定とCommands/Interactionsのサービス設定にも変換があります。独自の通信factory、応答callback、Gatewayの指定には明示的な対応付けが必要です。設定値の移行と、元のクライアントの接続状態を引き継ぐことは別です。Interopが参照する公式Core・Rest・WebSocket・Commands・Interactions・Daveは、すべて`[3.20.2]`に固定しています。

![実行時の構成](../../images/fluxerframework-runtime.svg)

## 開発の基準

.NET SDK **10.0.403**、ランタイム **10.0.14**、対象フレームワーク`net10.0`を使います。サンプルはC#です。イベントとREST操作は非同期なので、返されたTaskをawaitし、イベントハンドラーで長時間の同期処理を行わないようにします。

トークンはソースへ書き込まず、環境変数から渡します。Bot認証とユーザー向けOAuth2の用途を区別してください。自己ホスト先は`InstanceOrigin`で設定します。

[検証記録](../../VALIDATION.md)には、実Botで確認した操作とNativeAOTの検証範囲を記載しています。Coreと固定JSONのローカル通信はNativeAOTで動作確認していますが、複雑なJSON・Commands・音声までの保証はありません。

## 参照先

- [Fluxer公式API](https://docs.fluxer.com/): 現在のサービス仕様
- [Microsoftの非同期プログラミング説明](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/): Taskとawait
- [MicrosoftのC#ガイド](https://learn.microsoft.com/dotnet/csharp/): 言語と型の基礎

本SDKはDiscord.NET 3.20.2のMITライセンスに基づく派生実装です。上流コミュニティをFluxerFramework専用のサポート窓口として案内しません。不具合の報告には、使用バージョン・再現する最小コード・トークンを除いたログを添えてください。
