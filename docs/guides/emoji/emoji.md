---
uid: Guides.Emoji
title: Emoji
---

# 絵文字とリアクション

FluxerFrameworkでは、Unicode絵文字を`Emoji`、カスタム絵文字を`Emote`で表します。両者は`IEmote`としてリアクションAPIへ渡せます。

```csharp
using FluxerFramework;

await message.AddReactionAsync(new Emoji("👍"));
var custom = Emote.Parse("<:sample:123456789012345678>");
// 上のIDは書式の例。実在し、利用可能なFluxer絵文字へ置き換える。
await message.AddReactionAsync(custom);
```

`:thumbsup:`のような短縮名は、任意のAPIで自動的にUnicodeへ展開されるものではありません。Unicode文字そのもの、または実在するカスタム絵文字の名前とIDを渡します。

## Guildの絵文字

Guildの一覧から取得した`GuildEmote`は、名前・IDに加えてGuild固有の情報を保持します。別サービスの絵文字IDをそのまま送信しても対応するFluxer絵文字にはなりません。外部Discord.NET値を変換するときは、値のコピーと実リソースの対応付けを分けてください。

FluxerFrameworkはリアクションのURLパスをエンコードします。アプリから絵文字文字列を事前にURLエンコードして渡すと二重変換になります。通常の`Emoji`または`Emote`を渡します。

現状、バーストリアクションや絵文字のロール制限など、Fluxerへ同じ意味で送れない指定は明示的な例外になる場合があります。型が受け入れる設定とサーバー側の機能を区別してください。

実Bot検証では通常リアクションの追加・取得を確認しています。カスタム絵文字作成やすべてのアニメーション形式の検証を意味しません。詳細は[FluxerのGuild絵文字API](https://docs.fluxer.com/http-api/guild-emojis/)を参照してください。
