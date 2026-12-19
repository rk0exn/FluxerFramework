---
uid: Guides.GuildEvents.Intro
title: "Fluxerでの予定管理"
---

# 予定をBot側で管理する

2026年11月7日に確認した公式案内では、Fluxerの予定イベント機能は未提供です。計画されていますが提供日は示されていません。現在は告知メッセージとBotによる予定管理を設計します。[公式のコミュニティ機能案内](https://fluxer.com/help/community-tools)

`IGuildScheduledEvent`、`CreateEventAsync`、`GuildScheduledEventCreated`などの型・メソッド・イベントは互換APIです。現在のFluxer上で予定の作成、一覧取得、参加登録イベントが動作することを表していません。

Botが管理する予定は、ギルドID、独自の予定ID、タイトル、開始時刻、終了時刻、開催場所、告知メッセージIDを保存する構成にできます。参加意思を集めるなら、ユーザーIDと予定IDを使う別の登録を持ちます。

開始時刻はタイムゾーンやUTCオフセットを含めて扱います。通知を再起動後も継続する場合は、保存した予定から次の通知を復元する仕組みが必要です。[告知の作成](xref:Guides.GuildEvents.Creating)、[予定の変更](xref:Guides.GuildEvents.Modifying)、[参加者の管理](xref:Guides.GuildEvents.GettingUsers)へ進んでください。
