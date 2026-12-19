---
uid: Guides.ComponentsV2.Intro
title: "Components V2互換モデル"
---

# FluxerFrameworkのComponents V2

`ComponentBuilderV2`などはDiscord.NET 3.20.2由来のレイアウト値を保持する互換モデルです。現行FluxerはBotコンポーネントを提供していないため、V2のレイアウトを送信して表示できるという意味ではありません。[公式の提供状況](https://fluxer.com/help/slash-commands)

このモデルは、移植元の構造を調べる、外部ライブラリが返す値を`ToFluxer()`で変換する、変換前後の内容を比較する、といった用途に使えます。builderの検証はモデル内の構造検証です。

現在のFluxer向けの表示は、本文、Embed、通常の添付ファイルへ再構成します。ボタンや選択メニューを含む処理は[Commands](xref:Guides.TextCommands.Intro)などのメッセージ入力へ移してください。

移植元の画面画像はFluxerFrameworkの表示例には使いません。実際のメッセージ表示はFluxerクライアントやインスタンスの仕様に従います。
