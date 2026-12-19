---
uid: FAQ.Basics.ChannelInheritance
title: Channel Inheritance
---

# チャンネルの型

取得したチャンネルの機能はインターフェースで確認します。以下は Bot でよく使う型の対応です。実装されている型が、接続先で提供される全機能を保証するわけではありません。

| 型 | 用途 |
| --- | --- |
| `IChannel` | ID と種類を持つチャンネルの共通部分 |
| `IGuildChannel` | ギルドに属するチャンネル |
| `IMessageChannel` | メッセージの送信・取得 |
| `ITextChannel` | ギルドのテキストチャンネル |
| `IVoiceChannel` | 音声参加と音声チャンネル設定 |
| `ICategoryChannel` | チャンネルをまとめるカテゴリ |
| `ILinkChannel` | Fluxer のリンクチャンネル（種類 998） |
| `IDMChannel` | ダイレクトメッセージ |

複数の機能を持つ型があります。`ChannelType` の数値だけで操作可能と判断せず、`channel is IMessageChannel` など、必要なインターフェースを調べてください。

Discord.NET 由来の Forum、Stage、Media などの型も API 互換用に存在します。サービス側の対応と SDK での動作確認は個別に確認してください。
