---
uid: FluxerFramework.Commands.OverrideTypeReaderAttribute
remarks: *content
---

コマンド引数で使う `FluxerFramework.Commands.TypeReader` を個別に指定します。型全体の既定 reader を変えずに、特定のパラメーターだけ別の解釈を行う用途に使います。指定する reader はフレームワークから生成できるように設定してください。

---
uid: FluxerFramework.Commands.OverrideTypeReaderAttribute
examples: [*content]
---

```csharp
[Command("show")]
public Task ShowAsync(
    [OverrideTypeReader(typeof(MyUserTypeReader))] IUser user)
    => ReplyAsync($"ID: {user.Id}");
```

`MyUserTypeReader` はアプリケーションで定義する reader です。曖昧な名前入力では誤った対象を選ばず、必要なら ID の入力を要求してください。
