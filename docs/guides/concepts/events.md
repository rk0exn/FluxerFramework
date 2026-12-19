---
uid: Guides.Concepts.Events
title: Working with Events
---

# Gatewayイベントを扱う

FluxerFrameworkのイベントハンドラーは`Task`を返します。`async void`を使用せず、非同期操作を`await`して例外と完了を追跡します。

```csharp
client.MessageReceived += async message =>
{
    if (message.Author.IsBot)
        return;
    if (message.Content == "!hello")
        await message.Channel.SendMessageAsync("こんにちは。");
};
```

## 長い処理はキューへ渡す

イベント処理の完了を待つ経路があります。重い計算、外部APIの待機、長時間の音声処理をハンドラーへ直接置くと、後続イベントの進行に影響します。必要なIDや入力を取り出し、容量制限のあるアプリ側キューへ渡してください。

`Task.Run`を呼び出して戻り値を捨てるだけでは、例外・終了待機・処理数の上限を管理できません。ワーカーのキャンセルと失敗ログを用意します。破棄前には購読を解除し、受け付けたジョブの終了を待ちます。

## キャッシュとイベントの限界

メッセージ更新や削除では、元のオブジェクトがキャッシュにない場合があります。`Cacheable`の`HasValue`を確認し、必要なときだけ取得します。削除後のリソースはRESTでも取得できないことがあります。

全メンバーや全履歴が起動時にキャッシュされるとは仮定しません。設定とイベントで得られた情報に限定して処理し、必要な追加取得は明示します。

イベントの有無と権限はFluxer側の仕様にも依存します。互換APIに型が存在するだけで、そのイベントがFluxerから配信されるとは限りません。
