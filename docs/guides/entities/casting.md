---
uid: Guides.Entities.Casting
title: Casting & Unboxing
---

# 型の確認と変換

共通インターフェイスから具体型を使う場合は、実際の型をパターンマッチで確認します。キャストはオブジェクトの取得経路や内容を変換する操作ではありません。

```csharp
using FluxerFramework;
using FluxerFramework.WebSocket;

void Inspect(IUser user)
{
    if (user is IGuildUser member)
        Console.WriteLine(member.GuildId);
    if (user is SocketUser cachedUser)
        Console.WriteLine(cachedUser.Username);
}
```

`IUser`の実体が常に`SocketGuildUser`とは限りません。DMのユーザーやREST取得のユーザーに対する直接キャストは失敗する可能性があります。`is`で確認するか、必要なGuildのメンバーを別に取得してください。

`RestUser`を`SocketUser`へキャストしても、Socketキャッシュへ登録されるわけではありません。両者は異なる具体型です。また、参照型の基底型・インターフェイスへの変換を、値型のボックス化・アンボックス化と混同しないでください。

## 外部Discord.NET型

外部アセンブリが返す`Discord.IUser`は`FluxerFramework.IUser`と別のCLR型です。名前空間を変えるだけでは外部の型は変わりません。`FluxerFramework.Interop`の`ToFluxer()`を使用し、接続中のリソースではDiscordからFluxerへのID対応表を明示します。

値のコピーと、実在する別サービスのリソース取得は異なります。変換対象の状態を保持できない独自派生型や、外部ライブラリの引数として再びDiscord型が必要になる箇所は、個別のアダプターが必要です。
