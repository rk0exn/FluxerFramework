---
uid: Guides.DI.Services
title: Using DI in Interaction & Command Frameworks
---

# テキストコマンドへサービスを渡す

`FluxerFramework.Commands`は`IServiceProvider`を受け取り、モジュールの生成やコマンド実行に使います。アプリのコンテナーは一度構築し、必要なサービスを登録してからモジュールを読み込みます。

```csharp
using FluxerFramework.Commands;

public sealed class StatusModule : ModuleBase<SocketCommandContext>
{
    private readonly TimeProvider _clock;

    public StatusModule(TimeProvider clock) => _clock = clock;

    [Command("time")]
    public Task TimeAsync() => ReplyAsync(_clock.GetUtcNow().ToString("O"));
}
```

起動側では`TimeProvider.System`を登録したプロバイダーを渡します。

```csharp
services.AddSingleton<TimeProvider>(TimeProvider.System);
// providerの構築後:
await commands.AddModuleAsync<StatusModule>(provider);
// メッセージ処理時:
await commands.ExecuteAsync(context, argumentPosition, provider);
```

ここで`services`は`IServiceCollection`、`commands`は共有する`CommandService`です。モジュールをコンテナーへSingletonとして登録する必要はありません。Scoped依存を使う場合は、[寿命の説明](xref:Guides.DI.Dependencies)に従って実行単位を管理します。

モジュールの探索と属性の処理にはリフレクションを使う部分があります。NativeAOTで全モジュールの自動登録が検証済みという意味ではありません。使用するモジュールのメタデータと実行経路を公開後の成果物で確認してください。

`FluxerFramework.Interactions`の型とDI APIは互換目的で含まれています。Fluxer側で未提供のスラッシュコマンド、ボタン、モーダルの動作を、DI設定によって追加することはできません。
