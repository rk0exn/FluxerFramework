---
uid: Guides.SlashCommands.Receiving
title: "メッセージでコマンドを受けて返す"
---

# 現在のFluxerで応答する

`SlashCommandExecuted`は互換イベントであり、現在のFluxer向けBotの入力源として使えません。[提供状況](xref:Guides.SlashCommands.Intro)。短い処理なら通常のメッセージを受けて返答できます。

```csharp
using FluxerFramework;
using FluxerFramework.WebSocket;

// clientはログイン済みのDiscordSocketClientです。
client.MessageReceived += async message =>
{
    if (message.Author.IsBot || message.Content != "!ping") return;
    await message.Channel.SendMessageAsync("pong");
};
```

コマンドが増えたら[Commands](xref:Guides.TextCommands.Intro)で引数解析や権限判定をまとめます。Bot自身や他Botの返答を入力として繰り返し処理しないようにしてください。

Interactionの3秒応答・defer・followupという移植元の規約を、通常のFluxerメッセージ処理へ持ち込む必要はありません。長時間処理はキャンセルや処理期限を設け、Gatewayのイベント処理を長く占有しない構造にします。
