---
uid: Guides.ComponentsV2.Advanced
title: "Components V2の構造を移行する"
---

# 構造を保持し、現在の表示へ変換する

このページは互換モデルを整理するための案内です。Fluxerの現在のBot用UI仕様ではありません。[提供状況](xref:Guides.ComponentsV2.Intro)

| 互換モデルの要素 | 現在の表示・入力への移行例 |
| --- | --- |
| Text Display・Section | 本文、Embedの説明やフィールド |
| Thumbnail・Media Gallery | Embedの画像や通常の添付 |
| File | 通常のファイル送信 |
| Separator・Container | 見出し、段落、複数メッセージ |
| Action Row・Button・Select | コマンド、リンク、必要に応じたリアクション |

外部ライブラリからの変換では、コンポーネントの型、子要素、ID、メディアの参照を保ちます。不明なコンポーネントを勝手に別の型へ置き換えると意味が変わるため、Interopの対応範囲と生JSONの扱いを確認してください。

`MessageFlags.ComponentsV2`を設定しても、現行FluxerにV2表示機能は追加されません。未提供機能の送信エラーを、フラグの不足だけが原因と判断しないでください。

添付参照やURLを表示用の文字列へ変換する際は、実際に取得可能な媒体を使います。移植元のサービス上だけに存在する添付や独自UIの見た目を、Fluxer上の機能として案内しないでください。
