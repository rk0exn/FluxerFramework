---
uid: FAQ.BuildOverrides.WhatAreThey
title: Build Overrides
---

# Build Overrides の扱い

`experiment/FluxerFramework.BuildOverrides` は移植元から残された実験コードです。FluxerFramework の配布パッケージには含まれず、Fluxer 用の更新配信サービスも提供していません。旧 `Discord.Net.BuildOverrides` パッケージや上流の override 配信 URL を FluxerFramework の導入手順として使わないでください。

修正を試す場合は、レビューできるソース変更を現在のチェックアウトへ適用し、固定した .NET SDK 10.0.403 でビルドします。実装とコンパイルエラーの解消を済ませてから、対応するローカル検証、必要なら明示的に設定した Fluxer テスト環境で確認します。

この実験コードは実行時のアセンブリ読み込みを含むため、NativeAOT 対応を示すものではありません。配布可能な差し替え機構として利用するには、別途仕様と検証が必要です。
