Unicode 絵文字でリアクションする例です。

```csharp
static async Task SendAndReactAsync(IMessageChannel channel)
{
    var message = await channel.SendMessageAsync("確認用メッセージ");
    await message.AddReactionAsync(new Emoji("✅"));
}
```

独自絵文字を使う場合は、その Fluxer インスタンスで取得した `GuildEmote` などを渡します。`Emote.Parse` が文字列を解析できても、対象の存在や利用権限は確認されません。
