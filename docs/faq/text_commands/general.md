---
uid: FAQ.TextCommands.General
title: General Questions about Text Commands
---

# テキストコマンド

`FluxerFramework.Commands` は、`!ping` のようなプレフィックス付きメッセージを解釈するコマンドフレームワークです。サービス側のスラッシュコマンド登録とは別の機能です。

## 受信から実行まで

`MessageReceived` では Bot 自身や処理対象外のメッセージを除外し、プレフィックスを確認して `SocketCommandContext` を作成します。`CommandService.ExecuteAsync` に、プレフィックス直後の位置と登録済みサービスを渡します。例は `samples/TextCommandFramework` にあります。

モジュール全体を探索する `AddModulesAsync` と、特定の型を登録する `AddModuleAsync` を区別してください。モジュールのコンストラクターに必要な依存は、登録・実行時に使う `IServiceProvider` へ追加します。

## 権限を確認する

`RequireUserPermission`、`RequireBotPermission` などの precondition で実行条件を指定できます。独自条件は @FluxerFramework.Commands.PreconditionAttribute で実装します。ローカルの権限確認を通過しても、サーバー側の状態変更や役職階層などで実際の操作は拒否される場合があります。API 呼び出しの失敗も処理してください。

## 末尾の文章を受け取る

`Remainder` は末尾のテキストを一つの引数として受け取ります。最後のパラメーターに指定します。

```csharp
[Command("echo")]
public Task EchoAsync([Remainder] string text)
    => ReplyAsync(text);
```

公開 Bot ではメンションや出力長も考慮し、必要に応じて `AllowedMentions` や入力検証を指定してください。

## 長い処理と実行結果

Gateway イベント内で長時間の処理を待つと、後続イベントの処理を遅らせます。長いコマンドでは `RunMode.Async` を選ぶことができますが、並行実行される状態の保護とキャンセルをアプリケーションで設計してください。

`RunMode.Async` では `ExecuteAsync` の返り値だけで処理完了を判断できません。`CommandService.CommandExecuted` で実行結果を、`CommandService.Log` で例外を確認します。`Task.Run` で処理を開始することと、外部 I/O の完了を検証することは別です。

Commands はリフレクションによるモジュール探索などを含みます。現在の Core / Socket NativeAOT smoke 成功は、Commands 全体の NativeAOT 動作を保証しません。
