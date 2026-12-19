---
uid: Guides.SlashCommands.Choices
title: "選択肢を持つコマンドの移行"
---

# 選択肢をサーバー側で検証する

スラッシュコマンドの選択肢は、移植元では入力UIと値の制約を兼ねていました。現在のFluxerではそのUIを利用できないため、利用者が送った引数をBot側で検証します。[提供状況](xref:Guides.SlashCommands.Intro)

例えば評価コマンドは`!rating 1`から`!rating 5`までを受け付け、範囲外や数値以外には使い方を返します。候補名を使うなら`low`、`normal`、`high`などの対応表を1か所に持ち、説明文と判定で共有してください。

```csharp
static bool TryReadRating(string input, out int rating)
{
    return int.TryParse(input, out rating) && rating is >= 1 and <= 5;
}
```

`SlashCommandOptionBuilder.AddChoice`や`Choice`属性は互換定義に残せますが、現在のFluxerが候補を表示・強制するという意味ではありません。数値の範囲、文字列の正規化、権限、受付期限は実際の処理でも確認します。複雑な入力にはCommandsのTypeReaderを使えます。
