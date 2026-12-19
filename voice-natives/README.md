# 音声ネイティブライブラリ

FluxerFramework の音声接続は `Livekit.Rtc.Dotnet` **0.1.9** を使います。PCM の送受信には、その NuGet パッケージが提供する対応 OS / アーキテクチャのネイティブランタイムが必要です。このディレクトリの旧バイナリを配置することは、LiveKit 接続のセットアップにはなりません。

`CreateOpusStream` / `CreateDirectOpusStream` で Opus 入力を使う場合は、別途プラットフォームに合う `libopus` が必要です。Windows の SDK 読み込み名は `opus.dll` です。ライブラリの由来、アーキテクチャ、ライセンスを確認してアプリケーションへ配置してください。旧 Discord 音声用 libsodium / DAVE の存在は、Fluxer LiveKit の暗号化動作を保証しません。

ここに残る旧補助バイナリは、移植元で [DSharpPlus のネイティブ配布](https://dsharpplus.github.io/natives/index.html) から取得したと記録されているものです。今回の実 Bot PCM 検証は LiveKit のパッケージランタイムを使用しました。Opus 入力と音声 NativeAOT は未検証です。

| 依存 | ライセンス情報 |
| --- | --- |
| Opus | [Opus license](https://opus-codec.org/license/) |
| libsodium | [ISC license](https://github.com/jedisct1/libsodium/blob/master/LICENSE) |
| Livekit.Rtc.Dotnet | [プロジェクトと Apache-2.0 ライセンス](https://github.com/pabloFuente/livekit-server-sdk-dotnet) |

再配布時は、SDK 自身の MIT ライセンスとは別に各依存先の条件も保持してください。
