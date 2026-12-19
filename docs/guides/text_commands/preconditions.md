---
uid: Guides.TextCommands.Preconditions
title: Preconditions
---

# コマンドの実行条件を確認する

Preconditionは、モジュールやコマンドを実行する前に入力元と権限を確認する仕組みです。アプリ内の利用制限と、Fluxerサーバーが実際に操作を許可するかどうかを分けて考えます。

```csharp
using FluxerFramework;
using FluxerFramework.Commands;

public sealed class ModerationModule : ModuleBase<SocketCommandContext>
{
    [Command("check")]
    [RequireContext(ContextType.Guild)]
    [RequireUserPermission(GuildPermission.ManageMessages)]
    [RequireBotPermission(ChannelPermission.SendMessages)]
    public Task CheckAsync() => ReplyAsync("このコマンドの事前条件を満たしています。");
}
```

`RequireUserPermission`は実行ユーザー、`RequireBotPermission`はBot自身の権限を確認します。実際の管理操作を追加する場合は、その操作に対応するBot権限も確認してください。上の例はメッセージの送信だけを行います。

## 独自の条件

`PreconditionAttribute.CheckPermissionsAsync()`で`PreconditionResult`を返します。Guild限定の処理ではDMからの呼び出しを先に除外し、`context.Guild`を無条件に参照しません。外部サービスへの長い問い合わせは、Gateway処理を止めない構成にしてください。

同じ`Group`名を持つ条件は代替条件として扱われます。Group未指定の条件は通常すべて満たす必要があります。複雑な条件は成功・失敗の両方をテストし、曖昧な管理者判定を避けてください。

キャッシュした権限は操作までに変更されることがあります。事前条件に成功してもRESTの権限エラーを処理する必要があります。Fluxerが定義していない権限ビットやDiscord固有の条件を追加しても、サービス側の機能は増えません。
