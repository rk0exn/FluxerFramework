---
uid: Guides.TextCommands.PostExecution
title: Post-command Execution Handling
---

# 実行結果と失敗を処理する

`CommandService.ExecuteAsync()`は、検索・引数の変換・事前条件・実行の結果を返します。失敗をユーザーへ伝える場合は、例外の全文や内部設定をそのままメッセージへ送らないでください。

```csharp
commands.CommandExecuted += async (command, context, result) =>
{
    if (!result.IsSuccess)
    {
        Console.WriteLine($"Command failed: {result.Error}");
        await context.Channel.SendMessageAsync("コマンドを実行できませんでした。");
    }
};
```

コマンドが解決できなかった場合は`command`が未指定のことがあります。常に`command.Value`へアクセスせず、必要なら`IsSpecified`で確認します。

## 非同期の実行モード

`RunMode.Async`など、コマンド本体を別の非同期経路で進める設定では、`ExecuteAsync()`の戻り値だけで最終的な成功・失敗を把握できない場合があります。最終結果の記録には`CommandExecuted`を使い、処理中のスコープや接続を早く破棄しないようにします。

戻り値の処理とイベントの両方で同じ失敗応答を送ると、二重返信になります。どちらがユーザー応答を担当するかを一つに決めてください。ログは、入力エラーと通信・実装エラーを区別できる程度に記録します。

## モジュールのフック

`BeforeExecuteAsync`や`AfterExecuteAsync`はモジュール単位の前後処理に使えます。リソースの確実な解放はフックだけへ依存させず、所有する処理内で`try/finally`や`using`を使用してください。終了時は受け付けたジョブの完了も管理します。
