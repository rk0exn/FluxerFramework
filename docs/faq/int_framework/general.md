---
uid: FAQ.Interactions.General
title: "Interactionの提供状況と応答FAQ"
---

# Interactionに関するFAQ

## コマンドやボタンが表示されません

2026年11月7日に確認した公式案内では、FluxerのBot用スラッシュコマンド、ボタン、選択メニュー、モーダルは未提供です。再登録やクライアントの再読込では追加されません。[公式案内](https://fluxer.com/help/slash-commands)

## RespondAsync・DeferAsync・FollowupAsyncは使えますか

これらは互換Interactionオブジェクトの応答メソッドです。通常のFluxerメッセージへ返答するには、`IMessageChannel.SendMessageAsync`やCommandsの`ReplyAsync`を使います。

## 3秒以内に応答する必要がありますか

移植元のInteraction応答期限を、通常のメッセージコマンドへ適用する必要はありません。処理にはBot自身の期限やキャンセルを設け、Gatewayのイベント処理が長く止まらないようにします。

## コマンド登録のOAuthスコープが不足していますか

Discordの`applications.commands`スコープをFluxer向けの解決方法として追加しないでください。現在の入力方式は[Commands](xref:Guides.TextCommands.Intro)です。

## 非公開の応答はどうしますか

通常の公開メッセージを`ephemeral`指定で実行者専用にはできません。[非公開応答の移行](xref:Guides.SlashCommands.Ephemeral)を確認してください。
