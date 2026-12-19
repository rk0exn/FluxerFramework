# FluxerSharpのブランド資産

`FluxerSharp.png` は全NuGetパッケージ共通の128 × 128 PNG（18,025バイト）です。`FluxerSharp.source.png` は生成した1254 × 1254の原本です。[Discord.Net 3.20.2のNuGetアイコン](https://api.nuget.org/v3-flatcontainer/discord.net/3.20.2/icon) の紫の斜め帯と白いモノグラムを基に、FluxerSharp用のF＋#へ変更しました。

2026年11月7日に組み込みimagegenで生成し、NuGet推奨寸法へ.NETで書き出しました。`FluxerSharp.targets` が全10パッケージへ同梱し、`tools/verify-packages.ps1` が宣言と画像バイトの一致を確認します。ドキュメントのfavicon・ヘッダーロゴ・明暗のワードマークにも同じ図案を使います。継承したDiscordのスクリーンショットやロゴは配布対象に残していません。

生成プロンプト:

> Use case: logo-brand. Asset type: square NuGet package icon for FluxerSharp. Image 1 is the reference image: the official Discord.Net 3.20.2 NuGet icon. Generate a finished new FluxerSharp icon based closely on that reference's visual design: deep purple square background, a few broad brighter purple diagonal rounded bands, bold white geometric monogram in the foreground, flat clean edges and strong tiny-size legibility. Replace the reference's white D with a large distinctive angular white F, accompanied by a smaller bold white sharp sign (#) integrated on its right, forming a balanced compact F# emblem for the name FluxerSharp. Preserve the reference's purple palette, diagonal motion and simple flat style. Center the monogram with generous safe margins; keep the F dominant, make the sharp sign clear and separate, avoid ambiguous letter shapes. No words, no D, no Discord mascot, no extra symbols, no border, no shadow, no gradient, no 3D, no mockup. One square final icon only, opaque background. Prefer a compact optimized PNG suitable for NuGet, 256 by 256 pixels if possible.
