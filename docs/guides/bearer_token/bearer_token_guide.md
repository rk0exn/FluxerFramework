---
uid: Guides.BearerToken
title: Working with Bearer token
---

# OAuth2のBearerトークン

Bearerトークンは、ユーザーがOAuth2で許可したスコープに基づくアクセストークンです。Botトークンやクライアントシークレットとは別物です。通常のGateway Botを動かすだけなら、`TokenType.Bot`を使う[最初のBot](xref:Guides.GettingStarted.FirstBot)から始めてください。

## RESTクライアントの設定

```csharp
using FluxerFramework;
using FluxerFramework.Rest;

using var client = new DiscordRestClient(new DiscordRestConfig
{
    InstanceOrigin = "https://fluxer.app"
});
await client.LoginAsync(TokenType.Bearer, accessToken);
```

`accessToken`はアプリ側で取得した値です。`Bearer `という文字列を先頭へ手動追加せず、SDKへトークン本体を渡します。アクセストークンの取得・更新・失効管理は、このクライアントの`LoginAsync()`が代行する処理ではありません。

現在のRESTクライアントはログイン時に現在ユーザーの取得も行います。対象インスタンスが対応し、必要なユーザー情報スコープがある認可を使用してください。Bot用のエンドポイントがBearerトークンでも実行できるとは仮定しません。

## 認可フローはアプリ側で実装する

認可コードの交換、リダイレクトURI、`state`の検証、更新トークンの保存はアプリケーション側の責任です。クライアントシークレットを公開クライアントや配布するBotコードへ埋め込みません。必要なスコープとAPIの可用性は[Fluxer OAuth2仕様](https://docs.fluxer.com/http-api/oauth2/)を確認してください。

今回の実Bot検証はBotトークンによる接続と操作です。ユーザーのOAuth2認可フローやすべてのBearer専用エンドポイントを検証した結果ではありません。
