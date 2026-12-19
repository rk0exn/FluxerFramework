---
uid: Guides.GettingStarted.Terminology
title: Terminology
---

# FluxerFrameworkの用語

FluxerFrameworkのAPI名はDiscord.NET 3.20.2とのソース互換性を重視しています。画面で「サーバー」と呼ぶ単位はAPIでは`Guild`です。サービスはFluxer、SDKはFluxerFramework、名前空間は`Fluxer`です。

|用語|意味|
|---|---|
|Guild|サーバー。チャンネル、ロール、メンバーを含む|
|User|インスタンス上のアカウント|
|GuildUser|特定Guildのメンバー。ニックネームとロールを持つ|
|Channel|会話、カテゴリ、音声、リンクなどの場所|
|Message|チャンネルに投稿されたメッセージ|
|Role|Guild内の権限と表示のまとまり|
|Snowflake|通常`ulong`で扱う識別子|
|REST|必要なデータ取得や変更を行うHTTP API|
|Gateway|イベントを継続して受信するWebSocket接続|
|LiveKit|音声を運ぶWebRTCクライアント基盤|

`IUser`などの`I`から始まる型は共通インターフェイスです。`RestUser`はREST側の実体、`SocketUser`はGatewayのキャッシュと連動する実体です。Socketキャッシュに見つからないことは、サーバーに存在しないことを必ずしも意味しません。

アプリケーションID、クライアントシークレット、Botトークンは別の値です。Botログインでは`TokenType.Bot`とBotトークンを使います。HTTPの`Bot `接頭辞やGatewayでのトークン形式の処理はSDKに任せ、文字列を手動で加工しません。

Discordの同名リソースとFluxerのリソースは別物です。外部Discord.NETオブジェクトを移行するときは、必要に応じて`FluxerFramework.Interop`と明示的なID対応表を使います。
