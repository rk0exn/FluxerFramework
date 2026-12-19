# ドキュメントの編集と生成

FluxerFramework の文書は、この `docs/` とリポジトリ直下の README で管理します。パッケージ名・アセンブリ名・公開名前空間は、すべて `FluxerFramework.*` です。移植元 Discord.NET 3.20.2 の仕様を、検証せず Fluxer の動作として記述しないでください。

DocFX 設定は `docs/docfx.json` にあります。使用する DocFX とカスタムテンプレートの互換性を確認した環境で、リポジトリ直下から実行します。

```powershell
./tools/build-docs.ps1
# 出力先: artifacts/docs-site-release/
```

.NET ソースのビルドには SDK **10.0.403** を使います。対象は `net10.0`、検証用ランタイムは **10.0.14** です。スクリプトはDocFX 2.81.0を使い、XML内のサンプル参照に必要な基準パスを現在のチェックアウトから解決します。DocFXが未配置ならNuGet.orgから取得します。警告はエラーとして扱います。サイトの生成と外部公開は別の操作です。

`_overwrites/` の `uid`、`remarks`、`example` などの YAML は、生成 API へ本文を差し込む指定です。実際の型名と一致させ、参照先の存在を確認してください。画像は現在の FluxerFramework リソースを使い、旧 Discord の UI やロゴを利用例へ流用しません。

編集方針は [CONTRIBUTING.md](CONTRIBUTING.md) に記載しています。DocFX 自体の導入方法は [公式ドキュメント](https://dotnet.github.io/docfx/) を参照してください。
