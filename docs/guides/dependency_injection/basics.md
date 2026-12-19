---
uid: Guides.DI.Intro
title: Introduction
---

# Botの依存関係を管理する

依存関係注入（DI）はFluxerFrameworkの必須機能ではありません。クライアント、コマンド処理、設定、保存処理を分離したい場合に使います。小さなBotは、[最初のBot](xref:Guides.GettingStarted.FirstBot)のように明示的なオブジェクト作成から始められます。

## 登録と取得

MicrosoftのDIコンテナーを使う場合は、Botアプリ側へ`Microsoft.Extensions.DependencyInjection`を追加します。FluxerFrameworkのパッケージ自体にコンテナーの選択を依存させる必要はありません。

```csharp
using FluxerFramework.Commands;
using FluxerFramework.WebSocket;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<DiscordSocketClient>();
services.AddSingleton<CommandService>();
using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true
});
var client = provider.GetRequiredService<DiscordSocketClient>();
```

接続を共有する`DiscordSocketClient`は通常、アプリ内で一つの長寿命インスタンスとして扱います。設定付きで作る場合は登録ファクトリー内で`DiscordSocketConfig`を渡します。`BuildServiceProvider()`を機能ごとに繰り返すと、同じ登録から複数のクライアントが作られます。

イベントの購読、ログイン、起動は登録後に明示的に行います。DIへの登録だけではBotは接続されません。終了時はGatewayを停止し、コンテナーを破棄してください。

DIの基本仕様は[Microsoftの説明](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview)、サービスの寿命は[依存関係の種類](xref:Guides.DI.Dependencies)を参照してください。
