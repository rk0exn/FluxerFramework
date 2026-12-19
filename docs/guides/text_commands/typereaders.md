---
uid: Guides.TextCommands.TypeReaders
title: Type Readers
---

# 引数をTypeReaderで変換する

テキストコマンドは、受け取った文字列をパラメーターの型へ変換してからメソッドを実行します。組み込みの数値、真偽値、文字列、日時、列挙型、対応するエンティティ型などには既定のReaderがあります。

独自の値オブジェクトを受け取りたい場合は`TypeReader`を実装し、モジュールを登録する前に追加します。

```csharp
using FluxerFramework.Commands;

public readonly record struct PositiveCount(int Value);

public sealed class PositiveCountReader : TypeReader
{
    public override Task<TypeReaderResult> ReadAsync(
        ICommandContext context, string input, IServiceProvider services)
    {
        var result = int.TryParse(input, out var value) && value > 0
            ? TypeReaderResult.FromSuccess(new PositiveCount(value))
            : TypeReaderResult.FromError(CommandError.ParseFailed, "正の整数を指定してください。");
        return Task.FromResult(result);
    }
}

// 起動時: commands.AddTypeReader<PositiveCount>(new PositiveCountReader());
```

Readerでは、入力が不正な通常ケースを例外ではなく失敗結果として返します。パース成功は業務処理の実行許可ではありません。権限や操作対象の確認は[事前条件](xref:Guides.TextCommands.Preconditions)または業務処理でも行います。

## エンティティの解決

ユーザー名や表示名は重複・変更があり得ます。重要な操作はIDで対象を確認し、Guildと対象の関係を検証してください。キャッシュにないメンバーをReaderが必ず見つけられるとは仮定しません。必要なら明示的なREST取得を行うReaderをアプリ側で用意します。

固定されたプリミティブReaderにはNativeAOTを意識した登録がありますが、任意の実行時型・列挙型・属性探索をすべて静的化したという意味ではありません。公開するアプリで使うReaderを確認してください。
