---
uid: FluxerFramework.Commands.DontAutoLoadAttribute
remarks: *content
---

`FluxerFramework.Commands` のモジュールをアセンブリから探索する際、この属性を付けたクラスを自動登録の対象から外します。特定の構成だけで使うモジュールは、必要なときに個別登録してください。実行時の型探索は NativeAOT で制限される場合があります。

---
uid: FluxerFramework.Commands.DontAutoLoadAttribute
example: [*content]
---

```csharp
[DontAutoLoad]
public sealed class OptionalModule : ModuleBase<SocketCommandContext>
{
    [Command("status")]
    public Task StatusAsync() => ReplyAsync("稼働中です");
}
```

この属性は Fluxer サーバー側の権限やコマンド公開を変更しません。
