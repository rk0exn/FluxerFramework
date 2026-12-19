---
uid: Guides.GettingStarted.Installation
title: Installing FluxerSharp
---

# FluxerSharpを導入する

FluxerSharpはDiscord.NET 3.20.2を基準にしたFluxer用SDKです。公開名前空間は`Fluxer.*`、パッケージ名とアセンブリ名は`FluxerSharp.*`です。`DiscordSocketClient`などのクラス名は、既存コードの移行を容易にするため維持しています。

## 開発環境

このリポジトリの対象は`net10.0`、SDKは`10.0.403`、実行時の基準は`.NET 10.0.14`です。`global.json`は10.0.403以上の10.0系SDKを許可します（`rollForward: latestFeature`）。.NET 11など別のメジャーバージョンには切り替えません。

現在のパッケージ版は`1.0.0`です。リポジトリ直下で署名なしのローカルパッケージを作成できます。

```powershell
dotnet --version
./tools/pack.ps1 -Release
```

出力先は`artifacts/packages/FluxerSharp/`です。`-Release`を付けない場合は開発版の`1.0.0-dev`を作成します。

## Botから参照する

Bot側のプロジェクトも`net10.0`にします。NuGet.orgから参照する場合は次のとおりです。

```powershell
dotnet new console -n MyFluxerBot -f net10.0
cd MyFluxerBot
dotnet add package FluxerSharp.WebSocket --version 1.0.0
```

ローカルで作成したパッケージを使う場合は、パッケージソースを追加します。パスは手元のリポジトリの絶対パスへ置き換えてください。

```powershell
dotnet nuget add source "S:/Fluxer.NET/artifacts/packages/FluxerSharp" --name FluxerSharpLocal
dotnet add package FluxerSharp.WebSocket --version 1.0.0
```

用途ごとに必要なパッケージを追加します。

|パッケージ|用途|
|---|---|
|`FluxerSharp.Core`|共通インターフェイス、権限、ビルダー|
|`FluxerSharp.Rest`|HTTP API|
|`FluxerSharp.WebSocket`|Gatewayイベント、キャッシュ、LiveKit音声|
|`FluxerSharp.Commands`|メッセージから実行するテキストコマンド|
|`FluxerSharp.Interop`|外部Discord.NET型の`ToFluxer()`変換|
|`FluxerSharp`|主要コンポーネントをまとめたメタパッケージ|

## NativeAOTを使用する場合

Coreの検証と、固定されたHTTP/Gatewayメッセージを使うローカル通信のNativeAOT実行は確認済みです。複雑なJSONはNewtonsoft.Jsonへフォールバックし、公開時にはトリミング・AOT警告が残ります。全機能のNativeAOT対応を意味しません。コマンドのリフレクション登録や音声のネイティブ依存は、利用するアプリとRIDで個別に検証してください。

次は[最初のBot](xref:Guides.GettingStarted.FirstBot)を作成します。
