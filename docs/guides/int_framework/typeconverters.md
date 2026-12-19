---
uid: Guides.IntFw.TypeConverters
title: "TypeConverterからTypeReaderへの移行"
---

# 入力値の変換を移す

InteractionServiceの`TypeConverter`は、互換アプリケーションコマンドの引数定義やInteractionデータを扱います。現在のFluxerで通常のメッセージを解析するときは、Commandsの`TypeReader`を使います。[移行方針](xref:Guides.IntFw.Intro)

| 変換の対象 | 処理の要点 |
| --- | --- |
| 数値・日時 | 形式、カルチャー、範囲を明示する |
| enum | 許可した名前と値を対応させる |
| ユーザー・役職・チャンネル | Fluxer側の対象を取得し、利用可能か検証する |
| 独自の設定値 | 文字列解析をサービスへ分けて再利用する |

既存のコンバーターから純粋な解析処理を取り出し、Commandsのコンテキストを受ける部分だけを置き換えます。`FluxerFramework.Interop.ToFluxer()`はDiscord.NET値の型変換であり、利用者の入力文字列の解析には使いません。

変換成功と操作の許可は別に判定します。例えば役職IDを取得できても、その役職を付与してよいとは限りません。

汎用型の探索、リフレクション、動的なコンストラクター呼出しに依存する独自コンバーターは、NativeAOTで個別の検証が必要です。固定型の解析を明示する設計は、その依存を減らせます。
