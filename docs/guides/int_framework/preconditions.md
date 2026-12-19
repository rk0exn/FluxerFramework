---
uid: Guides.IntFw.Preconditions
title: "実行前の検証を移す"
---

# Preconditionsの役割

preconditionは、コマンドの処理本体を実行してよいか判定するBot側の仕組みです。現在のFluxer向けには`FluxerFramework.Commands`のpreconditionを使います。`FluxerFramework.Interactions`に同名の属性があっても、異なる実行コンテキスト用です。[移行方針](xref:Guides.IntFw.Intro)

移す条件を「入力された場所」「実行者」「Botの権限」「対象との関係」に分けると、失敗の理由を整理できます。

- `RequireContext`でギルド・DMなどの受付範囲を決める。
- `RequireUserPermission`で実行者の権限を確認する。
- `RequireBotPermission`でBot自身の権限を確認する。
- 業務上の条件は独自のpreconditionやサービスで検証する。

複数条件をORで扱うときは、どの条件だけで許可になるかを明確にします。権限不足の別経路を意図せず許可しないようにしてください。

preconditionはコマンドを画面から隠す仕組みではなく、実行時の判定です。重要な更新には処理直前の再検証とAPIのアクセス拒否の扱いも必要です。[Commands側の説明](xref:Guides.TextCommands.Preconditions)を参照してください。
