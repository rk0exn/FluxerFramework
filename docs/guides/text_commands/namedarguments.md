---
uid: Guides.TextCommands.NamedArguments
title: Named Arguments
---

# 名前付き引数を使う

オプションの多いテキストコマンドでは、`[NamedArgumentType]`を付けたクラスを最後の引数に指定できます。プロパティ名と`:`で値を指定し、省略したプロパティには初期値が残ります。

```csharp
using FluxerFramework.Commands;

[NamedArgumentType]
public sealed class ListOptions
{
    public int Count { get; set; } = 10;
    public string Label { get; set; } = "all";
}

public sealed class ListModule : ModuleBase<SocketCommandContext>
{
    [Command("list")]
    public Task ListAsync(ListOptions options)
        => ReplyAsync($"count={options.Count}, label={options.Label}");
}
```

入力例は`!list count: 5 label: "two words"`です。空白を含む値は引用符で囲みます。コマンドの接頭辞はアプリのハンドラーが決めます。

## 制約

名前付き引数のコンテナーは一つだけとし、引数リストの最後へ置きます。必須の位置引数があれば、その前に宣言してください。コンテナーの型には作成可能な既定コンストラクターと、値を設定できる公開プロパティが必要です。

各プロパティは対応するTypeReaderで変換されます。解析できる数値でも、件数の上限など業務上の制約を別に確認します。任意のプロパティ名や入力から外部の型を生成する設計にはしません。

このReaderはプロパティのリフレクションとセッターの呼び出しを使用します。名前付き引数全体のNativeAOT対応は、固定プリミティブReaderの検証からは導けません。対象の型がトリミングされないことと、公開後の実行結果を確認してください。
