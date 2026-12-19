---
uid: Guides.SlashCommands.SubCommand
title: "サブコマンドをCommandsへ移す"
---

# コマンドの階層を移す

現在のFluxerではスラッシュコマンドの階層UIを提供していません。`SlashCommandOptionBuilder`のグループ定義は互換値として保持し、実際の入力はCommandsのグループへ移せます。[提供状況](xref:Guides.SlashCommands.Intro)

```csharp
using System.Threading.Tasks;
using FluxerFramework.Commands;

[Group("settings")]
public class SettingsModule : ModuleBase<SocketCommandContext>
{
    [Command("show")]
    public Task ShowAsync() => ReplyAsync("現在の設定を表示します。");
}
```

このモジュールをCommandsへ読み込むと、設定したプレフィックスに続く`settings show`を扱えます。モジュールの読込とメッセージからの実行は[導入ガイド](xref:Guides.TextCommands.Intro)を参照してください。

設定変更の引数は、フィールド名を文字列で自由に受けて代入するより、許可したサブコマンドごとに検証すると誤操作を減らせます。表示と更新の権限、保存先、同時更新、失敗時の応答を個別に決めてください。
