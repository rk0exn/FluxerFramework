---
uid: Guides.MessageComponents.Intro
title: "コンポーネント互換モデルの位置付け"
---

# メッセージコンポーネントを移行する

現在のFluxerではBotがボタンやメニューを表示できません。`ComponentBuilder`、`ButtonBuilder`、`SelectMenuBuilder`はFluxerFrameworkに残る互換モデルであり、送信可能な機能の一覧ではありません。[公式の提供状況](https://fluxer.com/help/slash-commands)

既存ライブラリが作ったコンポーネントは`FluxerFramework.Interop`の`ToFluxer()`で対応する値へ移せます。その変換は構造の変換であり、クリックイベントやFluxer上のUIを作るものではありません。

| コンポーネントの用途 | 現在の設計例 |
| --- | --- |
| 実行ボタン | `!run <対象ID>` |
| 選択メニュー | `!choose <候補番号>` |
| 外部リンク | 通常のメッセージ内のURL |
| ページ送り | `!list <ページ番号>` |

リアクションを簡易入力に使う場合も、メッセージID、実行者、絵文字、期限を照合します。利用者の権限を確認せずに役職付与や削除などの処理を始めないでください。
