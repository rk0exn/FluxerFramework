---
uid: FluxerFramework.DiscordComparers.ChannelComparer
summary: *content
---

チャンネルを ID に基づいて比較する `IEqualityComparer<IChannel>` を取得します。比較は別サービスのリソース対応付けを行いません。

---
uid: FluxerFramework.DiscordComparers.GuildComparer
summary: *content
---

ギルドを ID に基づいて比較する `IEqualityComparer<IGuild>` を取得します。Discord と Fluxer の ID 対応には、明示的なマッピングを使ってください。

---
uid: FluxerFramework.DiscordComparers.MessageComparer
summary: *content
---

メッセージを ID に基づいて比較する `IEqualityComparer<IMessage>` を取得します。メッセージ本文の一致を確認する比較ではありません。

---
uid: FluxerFramework.DiscordComparers.RoleComparer
summary: *content
---

役職を ID に基づいて比較する `IEqualityComparer<IRole>` を取得します。名前や権限の同一性を保証しません。

---
uid: FluxerFramework.DiscordComparers.UserComparer
summary: *content
---

ユーザーを ID に基づいて比較する `IEqualityComparer<IUser>` を取得します。プロフィールの同一性や外部アカウントの対応は判定しません。
