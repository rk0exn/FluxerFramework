---
uid: Guides.Concepts.Logging
title: Logging Events/Data
---

# ログを出力する

クライアントとテキストコマンドサービスは`Log`イベントを公開します。`LogMessage`には重大度、発生元、メッセージ、例外が含まれます。起動時に購読し、接続後のエラーも同じ経路で収集します。

```csharp
using FluxerFramework;

Task WriteLogAsync(LogMessage entry)
{
    var text = entry.ToString();
    text = text.Replace(token, "[redacted]", StringComparison.Ordinal);
    Console.WriteLine(text);
    return Task.CompletedTask;
}

client.Log += WriteLogAsync;
```

上の`token`はログインに使用したトークンです。外部トランスポートの例外にもリクエスト情報が入る可能性があるため、アプリ側でも認証情報を除去します。クライアントシークレットや音声の接続許可情報を出力してはいけません。

## 出力先と処理時間

コンソールやファイルへの短い書き込みから始めてください。ネットワーク経由のログ送信は容量制限のあるキューへ分離し、SDKのイベント処理を長時間待たせないようにします。ログの送信失敗がBot全体の再帰的なエラー出力を発生させない設計にします。

機密情報を含み得るメッセージ本文の収集は、運用要件に合わせて制限してください。通常は操作名、Guild ID、Channel ID、結果、所要時間で調査できるようにします。

[Serilogとの接続](xref:Guides.OtherLibs.Serilog)では構造化された出力の例を説明しています。
