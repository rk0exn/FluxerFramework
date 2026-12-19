---
uid: FAQ.Interactions.Manual
title: "互換builderを直接扱う場合のFAQ"
---

# 手動で定義値を扱う場合

## builderのBuildが成功すれば送信できますか

いいえ。builderの検証は互換モデルの構造に対するものです。現在のFluxerがその機能を提供するかは別に確認します。[提供状況](xref:Guides.SlashCommands.Intro)

## builderの検証例外が出たときはどうしますか

名前、必須値、子要素の種類、数値範囲などを確認します。移植元由来の制限を満たしてもFluxerへの登録が可能になるわけではありません。型を保管・変換する用途なら、送信コードとは切り離して検証してください。

## 外部ライブラリがDiscord.NETの定義を返します

`FluxerFramework.Interop`を参照し、対応する値へ`ToFluxer()`を使えます。接続済みクライアントやライブリソースは単純なbuilder変換とは異なります。リソースを移す場合はFluxer側の実在する対象との対応が必要です。

## 新しく入力処理を書く場合はどうしますか

現在のBotでは[Commands](xref:Guides.TextCommands.Intro)へコマンド名・引数・認可条件を定義します。未提供の登録APIへ要求を繰り返す構成にはしないでください。
