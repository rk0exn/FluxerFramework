---
uid: FAQ.Interactions.Framework
title: "Interactionフレームワーク移行FAQ"
---

# フレームワーク移行のFAQ

## InteractionServiceを新しいFluxer Botで使うべきですか

現在の入力処理には[Commands](xref:Guides.TextCommands.Intro)を使ってください。`FluxerFramework.Interactions`は移植コード用の互換APIを含みますが、現行FluxerにBot Interactionはありません。[提供状況](xref:Guides.IntFw.Intro)

## 属性だけをCommandsへ付け替えられますか

似た名前の属性でも名前空間とコンテキストが異なります。`FluxerFramework.Commands`の属性を選び、入力をメッセージ引数へ移します。返信、認可、引数変換も個別に確認してください。

## 依存サービスは再利用できますか

処理本体をInteractionに依存しないサービスとして分けていれば再利用できます。Interactionコンテキストをサービスへ渡す代わりに、実行者、ギルド、検証済み引数を明示的に渡します。

## preconditionでコマンドを隠せますか

現在のプレフィックスコマンドに表示メニューはありません。preconditionは実行を許可する判定です。ヘルプの表示を制限しても、処理自体の認可は省略できません。

## NativeAOTではコンパイル済みラムダを有効にしますか

動的コンパイルの設定だけでNativeAOT対応にはなりません。フレームワークの型探索や独自モジュールを含めて個別に検証します。
