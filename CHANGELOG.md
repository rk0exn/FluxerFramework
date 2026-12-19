# FluxerFramework 変更記録

1.0.1までの名前はFluxerSharpです。以下の1.0.1以前の記録は、当時の名前のまま残しています。

## 1.0.2（2026-12-19）

- 名前をFluxerSharpからFluxerFrameworkに変更しました。NuGet.orgに別の作者による `FluxerSharp.*` パッケージがあり、名前が重なるためです。`FluxerFramework.*` はNuGet.orgに同名のパッケージがないことを確認しています。
- パッケージID・アセンブリ名・ソリューション名を `FluxerSharp.*` から `FluxerFramework.*` に変更しました。
- 公開名前空間を `Fluxer.*` から `FluxerFramework.*` に変更しました。移行するには、`using Fluxer;` と `using Fluxer.*;` を `using FluxerFramework;` と `using FluxerFramework.*;` に置き換えます。`DiscordSocketClient` などの型名と、エンティティの `Fluxer` プロパティは変わりません。
- リポジトリを [rk0exn/FluxerFramework](https://github.com/rk0exn/FluxerFramework) に改名し、パッケージのリポジトリURLとプロジェクトURLを変更しました。
- アイコンのモノグラムを「F＋s」から「F²」に変更しました。NuGetパッケージのアイコン、ドキュメントのfavicon・ヘッダーロゴ・ワードマークに反映しています。
- Interopが型名の文字列で対応付けている箇所（Discord.NETの型名からの変換と `UnsafeAccessorType`）も、新しい名前空間に合わせました。
- 名前と名前空間以外の公開APIと動作は1.0.1から変更していません。

## 1.0.1（2026-12-19）

- アイコンのモノグラムを「F＋#」から「F＋s」に変更しました。.NETのF#のロゴと見分けやすくするためです。NuGetパッケージのアイコン、ドキュメントのfavicon・ヘッダーロゴ・ワードマークに反映しています。
- 英語版の [README.EN.md](README.EN.md) を追加し、READMEに言語の切り替えリンクを付けました。
- FluxerSharpはNuGet.orgで配布しておらず、同名のパッケージは公式のものではないという警告を、READMEとパッケージ同梱のREADMEに追加しました。
- ライブラリのコードと公開APIは1.0.0から変更していません。

## 1.0.0（2026-12-19）

最初の正式版です。Discord.NET 3.20.2の公開APIを基準に、`using Fluxer.*` へ移行してFluxer Botを開発できます。以下の0.1.0-devの記録は、正式版までの開発履歴です。

- 全パッケージの版を `1.0.0` にしました。`tools/pack.ps1 -Release` で正式版、`-Release` なしで開発版 `1.0.0-dev` を作成します。作成前に出力先の古いパッケージを削除し、作成後に `SHA256SUMS.txt` を生成します。
- CIは `v1.0.0` のようなタグで正式版を作成し、タグとパッケージの版の一致を検査します。作成したパッケージは成果物として保存します。
- 文書の版の記述とインストール手順を1.0.0に合わせました。
- リポジトリを [rk0exn/FluxerSharp](https://github.com/rk0exn/FluxerSharp) で公開し、パッケージのリポジトリURLとプロジェクトURLに設定しました。LICENSEには、このリポジトリの著作権表示と移植元Discord.NETの著作権表示を併記します。
- パッケージはNuGet.orgでは配布せず、リポジトリから作成します。作成者署名はありません。
- リポジトリのオブジェクト形式をSHA-256にしました。SourceLinkはSHA-256のコミットIDを受け付けないため、リポジトリ直下の `Directory.Build.props` で無効にしています。パッケージにはコミットIDを記録します。
- トークン検証テストのサンプル値を分割した定数で組み立て、トークン形式の文字列がソースにそのまま現れないようにしました。

## 0.1.0-dev — 開発環境とサンプル（2026-12-19）

- `global.json` の `rollForward` を `latestFeature` に変更し、10.0.403以上の10.0系SDKでビルドできるようにしました。CIは `global.json` からSDKを導入します。
- CIで `samples/` の全プロジェクトのビルドと、ローカルパッケージの作成・検査を実行します。
- サンプルのトークンを環境変数 `FLUXER_BOT_TOKEN` に統一しました。WebhookClientはFluxerのWebhook URLを `FLUXER_WEBHOOK_URL` から読み、Audioは `FLUXER_GUILD_ID` と `FLUXER_VOICE_CHANNEL_ID` を使います。Fluxerの音声で使われない `EnableVoiceDaveEncryption` の指定を削除しました。
- [サンプル一覧](samples/README.md) に、Fluxerで実行できる範囲と必要な環境変数をまとめました。

## 0.1.0-dev — 音声接続の復旧（2026-12-19）

- Gatewayの同一セッション再開時に音声接続を維持し、切断中に依頼された退出を再開後に送信します。新規セッションには古い退出要求を引き継ぎません。
- LiveKitの再接続中に一時的な退出が通知された場合、同じ接続IDの復旧を最大15秒待ちます。再購読で同じSIDのトラックが置き換わる場合も受信ストリームを更新します。
- `SocketVoiceServer.ToFluxer()` で、別途取得したFluxerの接続許可から `Room` と `Shard` を引き継ぎます。
- 投票ガイドで廃止された `POLLS` フラグの扱いを更新しました。両テストギルドで通常投票と匿名投票の作成、集計、締め切り、結果通知とアクセス制限を確認しました。

## 0.1.0-dev — ステージと音声参加（2026-12-15）

- ステージの取得をGETに修正し、トピック変更後もライブ状態とインスタンスIDを保持。ステージ専用の権限、人数通知、Gateway同期と話者判定に対応。
- 音声の参加拒否を `VoiceStateUpdateException` と `VoiceStateUpdateFailed` で通知。入場待ちの再試行、接続前の停止、遅れて届く接続許可を処理。
- `CanPublishAudio`、`ClearRequestToSpeakAsync()`、ステージの聴衆用ルームでの中継話者IDの認識を追加。
- 2ギルドでステージの作成から終了まで、2 Bot間で挙手、話者の昇格・解除と440 Hzの受信を確認。分割された聴衆用ルームと満員時の挙動は実環境では未検証。

## 0.1.0-dev — 投票、集計結果と音声の再参加（2026-12-14）

- 音声クライアントの停止とギルドの後処理が同じ退出要求を二重送信する経路を修正。古い接続の遅延通知で新しい接続を終了させないように変更。
- 同じ音声チャンネルへの再参加と440Hzの再受信を実Botで検証。LiveKitの補助チャネル閉鎖エラーは残存。

- RESTとWebhookの投票送信で匿名設定と公開時期を指定可能にし、質問・選択肢・期間・レイアウトを送信前に検査。
- 匿名投票、集計非公開時の合計票、複数票のGateway通知、投票者一覧のページ送り、投票終了結果の埋め込みを処理。
- `PollVoteChanged` を追加。投票者と回答が開示される場合は従来の投票イベントも通知。
- ステージの管理と匿名投票者の閲覧に関する権限を追加。両テストサーバーでは投票作成が `POLLS_UNAVAILABLE` で拒否されたため、作成後の処理はローカル検証。

## 0.1.0-dev — 通常の.NET実行と公開スレッド（2026-12-13）

- LiveKitへのPCM・Opus直接送信が20msの入力で失敗する問題を修正。直接送信は10msフレームへ分割し、末尾をFlush時に無音で補完。実Bot間で通常・直接の計4経路を検証。
- チャンネルの `ModeratorsSeeAnonymousVotes` に対応。未指定と明示したfalseを区別し、匿名投票の設定を含むチャンネル更新を処理。
- RESTのスレッド一覧で参加情報をスレッドIDに対応付け、親チャンネルの絞り込みと参加者の100件ごとの取得を修正。メッセージから作るスレッドでは専用のリクエスト項目を使用。
- Gatewayの初期同期、親チャンネル単位の再同期、参加者の差分と一覧、退出・削除時のキャッシュを修正。実Bot間で公開スレッドの作成から削除までを検証。
- Discord.NET 3.20.2の権限構造体とHTTP例外の7つの署名を復元。Fluxer固有の引数を明示した場合は拡張版を使用。
- 宣言検査に `--require-members` を追加。公開・保護されたメンバーの署名9,670件を比較。

## 0.1.0-dev — 実サービス検証（2026-12-09）

- Gatewayの通常停止と再開可能な切断を区別し、終了したセッションへの不要なResumeを防止。再接続時とサーバーからの異常切断応答には再開可能な終了コードを使用。
- 権限上書きのキャッシュ更新・削除を、対象IDと対象種別の組み合わせで扱うよう修正。
- Livekit.Rtc.Dotnetを0.1.9へ更新。PCM転送は実Bot間で成功したが、補助data channelの依存側エラーログは継続。
- 実Bot2体による通常停止後の再接続、同一セッションのResumeと切断中メッセージの再配送、プレフィックスコマンド、権限上書き等を確認。

## 0.1.0-dev — 追補（2026-11-10）

- 公開1048型の対応を再検査し、非static1007型すべてに正確なtarget型を返すToFluxer入口を追加。1059宣言を値コピー、live context、独立した対応物、個別動作、元transportの契約ごとに記録。
- Commands/Interactionsのmodule・command・parameter・service registry、incoming interaction data/context、全11種のModalInfo、標準Localization、REST/Socket監査データ各59型と関連Infoを追加。
- transport・audioの所有権と破棄、Webhook/client bindingのID・認証・寿命、リクエストのpayload/headerとcompletion移譲を検証。DAVEのC文字列終端・メモリ解放・非同期callback lifetimeを補強。
- SDKのinteraction parameter配列、modal nullable converter、integration accountの代入、JSON/multipartのheader転送を修正。
- 全宣言gateを追加し、旧595宣言版への差し替えで不足444型・終了コード3になる負検査を追加。
- 単体757件・モック31件・JIT InteropとNativeAOTの3profileが成功。Core解析警告0、Socket316、拡張Interop36。型を固定した元generic readerのcodeとconstructor metadataを試験側で保持。
- 実Bot2体のREST/Gateway・添付・Webhook・検索・招待・PCMを再検証し、一時リソースの残存0件を確認。LiveKitの既知ログは残存。
- 未署名nupkg10個とSDK DLL9個を再検査。独立したcache/source mappingによるpackage consumerの復元・実行も成功。詳細はリポジトリの`docs/VALIDATION.md`を参照。

接続・暗号状態の自動コピー、全入力の動作保証、SDK全体のNativeAOT認証を意味しません。過去の記録は以下に保持します。

## 0.1.0-dev — 開発版（2026-11-07）

Discord.NET **3.20.2** を基準に Fluxer 向け SDK を構成しました。これは初期開発版の作業記録で、NuGet や GitHub で公開済みのリリースを意味しません。

### 実装

- パッケージ・アセンブリ・ソリューション名を `FluxerSharp.*` に統一。公開名前空間は `Fluxer.*`、移行用の `DiscordSocketClient` などの型名は維持。
- Fluxer のインスタンス検出、Bot 認証、Gateway Identify / heartbeat / resume、主要イベントとエンティティを実装。
- REST のメッセージ、通常リアクション、ピン、チャンネル、役職、権限、監査ログ、絵文字、ステッカー、メンバー検索などを Fluxer の経路とデータ形式へ対応。
- Webhook名変更時のアイコン保持、multipart省略値、添付ファイルdurationの新旧形式を処理。未対応のWebhook編集項目はHTTP送信前に通知。
- リンクチャンネルと Fluxer 固有権限を追加。HTTP エラーコード、フィールドエラー、小数秒のレート制限を処理。
- LiveKit を使った音声接続、PCM 送受信、Opus 入力用アダプター、送信完了待ちとミュート処理を追加。
- `FluxerSharp.Interop` に、Discord.Net 3.20.2 のCore enum・値・builder・例外・音声ストリームと、REST/Socket/Commands/Interactions設定の `ToFluxer()` を追加。ライブリソースは明示的な ID マッピングで取得。独自Provider・Callbackには明示的mapperを使用。
- Core の Newtonsoft.Json 依存を除去。固定スキーマを System.Text.Json のソース生成へ移行し、複雑な JSON の従来処理を保持。
- 通常リアクション・Typing・DM受信者付きREADYの固定形をソース生成へ追加。未知項目では従来処理へ戻す。旧形式エラー処理のPopulate/ToObject依存を除去。
- Gateway再接続時の待機・停止・エラー通知を修正し、resume、無効セッション、切断コードのモック検証を追加。
- DMキャッシュ削除時に、所有していないユーザー参照を減算する問題と一時ユーザーでの例外を修正。
- グループDMのスナップショット更新・追加・削除でユーザー参照を均衡させ、更新前メンバー一覧を保持。Recipients.Countも自分を含む場合だけ減算。
- 固定enumの列挙をジェネリックAPIへ変更し、DAVEのネイティブCallbackを型付きCdecl delegateで保持・変換。DAVE音声の実通信は未検証。
- 署名・アップロードを行わないローカル pack と、パッケージ内容・依存関係・署名状態の検証手順を追加。
- 文書と画像リソースを FluxerSharp 向けに改訂。
- 周辺enumを加えて公開enum127種のToFluxer宣言を完備。Commands/Interactionsの標準結果型、Commandsの19種類の属性をコピーし、未知の値・メタデータ・役職IDには明示的なマッピングを要求。
- Interactionsの属性60型を追加。宣言・モーダル設定・precondition・配列の状態を保持し、handlerや引数のType、役職ID、独自動作は明示的に対応付け。DAVEの暗号化・復号統計も全カウンターをコピー。
- Commandsの標準3contextをID対応から再構築。Socket所有クライアント/移行後Shardを検証し、キャッシュ外DMも明示メッセージで対応。実行例外・受信添付/編集後波形・ParameterChoice・component container interfaceを追加。
- モーダルbuilderと11部品、REST監査ログ49種とInfo10種を追加。親子関係・独立コピー・nullable値・歴史的IDを保持し、接続/initializer/live参照は明示対応付け。監査ログのnullable ChannelIdが0へ正規化される問題を回避。
- 公開型1048個の対応表とCI用の型/enum欠落検査を追加。全型の宣言・必須引数・マッパーを記録し、未宣言288型を未対応として表示。参照ソースは固定SHA-256を検査し、Git履歴なしでも再現可能。
- 属性81型の変換宣言もCIで検査。文書・画像の比較元を固定版のハッシュ一覧へ変更し、将来のコミットやGitのないアーカイブでも同じ検査を実行可能に。
- メッセージ検索をFluxerのPOST/ページ方式へ対応し、元のOffset/Limitを保持。検索応答のチャンネル情報を利用し、indexingを区別。
- 招待のnativeカウント・null参照・Gateway作成通知の入れ子IDに対応。SocketInviteのカウント取得時の未実装例外を除去。
- 参加済み非公開アーカイブスレッドのDateTimeカーソルを、limit指定の有無によらずsnowflakeへ変換。
- Livekit.Rtc.Dotnetを0.1.7へ更新し、予期しない音声切断の理由をDisconnectedへ保持。

### 検証

.NET SDK **10.0.403** / ランタイム **10.0.14** を使用しました。

- 単体テスト **621 件**、ローカル HTTP / Gateway モック **31 件**、Interop smoke が成功。
- 専用環境の実 Bot で主要 REST / Gateway 操作、両サーバーの添付ファイルとWebhook操作、Bot 間連携、監査ログ、PCM 音声の送受信を確認。
- Core / Socket の NativeAOT smoke は publish と実行が成功。Socket プロファイルには **316 件**のトリミング・動的コード警告が残り、SDK 全体の NativeAOT 対応は未完了。
- 値・内部アクセサー・Socket/Commands設定変換のNativeAOT Interopチェックを追加し、publish・実行成功。限定プロファイルに解析警告 **7 件**が残る。
- Core全コードのAOT/trim/single-file解析と、全Coreを保持したNativeAOTコンパイル・値操作に成功。いずれも解析警告0。

音声接続では LiveKit の `dotnet` SDK 名と `_data_track` 補助チャネルに関するログが残ります。全 API、長時間運用、全再接続条件、E2EE、Opus、Interactions の実用互換性を保証するものではありません。型変換も全 Discord.NET 型を網羅していません。

## 移植元

基準は [Discord.NET 3.20.2](https://github.com/discord-net/Discord.Net/tree/3.20.2) です。移植元の変更履歴は [同タグの CHANGELOG](https://github.com/discord-net/Discord.Net/blob/3.20.2/CHANGELOG.md) を参照してください。移植元の過去リリースを FluxerSharp の履歴として扱いません。著作権表示と MIT ライセンスは [LICENSE](LICENSE) に保持しています。
