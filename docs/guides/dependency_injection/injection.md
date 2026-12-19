---
uid: Guides.DI.Injection
title: Injection
---

# コンストラクターで依存関係を渡す

アプリのサービスには、必要な依存関係をコンストラクターで渡します。Microsoftの標準DIコンテナーは、任意のプロパティへ自動注入する仕組みではありません。

```csharp
using FluxerFramework.WebSocket;

public sealed class NotificationService
{
    private readonly DiscordSocketClient _client;

    public NotificationService(DiscordSocketClient client)
        => _client = client;

    public async Task SendAsync(ulong channelId, string text)
    {
        if (_client.GetChannel(channelId) is FluxerFramework.IMessageChannel channel)
            await channel.SendMessageAsync(text);
    }
}
```

`NotificationService`と`DiscordSocketClient`を登録すると、コンテナーは登録済みクライアントをコンストラクターへ渡せます。`IServiceProvider`をあらゆるクラスへ渡してその場で検索する設計より、必要な型を直接受け取る方が依存関係を把握しやすくなります。

`FluxerFramework.Commands`にはモジュールを生成して依存関係を解決する機構があります。これは一般のDIコンテナーとは別の処理です。モジュール固有の挙動は[コマンドサービスとの接続](xref:Guides.DI.Services)を参照してください。

テストではクライアントを直接置換しにくい場合、通知や保存などのアプリ固有インターフェイスを境界にします。接続中のクライアントやSocketエンティティをデータベースのモデルへそのまま保持しないでください。
