---
uid: Guides.Breakings.V2V3Guide
title: V2 -> V3 Guide
---

# 旧Discord.NETコードからFluxerFrameworkへ移行する

このページのUIDとパスは旧ドキュメントへのリンクのために維持しています。FluxerFrameworkに独自の「v2からv3」という公開リリース履歴があるという意味ではありません。互換性の基準はDiscord.NET 3.20.2、現在のパッケージ版は`1.0.2`です。

## 移行の手順

1. 古いDiscord.NET APIを使用するコードは、まず3.20.2の公開APIとの差分を整理します。
2. 対象フレームワークを`net10.0`へ変更し、SDK`10.0.403`とランタイム`10.0.14`を基準にビルドします。
3. パッケージ参照を必要な`FluxerFramework.*`へ変更し、名前空間を`Discord.*`から`FluxerFramework.*`へ変更します。
4. Botトークン、インスタンス、Guild・Channel・UserなどのIDをFluxer側の値へ変更します。
5. 外部アセンブリのDiscord.NET型には`FluxerFramework.Interop`の変換と、必要なID対応表を指定します。

`DiscordSocketClient`など公開クラス名は互換性のため残っています。機械的に全識別子を`FluxerSocketClient`へ置換する手順ではありません。

## 接続と機能の差

Fluxer用Gateway接続では、Discordの特権IntentをDeveloper Portalで有効化する手順を使いません。接続先は`InstanceOrigin`から検出します。音声はLiveKit経路です。

既存のスラッシュコマンド・コンポーネント・モーダルの定義を変換できても、Fluxer側で未提供の操作は動作しません。サーバーに同等機能がない設定は、明示的な例外になる場合があります。[導入](xref:Guides.GettingStarted.Installation)と各機能の現在のガイドを基準に移行してください。
