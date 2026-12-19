---
uid: Guides.ContextCommands.Creating
title: "コンテキストコマンド定義の移行"
---

# ユーザー・メッセージコマンドの定義

FluxerFrameworkの`UserCommandBuilder`と`MessageCommandBuilder`は、移植元のコマンド定義を値として表すために残っています。現在のFluxerにメニュー項目を登録する手順ではありません。[サービスの提供状況](xref:Guides.SlashCommands.Intro)を先に確認してください。

```csharp
using FluxerFramework;

// ローカルの互換定義。Fluxerへの登録要求は送信しません。
var userDefinition = new UserCommandBuilder().WithName("プロフィール").Build();
var messageDefinition = new MessageCommandBuilder().WithName("内容を確認").Build();
```

移行時には定義の名前に加え、対象の種類、実行者の権限、取得可能なチャンネルを整理します。ユーザーを対象とする処理は`!profile <ID>`、メッセージを対象とする処理は`!inspect <channel-id> <message-id>`へ割り当てられます。IDだけでは閲覧権限を証明できないため、処理時に対象を取得し、実行者にも操作を許可するか確認してください。

グローバル／ギルド別の登録数やメニュー表示の条件をFluxerに引き継ぐことはできません。実際の入力処理には[Commands](xref:Guides.TextCommands.Intro)を使います。
