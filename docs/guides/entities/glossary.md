---
uid: Guides.Entities.Glossary
title: Glossary & Flowcharts
---

# よく使うエンティティ

FluxerFrameworkの型はDiscord.NET 3.20.2の公開APIを基準にしています。以下はBotでよく使う関係です。型が存在することと、Fluxer側で機能が提供されることは別に確認します。

|共通型|用途と注意|
|---|---|
|`IGuild`|サーバー。メンバー、ロール、チャンネルの操作入口|
|`IUser`|アカウント。Guild固有のロールは含まない|
|`IGuildUser`|Guild内のメンバー。ニックネームとロールを持つ|
|`IRole`|Guild内のロールと権限|
|`IChannel`|チャンネル共通情報|
|`IGuildChannel`|Guildに属するチャンネル|
|`IMessageChannel`|メッセージを送信・取得できるチャンネル|
|`ITextChannel`|Guildのテキストチャンネル|
|`IVoiceChannel`|音声参加先|
|`ILinkChannel`|Fluxerのリンクチャンネル。型番号998|
|`IDMChannel`|DMチャンネル|
|`IMessage` / `IUserMessage`|受信・送信メッセージとユーザー投稿|
|`IEmote`|Unicode絵文字とカスタム絵文字に共通する表現|

`Socket*`の具体型はGatewayの状態と連動し、`Rest*`の具体型はREST取得の結果を表します。カテゴリやリンクチャンネルは、その型だけでは`IMessageChannel`として投稿先にできません。操作前に必要なインターフェイスを確認してください。

`IUser`から`IGuildUser`へ移るには特定のGuildが必要です。同じユーザーでもGuildごとにニックネームや権限は異なります。メッセージの送信者が常にGuildメンバーとは限りません。

IDからの取得、キャッシュの不足、部分データの扱いは[エンティティの導入](xref:Guides.Entities.Intro)を参照してください。
