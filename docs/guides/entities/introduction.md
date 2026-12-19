---
uid: Guides.Entities.Intro
title: Introduction
---

# エンティティとデータ取得

FluxerFrameworkは共通インターフェイスとREST・Socketの具体型を提供します。Botの業務処理は`IUser`、`IGuildUser`、`IMessageChannel`などで記述すると、具体的な取得経路への依存を減らせます。

|取得経路|特徴|
|---|---|
|Socket|Gatewayで得た情報をクライアントのキャッシュとして保持する|
|REST|HTTPリクエストでその時点の情報を取得・変更する|
|Cacheable|IDを持ち、値がない場合に取得処理を呼び出せる|

## キャッシュを確認する

```csharp
var guild = client.GetGuild(guildId);
if (guild == null)
    return; // 未参加・未準備・未キャッシュなどをアプリ側で区別する。

var channel = guild.GetTextChannel(channelId);
if (channel != null)
    await channel.SendMessageAsync("通知");
```

`GetGuild`などの同期Socket取得は通常キャッシュを参照します。nullだけでリモートの不存在を断定しません。RESTを使う場合も、権限不足・削除済み・接続先の誤りを区別して処理します。

## IDと部分データ

IDは名前の代わりに安定して参照するための値です。同名のサーバーやチャンネルが存在しても同一ではありません。DiscordのIDとFluxerのIDを混在させないでください。

イベントや検索結果は部分データの場合があります。全プロパティが埋まるとは仮定せず、null、未指定の`Optional<T>`、未キャッシュの状態を確認します。更新後の完全な状態が必要なら、対応する取得APIを呼び出します。

[型の関係](xref:Guides.Entities.Glossary)と[型の変換](xref:Guides.Entities.Casting)も参照してください。
