# Discord.NETからFluxerFrameworkへの変換

`FluxerFramework.Interop`は`using FluxerFramework.Interop;`で`ToFluxer()`を提供します。公式の`Discord.Net.Core`、`Rest`、`WebSocket`、`Commands`、`Interactions`、`Webhook`、`Dave`の**7依存をすべて正確な`[3.20.2]`**へ固定し、対応するFluxerFrameworkの7コンポーネントを参照します。SDK自身のnamespaceは`FluxerFramework.*`です。`DiscordSocketClient`等の公開class名はソース互換のため保持しています。

```csharp
using FluxerFramework.Interop;

Discord.EmbedBuilder original = GetEmbedFromExternalLibrary();
FluxerFramework.EmbedBuilder converted = original.ToFluxer();
```

2026年11月10日の宣言検査では、基準の公開1048型に対応型があり、static41型を除く1007型すべてに対応型を返す正確な`ToFluxer`宣言があります。1059 overloadには、値コピー、部品mapping、live context、独立した対応物へのbinding、元transportのadapter、target動作のbindingが含まれます。すべてを引数なしで変換したり、稼働中の状態を自動複製したりするAPIではありません。分類と必須条件はリポジトリの`docs/COMPATIBILITY.md`を参照してください。

## 独立した値と設定

公開enum127型、属性81型、権限、絵文字、Embed、component、poll、activity、編集設定、REST/Socketのdata・options・choicesを型付きで扱います。mutableな配列・リスト・辞書・builderはコピーし、具体型、nullable値、未指定、指定済みnull、nullと空コレクションを区別します。循環した構造や、保持できない独自派生状態は拒否するか専用マッパーを要求します。

`Optional<T>.ToFluxer(convert)`は指定済みの場合だけmapperを呼びます。enum、履歴ID、URL、権限bitは基本的に値を保持します。`GuildPermissions.All`の`ulong.MaxValue`はFluxerで定義されたAll maskへ変換します。liveリソースのIDは別途対応表で解決します。数値や定義をコピーできても、対応するserver機能が提供されるとは限りません。

パース済みの独自object値、外部のType、reader/converter、callback、役職ID等は専用mappingへ分離しています。型が一致するだけで任意のmutable値を共有しません。interfaceの公開値だけをprojectionするAPIには`FluxerInterfaceProjection.DeclaredValues`を指定します。これは未知の実装が持つ追加状態をコピーする宣言ではありません。

`DiscordRestConfig`、`DiscordSocketConfig`、Commands/Interactionsのconfigは公開設定をコピーします。標準Providerの`Instance`に対応するものはFluxer実装へ置き換え、変換中にはfactoryを実行しません。独自factoryやproxy設定は`FluxerClientConfigMapping`で個別に指定します。元Gatewayが指定されている場合も、target Gatewayまたはinstance discoveryを明示し、元URLを自動転用しません。

```csharp
var targetConfig = originalSocketConfig.ToFluxer(new FluxerClientConfigMapping
{
    InstanceOrigin = "https://fluxer.app"
});
```

組み込み`JsonLocalizationManager`は検索path・filename・Regex設定を独立させます。外部JSONファイルは選択したdirectoryから照会します。`ResxLocalizationManager`には`FluxerLocalizationResourceMapping.ResourceAssembly`を指定し、独立したResourceManager・localeを作ります。独自Localization providerをinterface adapterで使う場合は、元provider、BCL入力list、返却dictionaryと内部状態を共有します。独立させる場合は`mapLocalizationManager`を渡してください。

## 実在するFluxerリソースへの対応付け

entityはtarget clientと明示的なID対応で解決します。`FluxerEntityConversionContext`には基本の`IFluxerIdMapping`、追加リソース用の`IFluxerEntityIdentityMapping`、既に受信したtarget実体を渡せます。messageのIDは元channel、role・guild asset等は元guildをscopeにして対応付けます。

```csharp
var context = new FluxerEntityConversionContext(targetClient, idMapping,
    identities: additionalIdentities, knownEntities: receivedTargetEntities);
FluxerFramework.IMessage message = await originalMessage.ToFluxer(context);
```

変換後の具体型、ID、所属、所有client、親entityとの参照一致を検証します。未登録のID、対象なし、型違い、所属違い、所有者なしは`FluxerMappingException`等で拒否します。Socket型をREST取得結果で代用しません。追加の取得を行う経路にはrequestのキャンセルトークンを渡します。

incoming interactionの応答sessionはtarget側で受信済みの実体を明示登録します。元tokenを使ってtarget sessionを作りません。application、interaction種別、command、guild/channel/userと所有clientを検証します。interaction dataの独立snapshotと、応答できる実体への解決は別の操作です。

Commands/Interactionsのcontextも、検証済みのtarget message・interaction・clientから構成します。Socketではtarget Shardとclientの所有関係を確認し、REST応答sinkはtarget callbackを指定します。Commandsで受信messageがcacheにない場合は`mappedMessage`を指定できますが、IDと参照の検証は省略しません。

## 結果、属性とmetadataグラフ

標準Execute/Parse/Search/Precondition結果と例外では、保存されたエラー理由、元例外の参照、候補のscore、前提条件の構造を保持します。実行例外のcommand・context、結果中の独自値には個別mappingを渡します。`Source`、`HelpLink`、利用できるstack textをコピーし、例外`Data`内のBCLキー・値は元と同じ参照です。

`FluxerCommandGraph`と`FluxerInteractionGraph`はmodule・command・parameterと親子関係、共有metadataの同一性を保持します。Type、属性、precondition、reader/converter、initializer、callbackは各mappingで対応付けます。アプリケーションの実行コードは自動翻訳しません。

serviceの変換は保存済みの実configとregistryをコピーします。既存targetを使う場合は設定の一致を検証し、service生成overloadはコピーしたconfigでtargetを作ります。Interactionsは4 parser registryの具体型・generic登録を扱います。`Events`にはtargetの購読を明示し、`new FluxerCommandServiceEventBindings()`等の空bindingは購読を移さない選択です。元のevent handlerや捕捉状態を自動共有しません。`BindService`は標準コピー後の追加設定用です。

Modal builder・ModalInfoの11種類の部品、公開基底・interfaceはtarget serviceと親Modalへ結び付けて構造をコピーします。PropertyInfo、initializer、converter、属性、default値、選択IDは専用mappingです。service変換は実際に使われるmodal cacheへ対応metadataを登録します。

module・type converter・autocomplete・initializer等の動作bindingは、各実行操作やtarget moduleを明示する契約です。22型がこの分類で、外部assembly内の実装をFluxer用に書き換えるものではありません。

## 監査ログとcache

REST/Socketの標準監査データ各59型、関連InfoのREST15型・Socket14型とentry/interfaceを型付きで扱います。監査ログ群は153の変換宣言です。履歴のID、権限bit、nullable値を保持し、live参照を明示mappingへ分離します。MessageDeleteの投稿者IDをmessage IDとして扱いません。

Socket監査cacheとAutoMod action snapshotはtargetのcache値・ID・downloaderを指定します。元downloaderを呼ばず、targetからダウンロードした値も対応IDを検証します。独自監査データや未知の派生は専用の`CustomData`等が必要です。公開marker`IAuditLogInfoModel`は読取可能な状態を持たず、公開標準実装もないため、アプリケーションの独自実装には明示mapperが必要です。この1型は自動コピー実装と区別しています。

汎用`Cacheable.ToFluxer(convert, mapId)`は、元wrapperの遅延ダウンロードを呼んでから値を変換する契約です。独立したFluxerのdownloaderへ切り替わる操作ではありません。元の遅延取得を意図して使う場合に選択してください。

## 接続済みclientとnativeのbinding

client、音声grant・pipeline、DAVE handleの29型は、独立して設定・初期化したtargetを指定します。bindingは対応物の選択で、元の認証token、cache、event購読、接続session、音声queue・sequence counter、codec/cipher状態をコピーしません。

```csharp
var binding = new FluxerClientBinding(originalClient, targetClient, idMapping);
var selectedClient = await originalClient.ToFluxer(binding);
```

標準clientの具体型と選択した元client、認証済みの場合の対応accountを検証します。Socket clientのREST facadeも対応するtarget facadeへ解決します。Webhookには`FluxerWebhookClientBinding`で独立認証済みtargetとWebhook ID対応を渡します。音声grantはtarget側で独立して取得したgrantと、そのguild/clientを指定します。

具体的な音声pipelineは`FluxerAudioPipelineBinding`、DAVE native handleは`FluxerDaveBindings`で独立した対応物を選びます。同じnative pointerを持つowning wrapperの共有は拒否します。ratchetがあるencryptor/decryptorは明示対応したtarget ratchetを使う必要があります。

`DaveAllocatedSpan<T>`の値変換は独立した確保領域へコピーし、作成したallocatorで解放します。target spanのstructコピーはrelease ownerを共有するため、複数回のDisposeによる二重解放を避けます。DAVE統計はそれぞれ7個のcounterをコピーし、統計変換だけでnative libraryを読み込みません。暗号session自体を複製するAPIではありません。

## 元transportのadapterと所有権

REST/WebSocket/UDP/音声のadapterは`useOriginalTransport: true`を明示した場合だけ、元の通信へ委譲します。Fluxerの接続を新規確立する操作ではありません。10型がこの分類です。通常の`leaveOpen: true`は元client・streamを開いたままにし、`false`はadapterの破棄時に元のものも閉じます。変換後providerが新しく生成したproductはadapterが所有します。

REST adapterはresponseのstream所有権を返却先へ渡し、headerをコピーします。upload streamは借用し、multipartのfilename/content typeを持つ独自backendには値ごとのmappingを要求します。組み込みREST backendでは設定済みHttpClientを借用し、targetのmultipart encoderを使います。元clientとadapterの同時利用は利用側で調整してください。

音声client adapterは入力streamのwrapper同一性を保ち、StreamDestroyedで不要なwrapperを解放します。借用した元入力streamは閉じません。音声clientが新規生成した出力streamは返されたwrapperが所有します。eventをawaitし、adapter破棄時に元clientへの購読を解除します。具体的なpipelineへのbindingと、元接続に対するIO adapterは別の選択です。

画像・添付・`RestResponse`を独立値として変換するoverloadは、seek可能なstreamをメモリーへコピーし、元のpositionを復元します。非seek stream等には独立streamを返すfactoryを指定します。生成したupload・response streamは呼出側が破棄します。

## requestとcompletionの移譲

`RequestOptions.ToFluxer()`は公開設定とrate-limit callbackをコピーし、元queueの内部bucket状態を移しません。引数なしの`IRequest.ToFluxer()`はtimeoutとoptionsのsnapshotです。

具体的なREST/JSON/multipart/WebSocket requestには`FluxerQueuedRequestMapping`を使います。target transport、endpoint、JSON/WebSocket payload、必要なmultipart値を個別に対応付け、absolute deadline、header、cancel token等を保持します。opaqueなfile値にはkeyに対応する`FluxerMultipartValue`を渡せます。upload streamは借用です。

このoverloadは`TransferCompletion = true`を明示し、同じBCL `TaskCompletionSource<Stream>`の完了責任をtarget requestへ渡します。**元requestを元queueから外し、その後に元requestをenqueue・実行しない状態で変換してください。** payloadを書き換えても元requestが自動的に停止することはありません。

## 宣言検査、実行検証とserver機能

宣言の充足は次で検査できます。

```powershell
dotnet run --project tools/FluxerFramework.CompatibilityAudit/FluxerFramework.CompatibilityAudit.csproj -c Release -- --require-targets --require-enums --require-attributes --require-converters
```

static型を除く全型について、正確なreceiverと期待するtarget戻り値を要求します。独立した対応物へのbinding・target動作・アプリ側変換契約は専用分類で記録します。任意のsourceから任意のtargetを返すgeneric mapperや、継承元の署名だけでは合格しません。各入力状態の変換、外部library、実通信の同等性は別途検証が必要です。

実行検証の最新結果はリポジトリの`docs/VALIDATION.md`を参照してください。閉じたschemaのSystem.Text.Json source generationを利用する経路と、従来のrich payload処理が共存します。Interop・SDK全体・任意providerのNativeAOT互換性を宣言検査で認証していません。

外部assemblyのDiscord型はCLR上でFluxer型と異なります。`ToFluxer`は外部メソッド署名・実装コード・通信先を変更せず、Discord型を要求する外部APIには別途逆方向adapter等が必要です。2026年11月10日に確認した[Fluxer公式案内](https://fluxer.com/help/slash-commands)では、Botのslash command・button・modal等は未提供です。定義やmetadataを変換しても、server機能は追加されません。
