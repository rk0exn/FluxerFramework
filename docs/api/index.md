---
uid: API.Docs
---

# API リファレンス

このリファレンスは現在の FluxerSharp ソースから生成します。パッケージは `FluxerSharp.*`、型の名前空間は `Fluxer.*` です。Discord.NET 3.20.2 由来の型名は移行互換性のために維持しています。

| API | 主な用途 |
| --- | --- |
| @Fluxer.WebSocket.DiscordSocketClient | Gateway 接続、イベント、キャッシュ |
| @Fluxer.Rest.DiscordRestClient | REST 操作 |
| @Fluxer.WebSocket.SocketGuild | ギルドのキャッシュと操作 |
| @Fluxer.WebSocket.SocketGuildChannel | ギルドのチャンネル |
| @Fluxer.WebSocket.SocketGuildUser | ギルドメンバー |
| @Fluxer.WebSocket.SocketMessage | 取得・受信したメッセージ |
| @Fluxer.Commands.CommandService | プレフィックス付きコマンド |

メンバーが存在しても、対応する機能が Fluxer で提供されることや、すべての呼び出しが検証済みであることは意味しません。現在の README にある制限と [Fluxer API 仕様](https://docs.fluxer.com/) を併せて確認してください。
