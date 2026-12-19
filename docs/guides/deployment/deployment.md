---
uid: Guides.Deployment
title: Deploying the Bot
---

# FluxerFramework Botを配置する

このリポジトリは`.NET SDK 10.0.403`と`.NET 10.0.14`を基準にしています。配置先のOS・CPUアーキテクチャに合わせてBotアプリを発行し、実行ファイルだけでなく依存ファイルも一緒に配置してください。

## 通常の.NET発行

Botアプリのディレクトリで実行します。

```powershell
dotnet publish MyFluxerBot.csproj -c Release -r win-x64 --self-contained true -o publish/win-x64
```

`win-x64`は例です。Linuxなどへ配置する場合は対象のRIDへ変更します。フレームワーク依存の発行を選ぶ場合、配置先へ対応する.NETランタイムが必要です。自己完結型も、OSライブラリや音声のネイティブ実行要件まで不要になるわけではありません。

## 運用時の設定

Botトークンはプロセスの環境変数や運用先の秘密情報管理から渡します。`FLUXER_INSTANCE_ORIGIN`など接続先設定も、開発環境の絶対パスへ依存させません。公開フォルダー、パッケージ、コンテナーイメージへトークンを書き込まないでください。

サービス管理機構で正常終了の猶予と再起動方針を設定します。終了時には新規ジョブを止め、音声とGatewayを停止します。ログで`Ready`到達と処理結果を観測し、単にプロセスが存在するだけで正常と判定しないようにします。

## NativeAOTの範囲

`PublishAot=true`を指定した発行が成功しても、全SDK機能が動く証拠にはなりません。Coreと固定HTTP/Gateway経路のローカル実行は確認済みですが、複雑なJSONのNewtonsoft.Jsonフォールバック、属性ベースのコマンド登録、LiveKit音声などには個別の確認が必要です。現状のAOT公開には警告も残ります。

音声は`Livekit.Rtc.Dotnet` 0.1.9のネイティブ依存を使用します。PCM音声の実Bot間転送は確認済みですが、別OS/RID、Opus入力、音声のNativeAOT実行を一括で保証していません。[音声ガイド](xref:Guides.Voice.SendingVoice)も参照してください。

SDKの`.nupkg`とBotの配置物は別です。SDKパッケージは署名なしで生成します。ここで示す配置手順はNuGetやGitHubへの公開を行いません。
