---
uid: Guides.DI.Scaling
title: Scaling your DI
---

# サービスが増えたときの構成

Botが大きくなっても、接続の所有、イベント受付、業務処理、保存処理の境界を保ちます。`Ready`が来るたびにコンテナーやイベント購読を追加すると、再接続で処理が重複します。

## 明示的な登録をまとめる

機能ごとの登録メソッドを作り、起動箇所から一度だけ呼び出します。すべてのアセンブリを走査する登録は便利ですが、トリミングやNativeAOTでは探索対象の型が残る保証が別に必要です。

```csharp
public static class BotServices
{
    public static IServiceCollection AddBotServices(this IServiceCollection services)
    {
        services.AddSingleton<NotificationService>();
        return services;
    }
}
```

この例は`Microsoft.Extensions.DependencyInjection`と、アプリで定義した`NotificationService`を使います。複数の実装を持つサービスは`IEnumerable<T>`で受け取り、順序が重要ならアプリ側で明示します。

## イベントと業務処理を分ける

Gatewayハンドラーは入力の確認とジョブ受付に限定し、DBや外部APIを使う処理はワーカーへ渡します。キュー容量、並行実行数、キャンセル、失敗の記録を一か所で管理すると、通信を増やしても挙動を追いやすくなります。

複数プロセスで同じBotを動かす構成は、同じイベントを重複処理する可能性があります。`IServiceCollection`のSingletonは別プロセスと共有されません。Guild IDやメッセージIDによる担当分割・重複管理が必要です。
