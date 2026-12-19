---
uid: FluxerFramework.Commands.PreconditionAttribute
remarks: *content
---

モジュールまたはコマンドに実行条件を指定します。権限、利用場所、アプリケーション固有の状態を、処理の開始前に確認できます。

[!include[実行条件](PreconditionAttribute.Remarks.Inclusion.md)]

---
uid: FluxerFramework.Commands.ParameterPreconditionAttribute
remarks: *content
---

個々のコマンド引数に検証条件を指定します。型の変換後に、値の範囲などを確認する用途に使います。

[!include[実行条件](PreconditionAttribute.Remarks.Inclusion.md)]

---
uid: FluxerFramework.Commands.PreconditionAttribute
example: [*content]
---

ギルドのメッセージでのみ実行を認める例です。

```csharp
public sealed class GuildOnlyAttribute : PreconditionAttribute
{
    public override Task<PreconditionResult> CheckPermissionsAsync(
        ICommandContext context, CommandInfo command, IServiceProvider services)
        => Task.FromResult(context.Guild is null
            ? PreconditionResult.FromError("ギルド内で実行してください。")
            : PreconditionResult.FromSuccess());
}
```

サーバー側の権限確認や API 呼び出し時のエラー処理も必要です。

---
uid: FluxerFramework.Commands.ParameterPreconditionAttribute
example: [*content]
---

正の整数だけを受け付けるパラメーター条件の例です。

```csharp
public sealed class PositiveAttribute : ParameterPreconditionAttribute
{
    public override Task<PreconditionResult> CheckPermissionsAsync(
        ICommandContext context, ParameterInfo parameter, object value,
        IServiceProvider services)
        => Task.FromResult(value is int number && number > 0
            ? PreconditionResult.FromSuccess()
            : PreconditionResult.FromError("正の整数を指定してください。"));
}
```

`ParameterInfo` は `FluxerFramework.Commands.ParameterInfo` です。検証に外部 I/O が必要な場合は、その処理を非同期に待機します。
