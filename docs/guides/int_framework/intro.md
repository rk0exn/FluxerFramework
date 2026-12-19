---
uid: Guides.IntFw.Intro
title: "InteractionServiceの移行方針"
---

# FluxerFrameworkとInteractionService

`FluxerFramework.Interactions`パッケージは、Discord.NET 3.20.2のInteraction関連コードを移すための互換APIを含みます。現行FluxerではBotのInteraction入力が提供されていないため、これをBotの起動手順として組み込む必要はありません。[公式の提供状況](https://fluxer.com/help/slash-commands)

現在のBotでは`FluxerFramework.Commands`の`CommandService`と`ModuleBase<SocketCommandContext>`を使い、`MessageReceived`からプレフィックスコマンドを実行します。[Commandsの導入](xref:Guides.TextCommands.Intro)

| 移植元の構成 | 現在の移行先 |
| --- | --- |
| `InteractionModuleBase` | Commandsの`ModuleBase` |
| `SlashCommand`属性 | Commandsの`Command`属性 |
| `InteractionContext` | `SocketCommandContext` |
| InteractionのTypeConverter | メッセージ引数のTypeReader |
| `RespondAsync`・`FollowupAsync` | 通常の返信・メッセージ編集 |

コンストラクター注入で使う業務サービスは、入力方式を知らない設計にすると再利用できます。入力の解析、実行者の権限、処理本体、結果の表示を分けてください。

InteropでInteractionのbuilderや値を変換しても、サービス側の未提供機能は有効になりません。また、属性の探索、リフレクション、式のコンパイルを使うフレームワーク全体のNativeAOT動作は保証されません。固定形JSONのソース生成とは区別して評価してください。
