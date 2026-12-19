---
uid: Guides.Modals.Intro
title: "モーダル互換APIと入力設計"
---

# モーダルを利用していたBotの移行

2026年11月7日に確認した公式案内では、FluxerはBot用モーダルを提供していません。`ModalBuilder`、`ModalSubmitted`、`RespondWithModalAsync`がFluxerFrameworkに存在しても、Fluxer上に入力フォームが開くことを意味しません。[公式案内](https://fluxer.com/help/slash-commands)

移植時にはモーダルの各項目を、アプリケーションの入力仕様へ取り出します。項目名、必須条件、長さ、選択肢、検証エラー、保存先を定義し、現在の入力には[Commands](xref:Guides.TextCommands.Intro)を使います。

| 元のフォーム | 移行の例 |
| --- | --- |
| 単一の短い入力 | `!set-name <名前>` |
| 複数の設定 | 個別の設定コマンドと`!settings show` |
| 最終確認 | 期限付き受付番号を使った確認コマンド |
| 添付ファイル | 通常メッセージの`Attachments`を調べる |

外部ライブラリが返すモーダル値の変換は`FluxerFramework.Interop`で行えます。値の変換と利用者からの入力受付は別の処理です。フォームの型を変換しても、未提供のサービス機能は有効になりません。
