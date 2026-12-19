---
uid: Guides.SlashCommands.Parameters
title: "引数型をFluxerFrameworkへ移す"
---

# 引数の変換と対象の取得

`ApplicationCommandOptionType`や`SocketSlashCommandDataOption`は移植元の構造を保持する互換型です。現在のBot入力は通常のメッセージであり、Fluxerがスラッシュ引数を解決して渡す処理は利用できません。[提供状況](xref:Guides.SlashCommands.Intro)

| 元の引数 | プレフィックスコマンドでの扱い |
| --- | --- |
| 文字列 | 空白・引用符・長さの扱いを定義する |
| 整数・小数 | 範囲とカルチャーを明示して変換する |
| 真偽値 | 受け付ける表記を決める |
| ユーザー・役職・チャンネル | Fluxer側のIDやメンションを解決する |
| 添付ファイル | 受信メッセージの`Attachments`を調べる |
| サブコマンド | Commandsのグループへ移す |

`ulong`のIDを受け取れても、そのリソースが存在する、同じギルドに属する、実行者が操作できるとは限りません。取得後に関係と権限を確認します。`Optional<T>`を使う値では、未指定と明示的なnullを区別してください。

文字列の解析は[CommandsのTypeReader](xref:Guides.TextCommands.Intro)へ集約し、失敗時には引数名と利用可能な値を短く返します。
