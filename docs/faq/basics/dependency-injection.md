---
uid: FAQ.Basics.DI
title: Questions about Dependency Injection
---

# コマンドの依存関係

`FluxerFramework.Commands` のモジュールは、コマンドの実行に合わせて生成されます。処理間で保持するキャッシュ、設定、データベース接続管理などは、モジュールのフィールドへ直接保存せず、サービスとして渡します。

```csharp
using FluxerFramework.Commands;

public sealed class CounterService
{
    private int _value;
    public int Next() => Interlocked.Increment(ref _value);
}

public sealed class CounterModule(CounterService counter)
    : ModuleBase<SocketCommandContext>
{
    [Command("count")]
    public Task CountAsync() => ReplyAsync($"{counter.Next()}");
}
```

`CounterService` を登録した `IServiceProvider` を、モジュール登録とコマンド実行の両方へ渡します。共有するサービスは複数のコマンドから呼ばれる可能性があるため、状態変更に適切な同期を使います。

「dependency ... was not found」と出る場合は、コンストラクター引数の型がコンテナーへ登録されているか、同じ provider を渡しているか、そのサービス自身の依存が解決できるかを確認してください。生成した provider や disposable なサービスの寿命もアプリケーションで管理します。

`FluxerFramework.Interactions` にも互換用の DI API はありますが、Fluxer の Bot 向け Interactions 提供とは別です。現在利用するコマンド方式は、サービスの対応状況を確認して選んでください。

DI の基本仕様は [Microsoft の説明](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection) を参照してください。Commands のリフレクションによるモジュール探索や生成は、NativeAOT 全面対応の対象にはなっていません。
