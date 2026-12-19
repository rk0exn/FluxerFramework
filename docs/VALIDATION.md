# FluxerFrameworkの検証記録

2026年12月19日、Windows x64、.NET SDK 10.0.403 / .NET 10.0.14でビルドと実Botを再検証しました。成果物は署名なしの開発版0.1.0-devです。以前の検証を示す箇所には日付を併記します。

1.0.0の正式版パッケージは `tools/pack.ps1 -Release` で作成し、10個のnupkgの版・依存関係・同梱物を `verify-packages.ps1 -ExpectedVersion 1.0.0` で検査しました。ビルドの警告0・エラー0、単体826件・モック57件、Interop smokeが成功しました。新規プロジェクトから `FluxerFramework` と `FluxerFramework.Interop` の1.0.0を参照し、依存の9パッケージがすべて1.0.0で解決されること、実行時の版が `1.0.0`（アセンブリ版1.0.0.0）であることを確認しました。実Botの記録は下記の0.1.0-dev時点のものです。

同日、SDK 10.0.405（`global.json` の `latestFeature`）でも再確認しました。Releaseビルドの警告0・エラー0、単体826件・モック57件、Interop smoke、宣言・メンバー検査、文書検査、10個のパッケージ作成と検査、`samples/` 9プロジェクトのビルドが成功しました。リポジトリ外の新規プロジェクトからローカルnupkgだけを参照し、`CommandService` へのモジュール登録までを実行しました。実Botの再実行は含みません。

続けて、最初の移植コミット「Port Discord.NET 3.20.2 to FluxerFramework 0.1.0-dev for Fluxer」のReleaseビルドで実Botチェックを再実行しました。次の8回はすべて終了コード0で、ログにトークンは含まれません。

| モード | 結果 | `_data_track` 閉鎖ログ |
| --- | --- | --- |
| 基本 | 両ギルドのREST・Gateway・添付・Webhook・検索・招待・監査ログ | 0件 |
| 拡張＋音声（再参加） | 権限上書き、プレフィックスコマンド、公開スレッド、投票、ステージ、通常停止2回、同一セッション再開、PCM 440 Hzを2回 | 4件 |
| 投票 | 両ギルドで通常投票と匿名投票の作成・非公開集計・403・終了・結果通知 | 0件 |
| ステージ＋音声 | 両ギルドのステージ操作、ギルド2での話者昇格と440 Hz受信 | 2件 |
| 音声復旧 | 440〜1,760 Hzの7段階、切断中の退出の再開後送信 | 5件 |
| 直接PCM／Opus／直接Opus（再参加） | 各経路で440 Hzを2回受信。Opusは検証用のx64版libopusを使用 | 各4件 |

`Attempted to drop unknown FFI handle` は全実行で0件でした。実行後のREST照会で、両ギルドに一時チャンネル・役職・Webhook・アクティブスレッドが残っていないことを確認しました。

| 検証 | 結果と範囲 |
| --- | --- |
| Releaseビルド | ソリューション全体で警告0・エラー0 |
| 単体テスト | 826件成功、失敗・skip 0。音声の復帰期限と接続許可の変換、値・設定・結果・属性、参照と所属、incoming interaction data/context、Commands/Interactions graph、modal、Localization、全標準監査データのdispatch、transportの所有権、DAVEのmanaged lifetimeなど |
| ローカルHTTP/WebSocketモック | 57件成功、失敗・skip 0。再開時の退出送信、新規セッションへの切り替え、再接続待ち中の停止、ステージのREST操作、参加待ち・拒否・中止、検索のページ境界、招待、スレッドのカーソル・参加状態・101人のページ分割、投票の作成・終了と匿名集計、投票者101人のページ分割、結果通知、Webhook、再接続・停止とサーバー側切断のコードを含む |
| Interop smoke | 2026年12月19日のJIT実行成功。固定内部アクセサー、値、全11種modal builder、service構造とparser registryのコピー、整数reader、独立したDAVEの値コピーを含む |
| NativeAOT Core | 2026年11月10日に全Coreを保持したpublish・値操作の実行に成功。解析警告0 |
| NativeAOT通信 | 2026年12月9日に固定schemaのローカル通信profileをpublish・実行成功。解析警告316行。実サービスの音声や全通信のNativeAOT検証ではない |
| NativeAOT Interop | 2026年11月10日の拡張profileのpublish・実行成功。解析警告36。元SDKのgeneric readerはnative codeとconstructor metadataの両方を閉じた型ごとに保持 |
| 型の棚卸し | 公開1048型すべてに対応型。非static1007型すべてに正確なreceiver／generic定義と期待するtarget戻り値の宣言。1059 overload、宣言欠落0。公開enum127型・属性81型を含む |
| 公開・保護メンバー | 名前空間を対応付けて9,670件の宣言を照合。引数の追加のみの差異0件、欠落0件。コンストラクター、メソッド、演算子、アクセサーとフィールドを対象にした検査 |
| 元サンプル移行 | Discord.NET 3.20.2の9プロジェクト、C# 36ファイル中53か所のusingを置換。net10.0とローカルnupkgに参照を変更しビルド成功、警告・エラー0。元サンプルの実行は対象外 |
| 宣言gateの負検査 | 隔離環境で旧595宣言版のInteropへ交換すると不足444型・終了コード3。現行binのhashは不変 |
| Markdown・画像 | Markdown110件、継承画像90点の置き換え。現画像10点。ローカル参照・UID・SVGの検査エラー0 |
| NuGet・利用側検証 | 10個のnupkg・9個のSDK DLLが署名なし。アイコン・README・LICENSE・7個の元SDK依存とtarget依存を検査。新しいpackage cacheとsource mappingで独立consumerを復元し、WebSocket生成・Interop実行成功。DLL 9個をビルド出力、うち8個を独立した2つの利用側の出力とも照合 |
| DocFXサイト | DocFX 2.81.0による最終生成を実施。結果とローカルresource検査はartifacts/validationへ記録。外部公開は未実施 |

単体試験と宣言gateは異なる証拠です。型の宣言が揃っていても、全入力状態・全API・全外部アプリの動作を試験した数ではありません。各型の必須mapping、target context、独立した対応物へのbindingは[互換性対応表](COMPATIBILITY.md)と[Interopの契約](../src/FluxerFramework.Interop/README.md)を参照してください。

## NativeAOTの範囲

12月19日は通常の.NET実行を優先し、NativeAOTの再発行は行っていません。下記は以前の検証範囲です。

通信profileはSystem.Text.Jsonのreflectionを無効にし、ローカルHTTP/WebSocketサーバーでDiscovery、REST user/channel/単純message、Identify・Heartbeat、DM/グループ受信者付きREADY、通常リアクション4種、Typing、グループ受信者の追加/削除とcache所有権を確認します。rich payloadや未知の項目は必要に応じて従来のserializerへ戻すため、SDK全体のNativeAOT認証ではありません。

Interopの拡張profileは、値・設定・結果・属性・保存済み例外・添付/波形・監査primitive/Info・modalの11部品とgetter/setter、独立したnative allocationのコピーと二重解放防止に加え、実際の元CommandService/InteractionServiceから設定・空module graph・4 parser registryを移し、target整数readerを実行します。元SDKのreflectionによる15 primitive readerと16 nullable reader生成には、試験側で閉じたconstructor codeとmetadataを保持します。元SDK全般のNativeAOT互換を意味しません。

DAVEのcallback lifetime試験はnative libraryを呼ばないmanaged試験です。開始callとcallbackの完了順序、取消後のlate callback、GC root、C文字列の終端、ID配列・spanの解放を検証しています。暗号プロトコルや実際のnative sessionのE2EE検証と区別します。

## Gatewayと音声接続の復旧

2026年12月19日、TestSV2で実Bot 2台を使い、同じ送受信クライアントで各周波数を5フレーム以上検出しました。毎回周波数を変え、前の受信バッファが残っていても成功と判定しないようにしました。

| 操作 | 受信したPCM |
| --- | --- |
| 初回の接続 | 440 Hz |
| 受信側のGatewayをコード4000で切断し、同じセッションを再開してメッセージを再配送 | 660 Hz |
| 送信側のLiveKitシグナリングを再接続 | 880 Hz |
| 管理操作で受信側を別の音声チャンネルへ移動して元に戻す | 1,100 Hz |
| 送信側のLiveKitを完全再接続し、送信トラック1本を再公開 | 1,320 Hz |
| 受信側のLiveKitを完全再接続 | 1,540 Hz |
| 強制GC後に16秒待ち、両Botの接続IDと所属チャンネルを確認 | 1,760 Hz |

[Livekit.Rtc.Dotnet 0.1.9](https://www.nuget.org/packages/Livekit.Rtc.Dotnet/0.1.9) の `SimulateScenarioAsync` で切断を発生させ、実際のルームで再接続を確認しました。LiveKitの再接続中にGatewayが退出を配信しても、同じ接続IDの復帰を最大15秒待ちます。通常の退出と明示的な停止は対象外です。最後に受信側のGatewayを再度切断し、切断中に退出しました。再開時に退出が1件だけ送信され、送信側の接続は維持されました。

プロジェクト参照とローカルNuGet参照の両方で、上表の7段階、受信ストリーム4本の生成と破棄、両Botの退出後のキャッシュ消去を確認しました。[LiveKitの終了処理](https://github.com/livekit/rust-sdks/blob/2a6809013a85f75f3bc3e8767213059e7634f59e/livekit-ffi/src/room_apis/server/room.rs#L382-L392) に合わせて、各SIDの最後のトラックをルーム終了まで保持しています。修正後は両方の復旧試験でそれぞれ `Attempted to drop unknown FFI handle` は0件、補助チャネルの閉鎖は4件でした。実際の回線を長時間遮断する試験は行っていません。

## ステージと音声参加の検証

2026年12月19日、TestSV1とTestSV2に一時ステージを作成し、開始、[インスタンスのGET](https://docs.fluxer.com/http-api/stage-instances/)、トピック変更、発言要求・モデレーション権限の書き込みと削除、終了、終了後の再取得、チャンネル削除を確認しました。Gatewayの開始・編集・終了通知でも状態を照合しました。

TestSV2では両Botが聴衆として接続し、挙手と取り消し、Bot 1の話者昇格、Bot 2で440 HzのPCM信号を5フレーム以上受信、聴衆への復帰、Bot 1によるBot 2の話者昇格と解除、両Botの退出まで成功しました。昇格直後に古い接続から送ろうとすると失敗したため、内蔵クライアントがマイク送信可能になったことを `CanPublishAudio` で確認してから送信します。ステージの最終検証では `_data_track` の閉鎖ログが2件ありました。

両Botはメインルームに配置されました。[音声仕様](https://docs.fluxer.com/voice/)の聴衆用ルームでの中継ID、[Gateway通知](https://docs.fluxer.com/gateway/events/)の人数と参加者同期、参加待ちの再試行、拒否時の例外とイベント、参加中止後に遅れて届く許可の処理はローカルで検証しました。実際の大規模な聴衆の分割、満員時の入場待ち、一般ユーザーによる招待承諾は未検証です。

## 投票の検証

2026年12月15日には両ギルドで `POLLS_UNAVAILABLE` が返りました。12月19日は両ギルドで旧フラグ `HasPolls` がfalseのまま、通常の投票を作成できました。質問と絵文字、Gateway通知、空の投票者一覧、締め切り、確定した集計、結果メッセージと埋め込みを確認しました。[投票API](https://docs.fluxer.com/http-api/polls/)では `POLLS` フラグは廃止されています。Botは投票できないため実投票者がいる場合の集計は未検証です。

プロジェクト参照とローカルNuGet参照の両方で、両ギルドに通常投票と匿名投票を作成しました。作成時は `ModeratorsSeeAnonymousVotes = false`、集計は `AfterEnd` とし、RESTとGatewayの両方で票の内訳が非公開であることを確認しました。終了後は確定した集計を取得でき、投票者一覧は終了前も終了後もHTTP 403（`MISSING_PERMISSIONS`）になりました。

ローカル検証では投票送信のJSON、非公開の集計と選択情報、投票者一覧のページ送り、締切要求への応答、結果メッセージの参照と埋め込みを検査しました。[Gateway通知](https://docs.fluxer.com/gateway/events/)の単体テストでは、匿名・非公開の票と複数票の処理、互換イベントの発火条件、終了後の選択情報の消去を検査しました。

## 実Botの通信記録

2026年12月19日の再実行で、TestBot1/2のREADY、両テストギルドでのチャンネル・役職・メンバー検索・権限上書き・メッセージ・通常リアクション・ピン・監査ログ、添付のバイト一致、Webhookの作成/編集/送信/削除とアイコン保持、検索のフィルター・ページ境界、招待とGateway通知、Bot1からBot2へのPCMを確認しました。ギルド2では変換したEmbed、返信、typing、編集・削除イベントと、プレフィックスコマンドの成功・失敗も確認しました。

TestSV2の一時チャンネルで公開スレッドを作成し、Bot 2の参加、両Botの参加状態の取得、送信、改名、退出、スレッド削除とキャッシュからの除去を確認しました。親チャンネルを指定した再同期とアーカイブの保持は単体テストで検証しました。[Gateway仕様](https://docs.fluxer.com/gateway/threads/)と[REST仕様](https://docs.fluxer.com/http-api/threads/)を参照しています。

12月13日の初回の総合実行では、新しい[チャンネル設定](https://docs.fluxer.com/http-api/channels/) `moderators_see_anonymous_votes` の受信時に従来のデコーダーへ切り替わり、検証が停止しました。修正後は作成時に明示したfalseを確認し、権限上書きの更新2件、音声状態4件、音声サーバー通知1件がすべて生成済みデコーダーで処理されました。通常の.NET実行で確認した結果です。

Bot 2の通常停止・再起動を2回行い、いずれも無効なResumeを試さず新規READYに到達し、購読と双方向通信を維持しました。別に、クライアント側から終了コード4000で意図的に通信を閉じ、切断中にBot 1が送ったメッセージを同じセッションで再配送できたこととRESUMEDを確認しました。終了コード0で完了し、実行後のAPI照会でも両ギルドに対象の一時チャンネル・役職・Webhook・アクティブスレッドが残っていないことを確認しました。制御した切断の結果であり、すべての実ネットワーク障害や長時間運用を保証するものではありません。

実Botチェックは実装とコンパイルエラーを解消してから実行します。オーナーへのBAN・kick、Computer Useは行いません。トークンやclient secretをsource・package・ログへ含めません。実サービスの通信記録と、今回追加した全変換の実サービス検証は同一ではありません。

12月13日にWindows x64で `CreatePCMStream`、`CreateDirectPCMStream`、`CreateOpusStream`、`CreateDirectOpusStream` をそれぞれ実行し、別のBotが受信したPCMから440Hzの信号を5フレーム以上検出しました。初回は直接送信2経路で20msの入力が拒否されました。10msずつに分割する修正後は4経路すべて終了コード0です。Opusは検証時のみ同梱アーカイブのx64版libopusを使用し、NuGet配布物には含めていません。各回で補助データチャネルのエラーが2件ずつ残りました。

12月14日には4経路それぞれで同じ音声チャンネルに2回参加し、全8回で440Hzの信号を受信しました。受信側は1回目に `IAudioClient.StopAsync()`、2回目に音声チャンネルの `DisconnectAsync()` を使いました。各経路で受信側のGatewayに参加2件・接続IDを含む退出2件を確認し、両Botで各回の退出後に音声接続と参加者のキャッシュが空になりました。通信断からの自動復帰は別途検証が必要です。

12月15日も4経路を各2回実行し、全8回で信号を受信しました。各実行で受信側の参加・退出を2回ずつ観測しました。通常PCMは総合検証、ほかの3経路は音声限定検証での結果です。両ギルドのチャンネル、役職、Webhook、稼働中のスレッドを検証後にRESTで再照会し、一時リソースが残っていないことを確認しました。

12月19日も4経路で同じ試験を行い、全8回で440 Hzを受信しました。受信側では各経路で2回ずつ参加・退出し、両Botの音声キャッシュが毎回消去されました。全8回でハンドル解放警告はありませんでした。

| 12月19日の音声検証 | 440Hz受信 | 補助チャネルの閉鎖ログ |
| --- | --- | --- |
| PCM | 2回中2回 | 4件 |
| 直接PCM | 2回中2回 | 4件 |
| Opus | 2回中2回 | 4件 |
| 直接Opus | 2回中2回 | 4件 |

Livekit.Rtc.Dotnetは0.1.9を使用します。旧0.1.7で出ていた`unknown SDK name in signal options: dotnet`は0.1.9の実行では観測されませんでしたが、`_data_track closed unexpectedly`は12月14日の初回の総合検証で2件、同じチャンネルへの再参加を含む最終の総合検証で4件発生しました。いずれも各回のPCM受信確認と停止処理より前に発生しました。ログ抑制を行わない0.1.9の実行では到達できない仮想ネットワークからのSTUN/TURN試行に関するlibwebrtcの警告216件・エラー272件も出ました。ネイティブログには一時ICE認証情報が含まれたため該当行を記録から除き、件数だけを保存しました。最終実行は `RUST_LOG=warn,libwebrtc=off` でlibwebrtcログを抑制し、その他のLiveKitログを保持しています。PCM成功だけで補助チャネルや全候補経路の問題が解消したとは判断していません。[依存先の更新内容](https://github.com/pabloFuente/livekit-server-sdk-dotnet/releases/tag/rtc-0.1.9)、[関連する上流報告](https://github.com/livekit/agents/issues/6250)

[LiveKitのRust実装](https://github.com/livekit/rust-sdks/blob/livekit-ffi%2Fv0.17.0/livekit/src/rtc_engine/rtc_session.rs#L703-L723)では、接続状態にある送信側で補助チャネルの閉鎖を検出すると、このログを出します。[LiveKitサーバーの実装](https://github.com/livekit/livekit/blob/master/pkg/rtc/transport.go#L955-L964)にはデータトラックの有効設定によって扱いを変える分岐があります。Fluxer側の設定および閉鎖原因は未確認です。

全API、長時間接続、全切断・レート制限条件、E2EE、全変換のNativeAOT動作は未検証です。接続済みclient・voice grant/pipeline・native handleは、独立して初期化したtargetへの明示bindingであり、sessionや暗号状態を自動コピーしません。Botのslash command/button/modal等は[Fluxer公式案内](https://fluxer.com/help/slash-commands)でも未提供です。

再実行方法は[最初のBot](guides/getting_started/first-bot.md)、[実Botチェック](../test/FluxerFramework.LiveChecks/README.md)、[Interop](../src/FluxerFramework.Interop/README.md)を参照してください。ログと集計はローカルの`artifacts/validation/`へ出力します。
