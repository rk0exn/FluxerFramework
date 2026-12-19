---
uid: FluxerFramework.EmbedBuilder
seealso:
    - linkId: FluxerFramework.EmbedFooterBuilder
    - linkId: FluxerFramework.EmbedAuthorBuilder
    - linkId: FluxerFramework.EmbedFieldBuilder
remarks: *content
---

送信する @FluxerFramework.Embed を構築します。`Build()` の結果を `SendMessageAsync` などへ渡します。builder の検証を通過しても、接続先の上限や権限によって送信が拒否される場合があります。画像 URL には、アプリケーションで利用する実在のメディアを指定してください。

---
uid: FluxerFramework.EmbedBuilder
example: [*content]
---

テキストとフィールドを持つ Embed を作成する例です。

```csharp
var embed = new EmbedBuilder()
    .WithTitle("処理結果")
    .WithDescription("FluxerFramework のメッセージです。")
    .AddField("状態", "完了", inline: true)
    .WithColor(Color.Blue)
    .WithCurrentTimestamp()
    .Build();
await channel.SendMessageAsync(embed: embed);
```

アップロードした画像を参照する場合は、添付名と `attachment://` の名前を一致させます。

```csharp
var embed = new EmbedBuilder()
    .WithImageUrl("attachment://image.png")
    .Build();
await channel.SendFileAsync("image.png", embed: embed);
```

例の `image.png` はアプリケーションで用意するファイルです。旧 Discord のスクリーンショットは同梱しません。
