---
uid: FluxerFramework.Commands.ICommandContext
example: [*content]
---

コマンドを実行したメッセージ、ユーザー、チャンネル、クライアントをまとめます。

[!include[コンテキストの例](ICommandContext.Inclusion.md)]

---
uid: FluxerFramework.Commands.CommandContext
example: [*content]
---

REST などの共通インターフェースを使ってコマンドを実行する際のコンテキストです。

[!include[コンテキストの例](ICommandContext.Inclusion.md)]

---
uid: FluxerFramework.Commands.SocketCommandContext
example: [*content]
---

`DiscordSocketClient` と受信メッセージを使う通常のプレフィックスコマンドで利用します。

[!include[コンテキストの例](ICommandContext.Inclusion.md)]

---
uid: FluxerFramework.Commands.ShardCommandContext
example: [*content]
---

互換用のシャードクライアントに対応するコンテキストです。型が存在することは Fluxer でのシャーディング動作の検証を意味しません。

[!include[コンテキストの例](ICommandContext.Inclusion.md)]
