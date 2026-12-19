# FluxerFramework への貢献

FluxerFramework は Discord.NET **3.20.2** を基準に Fluxer 向けの通信と互換 API を実装しています。ライセンスと上流の著作権表示は [LICENSE](LICENSE) に従って保持します。

## 変更の進め方

解決する問題と最終的な振る舞いを説明してください。パッケージ名と公開名前空間は、どちらも `FluxerFramework.*` です。`DiscordSocketClient` など、using 変更によるソース移行に必要な型名は維持しています。サービスの差を隠して互換性を約束せず、未対応の操作は明示的に扱います。

.NET SDK **10.0.403** 以上の10.0系（`global.json` の `rollForward: latestFeature`）とランタイム **10.0.14** を使い、`net10.0` を対象にします。実装とコンパイルエラーを解消してから検証へ進みます。

```powershell
dotnet build FluxerFramework.slnx -c Release
dotnet test test/FluxerFramework.Tests.Unit/FluxerFramework.Tests.Unit.csproj -c Release
dotnet test test/FluxerFramework.Tests.Mock/FluxerFramework.Tests.Mock.csproj -c Release
dotnet run --project test/FluxerFramework.Interop.Smoke/FluxerFramework.Interop.Smoke.csproj -c Release
```

外部サービスを使うテストは通常の単体検証と分けます。実 Bot 検証は専用ギルドとプロセス環境変数を設定して実施し、対象・変更・後片付け・未検証範囲を報告します。機密値はソース、ログ、文書、パッケージへ含めません。

## 実装とレビュー

既存ファイルの書式に合わせます。公開 API のコメントには用途、引数、戻り値、必要な例外を記載します。System.Text.Json への移行は、固定スキーマをソース生成で確実に扱える範囲で行い、不明な JSON を欠落させません。

NativeAOT は publish 成功、警告数、起動時の検証範囲、実ネットワークでの確認を区別します。未検証のプロファイルへ対応済みフラグを付けません。Interop は変換元の型・状態・所有権を確認し、ライブリソースには明示的な ID マッピングを要求します。

文書の編集方針は [docs/CONTRIBUTING.md](docs/CONTRIBUTING.md)、変更記録は [CHANGELOG.md](CHANGELOG.md) を参照してください。

## パッケージ

`tools/pack.ps1` でローカル成果物を作り、`tools/verify-packages.ps1` で内容を確認します。SDK アセンブリと NuGet パッケージは署名しません。この手順は NuGet や GitHub へのアップロードを行いません。
