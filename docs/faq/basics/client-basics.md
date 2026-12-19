---
uid: FAQ.Basics.ClientBasics
title: Client Basics Questions
---

# クライアントと接続

## 接続先と認証

`DiscordSocketConfig.InstanceOrigin` に Fluxer の origin を指定します。既定値は `https://fluxer.app` です。SDK は `/.well-known/fluxer` を取得し、API、Gateway、メディアなどのエンドポイントを決定します。

```csharp
using FluxerFramework;
using FluxerFramework.WebSocket;

var token = Environment.GetEnvironmentVariable("FLUXER_BOT_TOKEN")
    ?? throw new InvalidOperationException("FLUXER_BOT_TOKEN を設定してください。");
using var client = new DiscordSocketClient(new DiscordSocketConfig
{
    InstanceOrigin = "https://fluxer.app",
    MessageCacheSize = 100
});
client.Ready += () => { Console.WriteLine("接続準備完了"); return Task.CompletedTask; };
await client.LoginAsync(TokenType.Bot, token);
await client.StartAsync();
await Task.Delay(Timeout.Infinite);
```

Bot トークンと OAuth クライアントシークレットは別の認証情報です。`LoginAsync` には Bot トークンを渡します。REST の `Bot` プレフィックスは SDK が付けるため、入力トークンに付けません。

401 の場合は、接続先インスタンス、トークンの種類、失効・再発行の有無、余分な空白を確認してください。トークンをログへ出力しないでください。

## Gateway intents は必要か

Fluxer の Gateway に Discord の intents はありません。互換用の `GatewayIntents` プロパティは残りますが、Identify に送信しません。Discord の開発者ポータルで intents を設定する手順は FluxerFramework には適用しません。

## キャッシュはいつ使えるか

`Connected` は通信接続の通知です。ギルドやユーザーを使う初期処理は `Ready`、特定ギルドの到着を扱う処理は `GuildAvailable` を基準にします。`GetGuild`、`GetChannel`、`GetUser` はキャッシュにない場合もあるため、`null` を扱ってください。

編集前のメッセージ内容が必要な場合は `MessageCacheSize` を設定します。起動前のメッセージ、追い出されたキャッシュ、未受信の内容は復元できません。`Cacheable.GetOrDownloadAsync()` で取得する値は、サーバーに現在ある内容です。

## 再接続とシャーディング

Gateway の heartbeat、resume、再接続処理を実装しています。ただし、長時間の障害、通信経路の切替、全 close code を実サーバーで検証したものではありません。`Log` と `Disconnected` を監視し、停止時はクライアントを破棄してください。

`DiscordShardedClient` など移植元の公開 API は残っています。Discord の推奨 shard 数や運用条件をそのまま Fluxer へ適用しないでください。現在の実 Bot 検証は通常の Socket クライアントを対象としています。

[Fluxer Gateway 仕様](https://docs.fluxer.com/gateway/) とリポジトリの README に、サービス差と検証範囲を記載しています。
