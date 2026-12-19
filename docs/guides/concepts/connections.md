---
uid: Guides.Concepts.ManageConnections
title: Managing Connections
---

# 接続の開始・再接続・終了

FluxerFrameworkのSocketクライアントは、インスタンス情報の検出、認証、GatewayのHello/Identify、ハートビート、再開・再接続を管理します。RESTクライアントのみを使う処理ではGateway接続は不要です。

## 接続のライフサイクル

```csharp
using FluxerFramework;
using FluxerFramework.WebSocket;

using var client = new DiscordSocketClient(new DiscordSocketConfig
{
    InstanceOrigin = "https://fluxer.app"
});
client.Ready += () =>
{
    Console.WriteLine("Gatewayの準備完了");
    return Task.CompletedTask;
};
await client.LoginAsync(TokenType.Bot, token);
await client.StartAsync();
// アプリケーションの終了を待つ。
// 終了時:
await client.StopAsync();
```

上の`token`は呼び出し元が用意するBotトークンです。実際のアプリでは[最初のBot](xref:Guides.GettingStarted.FirstBot)のように終了待機を実装してください。

`StartAsync`は接続開始を要求します。リソース操作の開始は`Ready`などのイベントで判断します。Guildごとの利用可否は`GuildAvailable`などで別に扱います。

## 再接続を前提にする

一時的な回線断に対する再接続はクライアントへ任せます。ハンドラー内から再帰的に`StartAsync()`を繰り返すと、アプリ側の状態管理が複雑になります。認証失敗などの恒久的な切断は設定の修正が必要です。

`Ready`はプロセスの生存期間中に一度だけとは限りません。イベントの購読は起動時に一度行い、接続完了時の初期化は重複実行しても壊れない設計にします。再接続をまたぐ業務処理の重複は、メッセージIDなどでアプリ側が管理します。

## 終了

キャンセルを受けたら新規ジョブの受付を止め、実行中処理を完了またはキャンセルし、音声クライアントとGatewayを停止してからクライアントを破棄します。Botトークン、音声参加トークン、E2EEキーをログに残さないでください。
