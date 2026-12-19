---
uid: Guides.GettingStarted.FirstBot
title: Start making a bot
---

# FluxerFrameworkで最初のBotを動かす

この例はFluxerのメッセージ`!ping`へ`pong`を返します。[導入手順](xref:Guides.GettingStarted.Installation)に従って`FluxerFramework.WebSocket`を参照してください。実行できる完全な例はリポジトリの`samples/Fluxer.PingBot/`にもあります。

## Botと認証情報を用意する

利用するFluxerインスタンスでアプリケーションとBotを作成し、対象サーバーへ参加させます。必要な操作権限を付与してください。管理画面の配置はインスタンスによって異なるため、この手順では画面上の位置を仮定しません。認可の仕様は[Fluxer OAuth2](https://docs.fluxer.com/http-api/oauth2/)を参照してください。

接続に使うのはBotトークンです。アプリケーションIDやクライアントシークレットを代わりに渡さないでください。トークン全体を`FLUXER_BOT_TOKEN`環境変数に設定し、ソースコードやログへ書き込みません。

## Program.cs

```csharp
using FluxerFramework;
using FluxerFramework.WebSocket;

var token = Environment.GetEnvironmentVariable("FLUXER_BOT_TOKEN")?.Trim()
    ?? throw new InvalidOperationException("FLUXER_BOT_TOKENを設定してください。");
var config = new DiscordSocketConfig();
var origin = Environment.GetEnvironmentVariable("FLUXER_INSTANCE_ORIGIN");
if (!string.IsNullOrWhiteSpace(origin))
    config.InstanceOrigin = origin.Trim();

using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };
using var client = new DiscordSocketClient(config);
client.Log += log =>
{
    Console.WriteLine(log.ToString().Replace(token, "[redacted]", StringComparison.Ordinal));
    return Task.CompletedTask;
};
client.Ready += () =>
{
    Console.WriteLine("接続完了。!pingを送信してください。");
    return Task.CompletedTask;
};
client.MessageReceived += async message =>
{
    if (!message.Author.IsBot && message.Content == "!ping")
        await message.Channel.SendMessageAsync("pong");
};

try
{
    await client.LoginAsync(TokenType.Bot, token);
    await client.StartAsync();
    await Task.Delay(Timeout.InfiniteTimeSpan, stop.Token);
}
catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
finally
{
    await client.StopAsync();
}
```

`using FluxerFramework.WebSocket;`でも、クラス名は`DiscordSocketClient`です。既定のインスタンスは`https://fluxer.app`です。別のインスタンスを使う場合はそのオリジンを指定し、APIやGatewayのURLはSDKのインスタンス検出へ任せます。

`StartAsync()`の完了はBotの準備完了ではありません。`Ready`を待ってから接続後の処理を開始します。Fluxer用GatewayではDiscordの特権Intent設定を接続手順に使用しません。

Botが返答しない場合は、`Ready`の到達、Botのサーバー参加、チャンネル閲覧・送信権限、入力が正確に`!ping`であることを順に確認します。トークンを出力して調査しないでください。
