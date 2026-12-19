---
uid: FluxerFramework.IEmote
seealso:
    - linkId: FluxerFramework.Emote
    - linkId: FluxerFramework.Emoji
    - linkId: FluxerFramework.GuildEmote
    - linkId: FluxerFramework.IUserMessage
remarks: *content
---

Unicode の @FluxerFramework.Emoji と、独自画像の @FluxerFramework.Emote を共通に扱います。通常リアクションなどの API へ渡せます。利用可能な絵文字と権限は接続先の Fluxer が決定します。

---
uid: FluxerFramework.Emote
seealso:
    - linkId: FluxerFramework.IEmote
    - linkId: FluxerFramework.GuildEmote
    - linkId: FluxerFramework.Emoji
    - linkId: FluxerFramework.IUserMessage
remarks: *content
---

独自絵文字の名前、ID、アニメーション状態を表します。`<:name:id>` またはアニメーション用の `<a:name:id>` を解析できますが、解析だけではサーバーへの問い合わせを行いません。Discord 由来の ID は、そのまま Fluxer の絵文字として利用できません。

---
uid: FluxerFramework.Emoji
seealso:
    - linkId: FluxerFramework.Emote
    - linkId: FluxerFramework.GuildEmote
    - linkId: FluxerFramework.Emoji
    - linkId: FluxerFramework.IUserMessage
remarks: *content
---

Unicode 文字列で絵文字を表します。`new Emoji("🙃")` のように作成します。`:name:` の短縮名を Unicode へ変換するクラスではありません。複数コードポイントの絵文字は、必要な文字列全体を渡してください。

---
uid: FluxerFramework.IEmote
example: [*content]
---

[!include[リアクションの例](IEmote.Inclusion.md)]

---
uid: FluxerFramework.Emoji
example: [*content]
---

[!include[Unicode 絵文字の例](IEmote.Inclusion.md)]

---
uid: FluxerFramework.Emote
example: [*content]
---

[!include[絵文字を渡す例](IEmote.Inclusion.md)]

---
uid: FluxerFramework.GuildEmote
example: [*content]
---

ギルドの絵文字一覧から取得した値は、元のギルドや利用条件も確認して使います。

[!include[絵文字を渡す例](IEmote.Inclusion.md)]
