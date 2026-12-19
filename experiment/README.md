# 実験コード

このディレクトリは Discord.NET 3.20.2 由来の実験的な実装を保持します。FluxerSharp の通常 SDK と同じ検証・配布対象ではありません。

| ディレクトリ | 現在の扱い |
| --- | --- |
| `FluxerSharp.Rpc` | Discord 固有の RPC 実験。Fluxer RPC を実装しておらず、プロジェクトは無効化 |
| `FluxerSharp.Relay` | 未完成の relay 実験。Fluxer 用プロトコルではなく、プロジェクトは無効化 |
| `FluxerSharp.BuildOverrides` | 実行時の差し替え実験。Fluxer 用の配信サービスや NuGet パッケージを提供しない |
| `FluxerSharp.Analyzers` | 配布対象外の analyzer 実験。既存 ConfigureAwaitAnalyzer に有効な診断実装はない |

通常ソリューション `FluxerSharp.slnx` と `tools/pack.ps1` は、これらを SDK パッケージとして配布しません。ファイル名や名前空間の変更だけで、サービス互換性や NativeAOT 対応が得られるわけではありません。

利用可能な SDK、ビルド方法、検証結果はリポジトリ直下の README を確認してください。実験を製品機能へ昇格する場合は、Fluxer 側の仕様、依存関係、寿命管理、配布方法を別途定義して検証します。
