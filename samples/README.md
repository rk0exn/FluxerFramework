# サンプル

FluxerFrameworkで実際にBotを動かす場合は、まず [Fluxer.PingBot](Fluxer.PingBot/Program.cs) を使ってください。そのほかはDiscord.NET 3.20.2のサンプルを `using FluxerFramework.*` へ移行したもので、すべて `net10.0` とプロジェクト参照でビルドできます。Fluxerで未提供の機能を使うサンプルは、ビルドできても実行時にその部分が動きません。

| サンプル | Fluxerでの実行 | 必要な環境変数 |
| --- | --- | --- |
| [Fluxer.PingBot](Fluxer.PingBot/Program.cs) | 可。`!ping` に `pong` を返す最小構成 | `FLUXER_BOT_TOKEN`、任意で `FLUXER_INSTANCE_ORIGIN` |
| [BasicBot](BasicBot/Program.cs) | 可。メッセージ受信と返信 | `FLUXER_BOT_TOKEN` |
| [TextCommandFramework](TextCommandFramework/Program.cs) | 可。プレフィックスコマンド（`FluxerFramework.Commands`） | `FLUXER_BOT_TOKEN` |
| [WebhookClient](WebhookClient/Program.cs) | 可。Webhookへの送信 | `FLUXER_WEBHOOK_URL`、任意で `FLUXER_INSTANCE_ORIGIN` |
| [Audio](Audio/Program.cs) | 可。LiveKit経由の再生・録音。`ffmpeg` が必要 | `FLUXER_BOT_TOKEN`、`FLUXER_GUILD_ID`、`FLUXER_VOICE_CHANNEL_ID` |
| [MediatRSample](MediatRSample/MediatRSample/Program.cs) | イベント処理は可。slash commandの部分は動作しない | `FLUXER_BOT_TOKEN` |
| [ShardedClient](ShardedClient/Program.cs) | プレフィックスコマンドは可。slash commandの登録は失敗する | `FLUXER_BOT_TOKEN` |
| [InteractionFramework](InteractionFramework/Program.cs) | 不可。slash command・button・modalを前提にする | 構成の `token` |
| [idn](idn/Program.cs) / [_idn](_idn/Program.cs) | 開発用の対話型インスペクター | `token.ignore` ファイル |

Fluxerは現在、Botのslash command・button・modalを提供していません（[公式案内](https://fluxer.com/help/slash-commands)）。`FluxerFramework.Interactions` は既存コードのビルドと型変換のために含めています。DiscordのGateway intentsも送信しないため、`GatewayIntents` の設定は動作に影響しません。

自己ホストしたインスタンスでは、`DiscordSocketConfig.InstanceOrigin` または `DiscordRestConfig.InstanceOrigin` に接続先のoriginを設定します。

```powershell
$env:FLUXER_BOT_TOKEN = "<Botトークン>"
dotnet run --project samples/Fluxer.PingBot -c Release
```

トークンはソースやリポジトリに含めないでください。
