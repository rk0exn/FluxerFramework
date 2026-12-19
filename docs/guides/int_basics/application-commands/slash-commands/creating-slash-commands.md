---
uid: Guides.SlashCommands.Creating
title: "スラッシュコマンド定義と現在の入力方式"
---

# スラッシュコマンドの定義を保管する

現在のFluxer向けBotでは、コマンド登録を`Ready`へ追加してもスラッシュコマンドは利用できません。[提供状況](xref:Guides.SlashCommands.Intro)

`SlashCommandBuilder`は、Discord.NETから移した定義の名前・説明・引数構造を保持するローカル値として使えます。次のコードは値の構築だけを行います。

```csharp
using FluxerFramework;

var definition = new SlashCommandBuilder()
    .WithName("help")
    .WithDescription("コマンド一覧を表示する")
    .Build();
```

FluxerFrameworkのbuilder検証は互換モデルの検証です。Fluxerのサービス側で提供される機能や制限を保証しません。移植作業では登録用REST呼び出しを起動処理から外し、`!help`などのプレフィックスを[Commands](xref:Guides.TextCommands.Intro)で処理してください。

コマンドの処理本体は`SocketSlashCommand`を直接受ける設計から、実行者と検証済み引数を受けるアプリケーションサービスへ分けておくと、入力方式を変更しやすくなります。
