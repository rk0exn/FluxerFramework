---
uid: Guides.OtherLibs.Serilog
title: Serilog
---

# FluxerFrameworkのログをSerilogへ渡す

SerilogはBotアプリが選択して導入する外部ライブラリです。FluxerFrameworkの必須依存ではありません。Botプロジェクトへ`Serilog`と使用するSink（この例では`Serilog.Sinks.Console`）を追加します。対応バージョンと設定は[Serilog公式リポジトリ](https://github.com/serilog/serilog)を確認してください。

```csharp
using FluxerFramework;
using Serilog;
using Serilog.Events;

using var log = new LoggerConfiguration().WriteTo.Console().CreateLogger();
client.Log += entry =>
{
    var level = entry.Severity switch
    {
        LogSeverity.Critical => LogEventLevel.Fatal,
        LogSeverity.Error => LogEventLevel.Error,
        LogSeverity.Warning => LogEventLevel.Warning,
        LogSeverity.Info => LogEventLevel.Information,
        LogSeverity.Debug => LogEventLevel.Debug,
        _ => LogEventLevel.Verbose
    };
    var text = entry.ToString().Replace(token, "[redacted]", StringComparison.Ordinal);
    log.Write(level, "{SdkSource}: {SdkText}", entry.Source, text);
    return Task.CompletedTask;
};
```

`client`と`token`は起動処理で用意した値です。生の例外オブジェクトを別の引数として追加すると、除去前のトークンが例外の文字列に残る可能性があります。出力するフィールド全体について機密情報を確認してください。

構造化ログでは、テンプレートを固定し、操作の名前やIDを値として渡します。メッセージ本文全体やユーザーの入力を無制限に保存する必要はありません。

ネットワークSinkを使う場合は、長い送信をSDKのイベント処理へ直接持ち込まないようにします。バッファー上限と終了時の排出を管理します。Serilogと選択したSinkのNativeAOT対応は、その依存先も含めて別途確認してください。
