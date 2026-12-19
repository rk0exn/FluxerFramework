author、footer、field を個別に構築して Embed にまとめます。

```csharp
var author = new EmbedAuthorBuilder().WithName("FluxerFramework Bot");
var footer = new EmbedFooterBuilder().WithText("検証環境");
var field = new EmbedFieldBuilder()
    .WithName("結果")
    .WithValue("正常に処理しました。")
    .WithInline(true);
var embed = new EmbedBuilder()
    .WithAuthor(author)
    .WithFooter(footer)
    .AddField(field)
    .Build();
```

画像を付ける場合は、呼び出し元が管理する URL を `WithIconUrl` などへ渡します。builder は独立した値であり、ユーザーやギルドの作成・取得を行いません。
