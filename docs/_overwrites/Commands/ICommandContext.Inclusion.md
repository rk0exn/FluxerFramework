Socket メッセージからコマンドの実行コンテキストを作る例です。各変数は呼び出し元で取得済みであるものとします。

```csharp
var context = new SocketCommandContext(client, message);
var result = await commands.ExecuteAsync(context, argumentPosition, services);
if (!result.IsSuccess)
    Console.Error.WriteLine(result.ErrorReason);
```

`argumentPosition` はプレフィックス直後の位置です。DM では `Guild` が存在しないため、ギルドが必要な処理は事前に確認します。非同期コマンドの最終結果は `CommandExecuted` も監視してください。
