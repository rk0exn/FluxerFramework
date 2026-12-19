---
uid: Guides.GuildEvents.Creating
title: "予定の保存と告知"
---

# 告知メッセージを作成する

現行Fluxerでは`CreateEventAsync`による予定イベント作成を案内できません。[提供状況](xref:Guides.GuildEvents.Intro)。Bot側で予定を保存し、通常のメッセージで案内できます。

```csharp
using System;
using FluxerFramework;

// channelは告知先のIMessageChannelです。
var startsAt = DateTimeOffset.Parse("2026-12-01T20:00:00+09:00");
var notice = await channel.SendMessageAsync(
    $"勉強会のお知らせ\n開始: {startsAt:yyyy-MM-dd HH:mm zzz}\n参加登録: !join study-01");
// 独自予定ID、開始時刻、notice.Idなどをアプリケーション側へ保存します。
```

`!join`はこのSDKが自動で作るコマンドではありません。[Commands](xref:Guides.TextCommands.Intro)などでBot側に実装します。作成時にはタイトルの長さ、時刻の前後関係、場所、作成者の権限を検証してください。

メッセージを送っただけでは開始通知が予約されません。通知処理は別に管理し、二重送信を防ぐ通知履歴と、送信先が削除された場合の扱いを設けます。
