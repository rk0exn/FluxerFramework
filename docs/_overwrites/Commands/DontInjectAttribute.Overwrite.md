---
uid: Fluxer.Commands.DontInjectAttribute
remarks: *content
---

モジュールの設定可能な公開プロパティを、フレームワークによる自動注入の対象から外します。アプリケーションで値を設定・管理する場合に使います。コンストラクター引数の依存解決やサービスの登録とは別の指定です。

---
uid: Fluxer.Commands.DontInjectAttribute
example: [*content]
---

```csharp
public sealed class ExampleModule : ModuleBase<SocketCommandContext>
{
    [DontInject]
    public string DisplayName { get; set; } = "FluxerSharp";
}
```

実行をまたぐ共有状態には、適切な寿命で登録したサービスを使ってください。
