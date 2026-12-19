---
uid: Guides.DI.Dependencies
title: Types of Dependencies
---

# サービスの寿命を選ぶ

BotはHTTPリクエストのような自動的な処理単位を持ちません。DIの寿命を、接続・コマンド・データ保存の実際の寿命へ合わせます。

|登録|生成と保持|Botでの使用例|
|---|---|---|
|Singleton|コンテナー内で共有|Socketクライアント、`CommandService`、設定|
|Scoped|明示的なスコープ内で共有|コマンド一件の業務処理、短命な保存処理|
|Transient|取得のたびに生成|状態を共有しない小さな処理オブジェクト|

## コマンドごとにスコープを作る

```csharp
using var scope = provider.CreateScope();
await commands.ExecuteAsync(context, argumentPosition, scope.ServiceProvider);
```

`provider`、`commands`、`context`、`argumentPosition`は起動処理とコマンドハンドラーで用意します。`ExecuteAsync`以降に非同期処理が残る構成では、その処理が終わる前にスコープを破棄しないでください。非同期のコマンド実行モードやバックグラウンドジョブでは、ジョブ側が必要なスコープを所有します。

長寿命のSingletonへScopedサービスを直接保持しないでください。保存処理が必要になった時点でスコープまたはファクトリーから取得します。接続クライアントをコマンドごとに作り直す設計も避けます。

コンテナーから取得した、コンテナーが生成・所有するインスタンスはコンテナーに破棄させます。外部で作成した既存インスタンスを渡す場合は、所有と破棄の担当を決めてください。[MicrosoftのDI説明](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview)も参照してください。
