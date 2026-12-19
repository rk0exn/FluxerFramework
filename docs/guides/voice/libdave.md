---
uid: Guides.Voice.LibDave
title: Using libdave e2ee
---

# DAVE互換コードとFluxer音声の関係

このページのパスとUIDは既存リンクのために維持しています。現在のFluxerFrameworkでFluxer音声へ参加する際、Discordの`libdave`を配置して有効化する手順は使用しません。

## 現在の接続経路

`SocketVoiceChannel.ConnectAsync()`はFluxer Gatewayの音声参加情報を使い、LiveKit/WebRTC経路を確立します。サーバーがE2EEキーを提供した場合はその参加情報から設定します。ユーザーがBotトークンとは別にDAVEセッションを作成する必要はありません。

通常のPCM送受信については[音声の送信](xref:Guides.Voice.SendingVoice)を参照してください。実Bot間のPCM転送はこのLiveKit経路で確認されています。

## 残されている互換API

`FluxerFramework.Dave`などの従来プロトコル用コードは、Discord.NET 3.20.2由来のAPIと構成を保持するために残っています。その存在やビルド成功は、FluxerサーバーがDiscordのDAVE/UDPプロトコルを提供する証拠ではありません。

外部Discord.NET音声ストリームを`ToFluxer(useOriginalTransport: true)`で包むアダプターも、元のDiscord音声トランスポートを継続使用します。Fluxer音声への参加や、音声接続先の移行を行うものではありません。

LiveKitのネイティブ依存とNativeAOTの検証範囲は別に管理します。暗号方式や接続プロトコルを、従来の設定項目名だけで判断しないでください。
