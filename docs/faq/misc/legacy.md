---
uid: FAQ.Legacy
title: Legacy Questions
---

# 移植元と旧バージョンについて

FluxerFramework の現在の版は **1.0.2** です。API の基準として使っている **Discord.NET 3.20.2** は移植元のバージョンであり、FluxerFramework の過去リリースを表すものではありません。

移植元の変更履歴や旧版の移行手順は [Discord.NET 3.20.2 のソース](https://github.com/discord-net/Discord.Net/tree/3.20.2) を参照してください。FluxerFramework の変更はリポジトリ直下の `CHANGELOG.md` に記録します。

## 名前空間と型

ソースでは `using Discord;` を `using FluxerFramework;`、`using Discord.WebSocket;` を `using FluxerFramework.WebSocket;` のように変更します。パッケージ名は `FluxerFramework.*` です。`DiscordSocketClient` などの CLR 型名はソース移行のために維持しています。

外部アセンブリが公開する Discord.NET 型は、using の変更では別の型になりません。対応する値には `FluxerFramework.Interop` の `ToFluxer()` を使います。ライブリソースは ID の明示的な対応表で取得します。全 Discord.NET 型を変換できるわけではありません。

`DiscordRestConfig`、`DiscordSocketConfig`、`CommandServiceConfig`、`InteractionServiceConfig`の公開設定も変換できます。独自Providerや応答callbackにはmapperが必要で、設定済みのGatewayもFluxer側の指定へ明示的に対応付けます。これらは設定のコピーであり、既存セッションの接続先や外部メソッドの署名を変更する機能ではありません。

## 動作差の確認

`Cacheable` は、キャッシュ済みの値と必要に応じたダウンロードを表します。取得できるのは現在のデータで、過去の編集内容を復元する機能ではありません。

Discord 固有の intents や Interactions を前提とした旧手順は、そのまま Fluxer へ適用できません。利用可能な機能と検証結果は現在の README を確認してください。公開先が確定していないパッケージやリリースを、既存の安定版として案内しません。
