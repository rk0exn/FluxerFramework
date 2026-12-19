---
uid: Guides.Voice.SendingVoice
title: Sending Voice
---

# LiveKitでPCM音声を送る

FluxerFrameworkの音声接続は、Fluxer Gatewayから参加情報を受け取り、`Livekit.Rtc.Dotnet` 0.1.9のWebRTCトランスポートへ接続します。DiscordのUDP音声プロトコルやDAVE接続を、Fluxer用としてそのまま使用する実装ではありません。

## 接続と送信

準備済みの`SocketVoiceChannel channel`と、PCMを返す読み込み用`Stream pcm`を用意します。

```csharp
using FluxerFramework.Audio;

var audio = await channel.ConnectAsync(selfDeaf: true);
try
{
    using var output = audio.CreatePCMStream(AudioApplication.Music);
    await pcm.CopyToAsync(output);
    await output.FlushAsync();
}
finally
{
    await audio.StopAsync();
    audio.Dispose();
}
```

入力PCMの形式は48,000Hz、2チャンネル、符号付き16bitリトルエンディアンです。任意のMP3やWAVファイル全体をこのストリームへコピーしてはいけません。ファイルのヘッダーを取り除き、必要ならアプリ側でデコード・形式変換します。

`FlushAsync()`は送信キューの排出を待ちます。`Clear`は待機中の音声を破棄する用途です。終了や接続変更の際は送信処理との並行アクセスを管理します。

## 受信

受信するBotは`selfDeaf: false`で参加し、`IAudioClient.StreamCreated`と`GetStreams()`を使います。提供される音声はPCMです。互換APIのRTPシーケンス・時刻はSDK側の合成値で、実際のWebRTC RTPヘッダーをそのまま公開するものではありません。`Latency`と`UdpLatency`はどちらも選択されたICE経路のRTTを表します。

## 依存関係と確認範囲

LiveKitのネイティブ実行物が配置先RIDに必要です。PCM経路のために従来のDiscord音声用libsodiumやlibdaveを追加する手順は不要です。Opus入力の互換ストリームには別途libopusが必要です。Windowsではプロセスのアーキテクチャに対応する `opus.dll` を用意してください。Opusを送るときは `CreateOpusStream()` または `CreateDirectOpusStream()` を呼び、1回の `WriteAsync` に1パケットを渡します。SDKがデコードしてLiveKitへ渡します。

`CreateDirectPCMStream` と `CreateDirectOpusStream` では、SDKが48kHzステレオのPCMを10msずつに分割します。アプリ側で実時間に合わせて送ってください。短い入力は次の書き込みと結合し、最後の端数は `FlushAsync` で無音を補います。

Windows x64でPCMとOpusの通常送信・直接送信を実Bot間で検証し、受信側のPCMから440Hzの信号を検出しました。LiveKitの補助データチャネルで発生したエラーは[検証記録](../../VALIDATION.md)に記載しています。LiveKit音声のNativeAOT実行や、すべてのOS/RIDの動作は未検証です。音声接続のトークン・E2EEキーは秘密情報として扱います。

サーバー側の音声仕様は[Fluxer Voice](https://docs.fluxer.com/voice/)を参照してください。
