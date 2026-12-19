---
uid: FluxerFramework.GuildChannelProperties
example: [*content]
---

ギルドチャンネル名を変更する例です。`channel` は取得済みの `IGuildChannel` です。

```csharp
await channel.ModifyAsync(properties => properties.Name = "bot-log");
```

必要な権限とサーバー側の上限を確認してください。

---
uid: FluxerFramework.TextChannelProperties
example: [*content]
---

テキストチャンネルの説明を変更します。

```csharp
await textChannel.ModifyAsync(properties =>
{
    properties.Name = "bot-log";
    properties.Topic = "Bot の処理結果";
});
```

指定しない Optional 値と、明示的な `null` は区別されます。

---
uid: FluxerFramework.VoiceChannelProperties
example: [*content]
---

音声チャンネルの参加人数上限を変更する例です。

```csharp
await voiceChannel.ModifyAsync(properties => properties.UserLimit = 5);
```

RTC リージョンを変更する場合は Fluxer の `UpdateRtcRegion` 権限も確認します。音声参加自体は `ConnectAsync` で行います。

---
uid: FluxerFramework.EmoteProperties
example: [*content]
---

取得済みのギルド絵文字を更新する例です。

```csharp
await guild.ModifyEmoteAsync(emote, properties => properties.Name = "approved");
```

Fluxer で表現できない役職による絵文字制限は、SDK が明示的に拒否します。

---
uid: FluxerFramework.MessageProperties
example: [*content]
---

送信済みメッセージの本文を変更します。

```csharp
var message = await channel.SendMessageAsync("処理中");
await message.ModifyAsync(properties => properties.Content = "処理完了");
```

Embed や添付の変更では、未指定と明示的な空の値を区別してください。

---
uid: FluxerFramework.GuildProperties
example: [*content]
---

ギルド名を変更する例です。

```csharp
await guild.ModifyAsync(properties => properties.Name = "FluxerFramework テスト");
```

ギルド設定には接続先で未提供の互換プロパティも含まれます。サポートされる項目は Fluxer の現行 API を参照してください。

---
uid: FluxerFramework.RoleProperties
example: [*content]
---

取得済み役職の表示を変更する例です。

```csharp
await role.ModifyAsync(properties =>
{
    properties.Name = "Bot 管理";
    properties.Color = Color.Gold;
    properties.Hoist = true;
});
```

役職階層や管理対象の制限により、権限があっても更新できない場合があります。

---
uid: FluxerFramework.GuildUserProperties
example: [*content]
---

取得済みメンバーのニックネームを変更する例です。

```csharp
await guildUser.ModifyAsync(properties => properties.Nickname = "テストユーザー");
```

権限と役職階層を確認してください。音声移動、ミュートなどは他の接続にも影響する場合があります。

---
uid: FluxerFramework.SelfUserProperties
example: [*content]
---

ログイン中の Bot のユーザー名を変更する例です。

```csharp
await selfUser.ModifyAsync(properties => properties.Username = "FluxerFrameworkBot");
```

更新頻度や入力の条件は接続先の API に従います。アバターなどのアップロードではストリームの寿命も管理してください。

---
uid: FluxerFramework.WebhookProperties
example: [*content]
---

取得済み Webhook の設定を変更する例です。

```csharp
await webhook.ModifyAsync(properties => properties.Name = "FluxerFramework 通知");
```

Webhook の型互換性と、接続先での操作対応・検証範囲は別です。現在の README と API 仕様を確認してください。
