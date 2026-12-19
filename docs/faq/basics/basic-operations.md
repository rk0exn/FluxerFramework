---
uid: FAQ.Basics.BasicOp
title: Basic Operations Questions
---

# 基本操作

FluxerFramework のパッケージ名と公開名前空間は、どちらも `FluxerFramework.*` です。`DiscordSocketClient` などの型名は Discord.NET 3.20.2 からの移行を考慮して維持しています。

## チャンネルを取得して送信する

`GetChannel` はキャッシュを参照し、見つからなければ `null` を返します。すべてのチャンネルでメッセージを送れるわけではないため、パターンマッチで @FluxerFramework.IMessageChannel を確認します。

```csharp
using FluxerFramework;
using FluxerFramework.WebSocket;

static async Task SendAsync(DiscordSocketClient client, ulong channelId)
{
    if (client.GetChannel(channelId) is IMessageChannel channel)
        await channel.SendMessageAsync("FluxerFramework からこんにちは");
}
```

起動時は `Ready` を待ってからキャッシュを使います。キャッシュにない対象を取得する必要がある場合は、対応する非同期 REST API を使ってください。取得できない理由には、ID の間違い、未参加、権限不足、削除済みの対象があります。

## メッセージの送信元を調べる

`message.Channel.Id` はチャンネル ID です。`message.Channel is IGuildChannel guildChannel` が成立すれば `guildChannel.GuildId` を使えます。DM にはギルドがないため、無条件にギルド型へキャストしないでください。

## Embed とリアクション

@FluxerFramework.EmbedBuilder を `Build()` して `SendMessageAsync(embed: ...)` に渡します。説明やフィールドのリンクは `[表示文字](https://example.com/)` 形式で記述できます。表示結果や上限は接続先 Fluxer の仕様にも依存します。

Unicode リアクションには `new Emoji("😀")` を使います。独自絵文字には、その Fluxer インスタンスに実在する @FluxerFramework.GuildEmote または @FluxerFramework.Emote を渡します。Discord の絵文字 ID をそのまま使っても、Fluxer の絵文字にはなりません。

```csharp
var message = await channel.SendMessageAsync("受信を確認しました");
await message.AddReactionAsync(new Emoji("✅"));
```

通常リアクションの追加・取得は実 Bot で検証済みです。Discord 固有の Burst リアクションは未対応で、対応 API は例外を返します。

## レート制限

SDK は Fluxer の HTTP 応答ヘッダーを基に、ルート単位・全体の待機時間を処理します。小数秒も扱います。大量の並列リクエストを発生させる前に、アプリケーション側でも処理件数やキャンセルを制御してください。例外の HTTP ステータス、`FluxerCode`、フィールドエラーを確認すると原因を絞れます。

サービスの現行仕様は [Fluxer HTTP API](https://docs.fluxer.com/http-api/) を参照してください。
