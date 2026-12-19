---
uid: Guides.SlashCommands.Intro
title: "FluxerFrameworkのアプリケーションコマンド互換API"
---

# アプリケーションコマンドの移行

2026年11月7日に確認したFluxer公式案内では、Botのスラッシュコマンド、コンテキストメニュー、ボタン、セレクトメニュー、モーダルは未提供です。現在のBot入力には通常のメッセージを使います。[公式の提供状況](https://fluxer.com/help/slash-commands)

FluxerFrameworkはDiscord.NET 3.20.2を基準に、`SlashCommandBuilder`、`UserCommandBuilder`、`MessageCommandBuilder`などの型を`FluxerFramework`名前空間に残しています。これらは移植コードのコンパイル、値の編集、外部ライブラリとの変換に使う互換APIです。`Build()`の成功からFluxerへの登録や画面表示を判断することはできません。

| 移植元の入力 | 現在のFluxerFrameworkでの設計 |
| --- | --- |
| `/help` | `!help`を受け取るメッセージコマンド |
| ユーザーのメニュー | `!profile <ユーザーID>` |
| メッセージのメニュー | `!inspect <チャンネルID> <メッセージID>` |
| 候補・フォーム | 明示的な引数、ヘルプ、必要なら期限付き会話 |

`applications.commands`スコープやDiscordの登録上限をFluxerの仕様として適用しないでください。Botの招待・権限はFluxer側で設定します。実装は[Commandsの導入](xref:Guides.TextCommands.Intro)から始め、外部のDiscord.NET値は`FluxerFramework.Interop`の明示的な`ToFluxer()`変換で扱います。
