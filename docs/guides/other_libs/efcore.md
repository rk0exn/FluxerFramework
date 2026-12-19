---
uid: Guides.OtherLibs.EFCore
title: EFCore
---

# Botの状態をEF Coreへ保存する

EF CoreはBotアプリが必要に応じて導入する保存手段です。FluxerFrameworkにDBプロバイダーは含まれていません。利用する.NET・EF Core・DBプロバイダーの対応版をそろえてください。接続先やプロバイダーの選択はアプリ側の設定で行います。

## 保存する情報を選ぶ

クライアントやSocketエンティティをそのままDBへ保存しません。Guild ID、メッセージID、業務上の設定や処理結果など、再起動後に必要な値を保存モデルへコピーします。

```csharp
public sealed class CommandReceipt
{
    public long Id { get; set; }
    public string MessageId { get; set; } = "";
    public string GuildId { get; set; } = "";
    public DateTimeOffset ProcessedAt { get; set; }
}
```

IDを文字列で保存するか数値で保存するかはDBの型に合わせます。`ulong`をすべてのプロバイダーが同じ列型で扱えるとは仮定しません。重複処理を防ぐ場合は、対象のキーに一意制約を設け、同時処理時の競合も処理します。

## DbContextの寿命

`DbContext`をSingletonとしてGateway全体で共有しません。処理単位のスコープ、または`IDbContextFactory<TContext>`から短命なContextを作成します。非同期操作を`await`し、一つのContextへ並行して操作を投げません。[MicrosoftのDbContext説明](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)を参照してください。

```csharp
await using var db = await factory.CreateDbContextAsync(cancellationToken);
db.Add(receipt);
await db.SaveChangesAsync(cancellationToken);
```

ここで`factory`はアプリが構成したContextファクトリー、`receipt`は保存モデルです。DB処理をGatewayイベント内へ長時間直接置かず、必要に応じてワーカーへ分離します。

マイグレーションの適用、接続情報の秘密管理、バックアップは運用側で管理します。FluxerFrameworkのNativeAOT検証はEF Coreや各プロバイダーのNativeAOT対応を保証するものではありません。
