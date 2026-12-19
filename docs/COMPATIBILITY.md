# Discord.NET 3.20.2との型対応

FluxerFrameworkは公式Discord.NET **3.20.2**を基準とし、SDKの名前空間・パッケージ・アセンブリを`FluxerFramework.*`へ変更しています。基準ソースのコミットは`be2c8de62d27e38c4e886c209eb1fd9fe4fca1f4`です。Core、Rest、WebSocket、Commands、Interactions、Webhook、Daveの7アセンブリと、同コミットに固定したWS4Net Providerを棚卸しします。C#の型名として参照できないコンパイラー生成コンテナーは対象外です。

2026年12月14日の宣言検査では、基準の公開型**1048個すべて**に対応するFluxer型が存在し、static型41個を除く**1007型すべて**に、正確な型またはそのジェネリック定義を受け取り、対応するFluxer型を返す`ToFluxer`宣言があります。宣言数は**1059**、公開enumは**127型**、属性は抽象基底・ジェネリック定義を含め**81型**です。継承元のoverloadだけを候補として数えた型と、変換宣言の欠落は0です。

この結果は、必要な値マッパー・ID対応・対象クライアント・動作bindingを指定できるAPIが揃ったことを示します。接続中の状態、暗号状態、外部コードの動作を自動コピーできるという意味ではありません。型数と変換方式を次のように区別します。

| 分類 | 型数 | 契約 |
| --- | ---: | --- |
| 型付きの値・動作変換 | 431 | 対応する型を返す宣言。全入力状態の動作検証数ではない |
| 部品マッパーを持つ変換 | 264 | 内部値、型、参照、callbackなどを個別に対応付ける。任意引数も含む |
| targetのlive contextを使う変換 | 250 | 実在する対象を、Fluxerクライアント・ID対応・所有関係から解決する |
| 独立した対応物へのbinding | 29 | 初期化済みの別クライアント、音声grant・pipeline、ネイティブハンドルを明示選択する |
| 元transportのadapter | 10 | `useOriginalTransport: true`が必要。元の通信を利用する |
| target側動作へのbinding | 22 | module、converter、initializer、callback等の実行動作を個別に指定する |
| アプリケーション独自の変換契約 | 1 | 状態を公開しない`IAuditLogInfoModel`の実装はアプリ側が変換する |
| static API | 41 | インスタンス変換の対象外 |

## 宣言検査と回帰検査

```powershell
dotnet run --project tools/FluxerFramework.CompatibilityAudit/FluxerFramework.CompatibilityAudit.csproj -c Release -- --require-targets --require-enums --require-attributes --require-converters --require-members
```

`--require-members`は基準の型が宣言するpublic・protectedのコンストラクター、メソッド、プロパティとイベントのアクセサー、フィールドを比較します。名前空間を変換し、引数の型・順序・名前・省略可否、戻り値、メソッドのジェネリック制約を照合しました。WS4Netは固定ソースの公開フィールドを比較します。9,670件が一致し、引数追加のみの差異と欠落はともに0件です。末尾に省略可能な引数を加えた場合も引数数の変更として検出します。

比較結果は`artifacts/compatibility/members.txt`、末尾の引数追加は`extended-members.txt`、その他の不足は`missing-members.txt`に出力します。既定値そのもの、定数値、すべてのオーバーロード解決、実行時の意味やサーバーの対応状況は別途確認が必要です。

`--require-converters`は全非static型について、正確なreceiverまたはジェネリック定義と期待する戻り値を要求します。継承候補や、任意のsourceから任意のtargetを返す汎用マッパーでは合格しません。独立した対応物へのbindingとアプリ側変換契約は合格対象に含まれ、専用分類と`contractKind`に記録されます。この検査は自動状態コピーや実行時の同等性の認証ではありません。

`artifacts/compatibility/types.json`に全型の移植元・移植先、overload、戻り値、必須引数、マッパー、context、binding種別を出力します。`report.md`には分類と宣言欠落を出力します。WS4Netの根拠ソースはSHA-256で固定し、Git履歴がないcheckoutでは埋め込み済みの同一ソースを使います。`--baseline-source=embedded`または`repository`で読み込み元を固定できます。

旧595宣言版のInterop DLLだけを隔離した監査実行環境へ差し替えた負検査では、不足**444型**を検出し、期待どおり終了コード3になりました。移植先・enum・属性の検査だけでは検出できない不足も、このgateで検出します。通常のビルド出力は変更していません。根拠は`artifacts/validation/audit-converters-final.json`と同名のログです。

## 元サンプルからの移行

基準コミットのGitオブジェクトがある環境では、`tools/pack.ps1` の後に `python tools/verify-source-migration.py` を実行できます。9プロジェクトを一時ディレクトリに取り出し、対象をnet10.0に、SDK参照をローカルのnupkgに変更します。C# 36ファイルではusing宣言53か所だけを置換し、全プロジェクトのコンパイルを確認しました。ソースツリーは上書きしません。

この検証で元サンプルは起動しません。コード内に直接書いたWebhook URLやスクリプトのimport文字列は移行先に合わせて設定してください。Bot用のインタラクションを含むサンプルもコンパイルのみを確認しています。

## 値、結果、属性と参照

標準の値・builder・設定では、対応する型、保存済みのnullable値、未指定と指定済みnull、nullと空コレクションを区別します。リスト、配列、辞書、添付の波形は独立したコピーを作ります。公開factoryで正規化される値には、基準バージョンの既知メンバーへ結び付く型付き`UnsafeAccessor`を使います。変換できない独自派生状態を黙って切り捨てず、対応する明示マッパーを要求するか拒否します。interfaceの宣言値だけを取り出すprojectionには`FluxerInterfaceProjection.DeclaredValues`を明示します。

CommandsとInteractionsの標準結果、例外、属性では、保存されたエラー理由、元例外の参照、候補のスコア、前提条件の構造を保持します。役職ID、外部の`Type`、実行callback、独自object値は個別に対応付けます。既知の不変BCL値以外を、型が一致するという理由だけで共有しません。DAVEの統計カウンターと確保済みspanの値はコピーできますが、暗号セッションの内容はコピーしません。

REST/Socket監査ログは標準データ各59型、関連InfoのREST15型・Socket14型、entryとinterfaceを含む**153宣言**で扱います。履歴上のID、権限ビット、nullable値を保持し、live参照は明示マッパーで置き換えます。SocketのcacheではtargetのID・cache・downloaderを指定し、ダウンロード後にもIDを検証します。MessageDeleteの投稿者IDをメッセージIDへ転用しません。`IAuditLogInfoModel`は読取可能な状態を持たない公開markerで、基準SDKに公開標準実装がありません。その独自実装の変換はアプリ側契約として区別し、自動コピー実装とは数えません。

## Entity、incoming interactionとcontext

`FluxerEntityConversionContext`はtarget client、明示的なID対応、必要な追加identity、受信済みtarget実体を保持します。REST/Socketのentityはtargetの実在対象へ解決し、標準の具体型、所有クライアント、ギルド・チャンネル・利用者の所属と参照関係を検証します。未登録のID、型違い、所属違い、所有者なしは拒否します。Socket型へREST取得結果を代用しません。

incoming interactionは、target側で受信済みのinteractionを明示登録して解決します。application、interaction種別、guild/channel/user、関連commandを検証し、元のtokenや応答sessionから新しいFluxer sessionを製造しません。REST/Socket interaction data、option、choiceは型付きsnapshotとしてコピーし、含まれるlive参照を個別に対応付けます。

Commands/Interactionsの実行contextは、検証済みtarget message・interaction・clientから構成します。Socket contextでは所有clientと移行後のShardも検証します。REST応答sinkにはtargetアプリケーションのcallbackを明示指定します。`SocketVoiceState`等の状態snapshotが保持するsession文字列は履歴値で、target接続を確立する資格情報ではありません。

## Command、InteractionとModalのグラフ

`FluxerCommandGraph`と`FluxerInteractionGraph`はmodule・command・parameter、親子関係、共有metadataの同一性を保持してtargetサービスのグラフを作ります。型、値、reader/converter、precondition、initializer、callbackは個別のmappingです。任意のグラフ全体を返すマッパーで構造コピーを代替しません。

サービス全体の変換は保存済みの実設定を読み取り、targetを構築するか既存targetの設定一致を検証します。readerとInteractionsの4 parser registryでは具体型・generic登録を扱います。targetイベント購読は`Events`で明示し、空のbindingは購読を移さない選択です。元の購読者や捕捉状態を自動共有しません。`BindService`は標準設定とregistryコピー後の追加処理用です。

Modal builderとModalInfoの11種類の部品および基底型は、targetサービス・親Modalを指定して構造をコピーします。PropertyInfo、型、initializer、converter、属性、default値、選択IDは個別に対応付けます。サービス変換は実際に使用されるmodal cacheにも対応するmetadataを登録します。

組み込みJSON Localizationは検索設定とRegexを独立させ、指定した外部ファイルを照会します。RESXはtarget resource assemblyを明示し、独立したResourceManagerとcultureを作ります。独自providerを共有adapterで利用する場合は、元providerの状態・入出力が共有される契約です。独立させる場合は専用provider mappingを指定します。

## 接続、transport、nativeの境界

クライアント、音声grant・pipeline、DAVEハンドルの29型は、独立して設定・初期化したtargetへのbindingです。元clientのtoken、購読者、cache、session、音声queue、暗号状態、native pointerの所有権を移植するものではありません。音声grantはtarget側で取得したものを使い、Webhook clientは対応するIDと独立したtarget認証を検証します。

元のREST/WebSocket/UDP/音声通信を使う10型のadapterは、`useOriginalTransport: true`で選びます。`leaveOpen`とproviderが生成したproductの破棄責任は[Interopの説明](../src/FluxerFramework.Interop/README.md)に記載しています。具体的な音声pipelineの型を保持するbindingと、元通信へのIO adapterは別の契約です。

外部アセンブリのメソッド署名・実行コード・通信先は`using`変更や`ToFluxer`で書き換えられません。外部APIがDiscord型を要求する場合は、そのAPIに対応する逆方向adapter等が必要です。2026年11月10日に確認した[Fluxer公式のSlash commands案内](https://fluxer.com/help/slash-commands)では、Botのslash command・button・modal等は未提供です。SDKの型やmetadataを変換してもserver機能は追加されません。

宣言検査はNativeAOT互換性を証明しません。閉じたschemaのSystem.Text.Json source generationを使用する経路と、Newtonsoft.Json等を必要とする従来の経路が存在し、SDK全体・任意の外部providerのNativeAOT動作は認証していません。実行検証の結果は[検証記録](VALIDATION.md)、APIの利用方法は[Interopの説明](../src/FluxerFramework.Interop/README.md)を参照してください。

## ステージでの互換性

[Fluxerのステージ](https://docs.fluxer.com/voice/)では、管理権限を持つBotも最初は聴衆です。発言権は `Speak` ビットでは決まりません。チャンネルの有効権限から通常音声用の `Speak`、`UseVAD`、`PrioritySpeaker`、`DeafenMembers` を除外し、`RequestToSpeak` と `ModerateStage` を扱います。一般ユーザーへの `MoveToSpeakerAsync` は招待になり、Botは直接話者になります。

`SocketStageChannel.Speakers` はキャッシュで観測できた話者の一覧です。招待中の人は含みません。聴衆全員が見える保証はないため、人数はサーバーから配信された `Counts`、特定のメンバーは `IGuild.GetUserAsync` で確認します。メインルームでの権限変更と、新しい接続許可が届く場合があります。内蔵クライアントでは `CanPublishAudio` を確認して送信用ストリームを作成します。外部クライアントでは `SocketVoiceServer.Room` と `Shard` で接続先を判定します。

[Gatewayの拒否通知](https://docs.fluxer.com/gateway/opcodes-and-close-codes/)にチャンネルIDがないため、初回の応答待ちはソケット単位で直列化しています。入場待ちの再試行中は別ギルドの参加処理を進められます。外部接続では送信時点で `ConnectAsync` が戻るため、拒否は `VoiceStateUpdateFailed` で受け取ります。

Gatewayの同一セッション再開では音声クライアントを維持します。切断中に `DisconnectAsync()` が呼ばれた場合は、同じセッションの再開時に退出を送信します。新しいREADYを受信した場合は古い音声接続を終了します。

LiveKitの再接続中に自分の退出が届いた場合も、Gatewayキャッシュとイベントにはその時点の状態を反映します。内蔵音声クライアントは同じ接続IDの復帰を最大15秒待ちます。明示的な退出は待機を取り消します。トラックが再購読される場合は `StreamDestroyed` と `StreamCreated` に従って読み取り元を切り替えてください。

`SocketVoiceServer.ToFluxer(FluxerSocketVoiceGrantBinding)` には、Fluxer側で独立して取得した接続許可が必要です。その許可に含まれる `Room` と `Shard` を保持します。元のサービスの認証情報は転用しません。
