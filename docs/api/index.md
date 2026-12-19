---
uid: API.Docs
---

# API リファレンス

このリファレンスは現在の FluxerFramework ソースから生成します。パッケージ名と型の名前空間は、どちらも `FluxerFramework.*` です。Discord.NET 3.20.2 由来の型名は移行互換性のために維持しています。

| API | 主な用途 |
| --- | --- |
| @FluxerFramework.WebSocket.DiscordSocketClient | Gateway 接続、イベント、キャッシュ |
| @FluxerFramework.Rest.DiscordRestClient | REST 操作 |
| @FluxerFramework.WebSocket.SocketGuild | ギルドのキャッシュと操作 |
| @FluxerFramework.WebSocket.SocketGuildChannel | ギルドのチャンネル |
| @FluxerFramework.WebSocket.SocketGuildUser | ギルドメンバー |
| @FluxerFramework.WebSocket.SocketMessage | 取得・受信したメッセージ |
| @FluxerFramework.Commands.CommandService | プレフィックス付きコマンド |

メンバーが存在しても、対応する機能が Fluxer で提供されることや、すべての呼び出しが検証済みであることは意味しません。現在の README にある制限と [Fluxer API 仕様](https://docs.fluxer.com/) を併せて確認してください。
