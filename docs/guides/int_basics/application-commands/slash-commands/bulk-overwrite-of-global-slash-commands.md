---
uid: Guides.SlashCommands.BulkOverwrite
title: "コマンド定義集合の移行"
---

# 一括登録コードを整理する

`BulkOverwriteGlobalApplicationCommandsAsync`などのメソッドは互換APIとして存在しますが、現在のFluxerにBotスラッシュコマンドを登録する手段として案内できません。[提供状況](xref:Guides.SlashCommands.Intro)

元の一括登録処理が持つコマンドの一覧は、移行時の仕様表として利用できます。各定義に対応するプレフィックス、引数、必要権限、ヘルプを割り当て、使わない定義を整理します。

| 定義の情報 | 移行先で使う場所 |
| --- | --- |
| 名前と説明 | `!help`の一覧 |
| オプション | Commandsの引数とTypeReader |
| グループ | Commandsの`Group`と子コマンド |
| 権限条件 | 実行時のpreconditionとサービス側の判定 |

起動のたびに互換登録APIへ送信する処理は不要です。現在のCommandsでは、Botプロセス内にモジュールを読み込み、通常のメッセージからコマンドを実行します。グローバル登録の伝播待ちや再登録で問題を解決しようとせず、[Commandsの導入](xref:Guides.TextCommands.Intro)を確認してください。
