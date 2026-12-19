---
uid: FluxerFramework.Commands.CommandException
remarks: *content
---

コマンド実行中の例外を表します。`CommandService.Log` の `LogMessage.Exception` と、`CommandService.CommandExecuted` の結果を確認してください。非同期実行では `ExecuteAsync` の初期結果だけで完了を判断できません。ログへ Bot トークンや個人情報を含めないでください。

---
uid: FluxerFramework.Commands.CommandException
example: [*content]
---

`FluxerFramework.Commands` のログから、実行元コマンドと元の例外を確認する例です。

```csharp
static Task LogAsync(LogMessage message)
{
    if (message.Exception is CommandException error)
        Console.Error.WriteLine($"{error.Command.Name}: {error.InnerException?.GetType().Name}");
    return Task.CompletedTask;
}
```

実際のアプリケーションでは、失敗した処理と再試行の可否を呼び出し元で扱います。
