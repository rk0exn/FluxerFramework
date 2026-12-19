---
uid: FAQ.Basics.GetStarted
title: Getting Started
---

# Bot の準備

FluxerFramework の対象は .NET 10、開発用 SDK は **10.0.403**、検証用ランタイムは **10.0.14** です。まずリポジトリの README と `samples/Fluxer.PingBot` を参照してください。

## アプリケーションを作る

接続する Fluxer インスタンスの開発者向け設定でアプリケーションと Bot を作成します。発行した Bot トークンはプロセス環境変数 `FLUXER_BOT_TOKEN` などで渡します。クライアントシークレットは通常の Bot ログインには使いません。

Bot をサーバーへ追加する認可 URL は、同じインスタンスの OAuth2 エンドポイントを使います。公開インスタンスの形式は次のとおりです。実際のアプリケーション ID と必要な権限を指定してください。

```text
https://fluxer.com/oauth2/authorize?client_id=<APPLICATION_ID>&scope=bot&permissions=<PERMISSION_VALUE>
```

必要な権限は Bot の処理に合わせて選びます。追加後も、役職やチャンネルの上書きによって操作が拒否されることがあります。非公開 Bot の追加条件などは Fluxer のアプリケーション設定を確認してください。

## ID とトークンの違い

ユーザー、ギルド、チャンネルなどの ID は対象を識別する値です。SDK では通常 `ulong` で扱います。ID 自体では認証できません。一方、Bot トークンは認証情報です。ソース、README、画面例、テスト結果へ書き込まないでください。

ID はクライアントのコピー操作、API 応答、SDK で取得したエンティティの `Id` から確認します。UI の位置はクライアント更新で変わるため、この文書では旧 Discord のスクリーンショットを使いません。

Discord と Fluxer の ID は別のサービスの値です。外部 Discord.NET ライブラリの値を扱う場合は `FluxerFramework.Interop` の明示的な ID マッピングを使います。

## 最小サンプルを動かす

```powershell
$env:FLUXER_BOT_TOKEN = '<Bot token>'
dotnet run --project samples/Fluxer.PingBot/Fluxer.PingBot.csproj
```

自己ホスト環境は `FLUXER_INSTANCE_ORIGIN` に origin を設定します。`!ping` への応答で、起動、権限、メッセージの送受信を確認してください。サービスの提供状況は [Fluxer API ドキュメント](https://docs.fluxer.com/) を参照してください。
