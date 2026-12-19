# RESTのレート制限

FluxerFrameworkはHTTP応答のレート制限情報と`429`応答を使い、ルートごとの待機とグローバル制限を管理します。Fluxerの小数秒の待機値を内部で扱います。アプリ側で短い間隔の再試行ループを重ねる必要はありません。

## リクエストごとの観測

```csharp
using FluxerFramework;

var options = new RequestOptions
{
    Timeout = 30_000,
    CancelToken = cancellationToken,
    RatelimitCallback = info =>
    {
        Console.WriteLine($"{info.Endpoint}: remaining={info.Remaining}, resetAfter={info.ResetAfter}");
        return Task.CompletedTask;
    }
};
await channel.SendMessageAsync("処理完了", options: options);
```

`channel`と`cancellationToken`はアプリが用意します。コールバックは通知用です。共有状態を書き換える場合は並行実行を考慮し、ここで同じリクエストを送り直さないでください。

|情報|意味|
|---|---|
|`IsGlobal`|全リクエストに関係する制限か|
|`Limit` / `Remaining`|公開された上限と残数。未提供ならnull|
|`Reset` / `ResetAfter`|リセット日時または残り時間|
|`Bucket`|サーバーが返した制限の識別子|
|`Endpoint`|対象エンドポイント|

互換インターフェイスの`RetryAfter`は`int?`です。小数秒を正確に観測する目的では、この整数だけに依存しないでください。SDK内部の待機と公開プロパティの表現精度は別です。

大量処理にはアプリ側でも同時実行数の上限を設けます。再試行による重複投稿を防ぐ必要がある操作は、業務上の重複管理も実装してください。現在のサーバー仕様は[Fluxerのレート制限](https://docs.fluxer.com/topics/rate-limits/)を参照してください。
