---
uid: Guides.TextCommands.Intro
title: Introduction to the Chat Command Service
---

# メッセージからテキストコマンドを実行する

`FluxerFramework.Commands`は、受信メッセージを属性付きモジュールへ振り分けるパーサーです。Fluxerへスラッシュコマンドを登録する仕組みとは別です。`!ping`のようなコマンドを使う場合はこのサービスを使用できます。

## モジュール

Botプロジェクトに`FluxerFramework.Commands`を追加します。

```csharp
using FluxerFramework.Commands;

public sealed class PingModule : ModuleBase<SocketCommandContext>
{
    [Command("ping")]
    public Task PingAsync() => ReplyAsync("pong");
}
```

## 受信ハンドラー

次の設定を既存のBot起動処理へ追加します。`client`は接続に使用する`DiscordSocketClient`です。

```csharp
using FluxerFramework.Commands;
using FluxerFramework.WebSocket;

var commands = new CommandService();
IServiceProvider? services = null; // DIを使う場合は構築したプロバイダー。
await commands.AddModuleAsync<PingModule>(services);

client.MessageReceived += async message =>
{
    if (message is not SocketUserMessage input || input.Author.IsBot)
        return;
    int position = 0;
    if (!input.HasCharPrefix('!', ref position))
        return;
    var context = new SocketCommandContext(client, input);
    var result = await commands.ExecuteAsync(context, position, services);
    if (!result.IsSuccess)
        Console.WriteLine(result.ErrorReason);
};
```

ログインや終了処理は[最初のBot](xref:Guides.GettingStarted.FirstBot)を使用します。終了時は`CommandService`も破棄してください。購読は`Ready`のたびに追加せず、一度だけ設定します。

Fluxerへの接続にDiscordのMessage Content Intentを設定する手順は使用しません。受信できるチャンネルと送信権限はFluxer側で必要です。

型変換、権限の事前条件、実行結果の処理を追加する場合は、この節の各ガイドを参照してください。属性付きモジュールの探索にはリフレクションが関係するため、NativeAOTの固定通信検証だけでモジュール登録の全動作が保証されるわけではありません。
