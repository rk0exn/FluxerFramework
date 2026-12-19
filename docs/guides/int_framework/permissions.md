---
uid: Guides.IntFw.Perms
title: "コマンドの実行権限を移す"
---

# FluxerFrameworkで権限を確認する

アプリケーションコマンドの表示制御や`DefaultMemberPermissions`は、現在のFluxer向けプレフィックスコマンドの認可にはなりません。[提供状況](xref:Guides.IntFw.Intro)

利用者が`!command`を送信した時点で、実行者とBot自身の権限を確認します。Commandsの属性を使う場合は`FluxerFramework.Commands`の型を選びます。

```csharp
using System.Threading.Tasks;
using FluxerFramework;
using FluxerFramework.Commands;

public class ModerationModule : ModuleBase<SocketCommandContext>
{
    [Command("mod-status")]
    [RequireContext(ContextType.Guild)]
    [RequireUserPermission(GuildPermission.ManageMessages)]
    [RequireBotPermission(ChannelPermission.SendMessages)]
    public Task StatusAsync() => ReplyAsync("実行条件を満たしています。");
}
```

上の条件はコマンドの受付に関するものです。操作対象が別のチャンネルなら、その対象についても権限を確認します。役職の階層やギルドのオーナーなど、操作ごとの制約も必要です。

HTTP要求時には権限が変わっている可能性があるため、アクセス拒否を正常に扱ってください。[Fluxerの権限仕様](https://docs.fluxer.com/http-api/permissions/)と[Commandsのprecondition](xref:Guides.TextCommands.Preconditions)を参照してください。
