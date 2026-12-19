---
uid: Guides.Polls
title: "投票の作成と結果の取得"
---

# 投票の作成と結果の取得

Fluxerの[投票API](https://docs.fluxer.com/http-api/polls/)では、ギルドの `POLLS` フラグは廃止されました。`guild.Features.HasPolls` は旧フラグの有無を返すため、送信可否の判定には使いません。ギルド内での作成には `SendMessages` と `SendPolls` の権限が必要です。Botは自分で作成した投票を締め切れます。Bot自身は投票できません。

## 匿名投票を送る

次の例はサーバーの `IMessageChannel` に24時間の投票を作成します。選択肢は1～10件、期間は1～768時間です。質問と各選択肢にはテキストが必要です。上限はインスタンスの設定で変わります。旧環境で `POLLS_UNAVAILABLE` が返されたときだけ、この例では null を返します。

```csharp
using FluxerFramework;
using FluxerFramework.Net;

static async Task<IUserMessage?> StartPollAsync(IMessageChannel channel)
{
    try
    {
        return await channel.SendMessageAsync(poll: new PollProperties
        {
            Question = new() { Text = "次回の時間は？" },
            Answers = [new() { Text = "昼" }, new() { Text = "夜" }],
            Duration = 24,
            AnonymousVoting = true,
            ResultsVisibility = PollResultsVisibility.AfterEnd
        });
    }
    catch (HttpException ex) when (ex.FluxerCode == "POLLS_UNAVAILABLE")
    {
        return null;
    }
}
```

匿名投票では作成時のチャンネル設定が `Poll.ModeratorsSeeVotes` に保存されます。これが有効で権限を持つ管理者は投票者を確認できる場合があります。1対1のDMでは匿名投票を作成できません。

## 結果とイベントを読む

- `message.Poll?.Results` の `TotalVotes` は選択された票の合計です。複数選択が許されていれば人数を上回る場合があります。`HasAnswerCounts` が false のとき、内訳は非公開です。公開時も0票の選択肢は省略されます。
- `await message.GetPollAnswerVotersAsync(answerId, limit: 200).FlattenAsync()` は1ページ最大100人ずつ取得します。集計の公開条件や匿名設定によっては403が返ります。
- [Gatewayの投票イベント](https://docs.fluxer.com/gateway/events/)を `PollVoteChanged` で受け取れます。複数票の通知は1票ごとに届き、非公開のIDは null になります。`PollVoteAdded` と `PollVoteRemoved` は投票者と回答の両方が判明した場合に発火します。両方の形式を購読するときは重複集計に注意してください。
- Botが送った投票は `await message.EndPollAsync(null)` で締め切れます。集計の確定には時間がかかるため、更新通知やRESTの再取得で `IsFinalized` を確認します。結果通知は `MessageType.PollResult` です。`Reference.MessageId` が元の投票を示し、`EmbedType.PollResult` のフィールドに合計票などが入ります。

## 公開のリアクションで集計する

投票APIを使えない環境で、回答者の公開に同意を得られる場合に使える例です。匿名投票から自動で切り替えないでください。

通常のメッセージとリアクションを使い、Bot側で投票を管理することはできます。次は選択肢を提示する例です。

```csharp
using FluxerFramework;

// channelはIMessageChannelです。
var ballot = await channel.SendMessageAsync("次回の時間は？\n1️⃣ 昼\n2️⃣ 夜");
await ballot.AddReactionAsync(new Emoji("1️⃣"));
await ballot.AddReactionAsync(new Emoji("2️⃣"));
```

このコードはネイティブ投票を作成しません。締切、投票資格、単一／複数選択、変更の可否、再起動後の復元はBot側で実装します。Botが付けたリアクションを利用者の票に数えないようにしてください。

投票者を取得するときは、選択肢ごとに`GetReactionUsersAsync`でユーザーを列挙します。リアクション数だけでは、複数選択やBotの票を除外した集計はできません。締切時には取得中の追加・削除も考慮し、集計方法を利用者へ示します。

FluxerにはDiscordのGateway intentsはないため、投票用intentsの設定を案内しません。リアクションは公開される入力なので、秘密投票として扱わないでください。
