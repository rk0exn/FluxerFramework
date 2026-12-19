---
uid: Guides.OtherLibs.MediatR
title: MediatR
---

# GatewayイベントをMediatRへ渡す

MediatRは、Gatewayを受けるコードと業務処理のハンドラーを分離したい場合の選択肢です。FluxerFrameworkの必須依存ではありません。現在の登録API、対象フレームワーク、利用条件は[MediatR公式リポジトリ](https://github.com/LuckyPennySoftware/MediatR)を確認してください。

## アプリ用の通知を定義する

```csharp
using MediatR;

public sealed record MessageArrived(
    ulong GuildId, ulong ChannelId, ulong MessageId) : INotification;
```

Socketエンティティ全体を長時間保持するより、業務処理に必要なIDや入力のスナップショットを通知へ渡すと、キャッシュの更新や再接続との関係を整理できます。

DI登録はアプリ側で行います。

```csharp
services.AddMediatR(config =>
    config.RegisterServicesFromAssemblyContaining<MessageArrived>());
```

`services`はアプリの`IServiceCollection`です。ハンドラーが別アセンブリにある場合は、そのアセンブリも登録対象にします。古い別DI拡張パッケージの導入をFluxerFrameworkの前提にはしていません。

## 受付と処理の寿命

Gatewayハンドラーから`IPublisher.Publish()`へ渡す場合、その完了待機もGateway側の処理時間になります。重いハンドラーは、容量を制限したジョブキューへ渡してください。MediatRを使用しただけでバックグラウンド実行や永続的な配送が実現するわけではありません。

Scopedハンドラーの寿命、キャンセル、再接続による重複処理をアプリで管理します。アセンブリ探索を含む登録経路は、NativeAOT公開後にも使用する型とハンドラーが残ることを確認してください。
