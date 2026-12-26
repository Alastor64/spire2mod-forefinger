using Forefinger.Characters;
using Forefinger.Game;
using Forefinger.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerRight : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Unplayable, CardKeyword.Ethereal];

    public ForefingerRight()
        : base(-1, CardType.Skill, CardRarity.Common, TargetType.Self, true)
    {
    }

    public override async Task AfterCardChangedPiles(
        CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        // 生成、回收和手中变化也算入手。满手时转入弃牌堆不算。
        if (ReferenceEquals(card, this) && Pile?.Type == PileType.Hand)
        {
            await PowerCmd.Apply<ForefingerDrawLessNextTurn>(
                new ThrowingPlayerChoiceContext(), Owner.Creature, 1, Owner.Creature, this);
        }
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.IsLastInSeries && cardPlay.Player == Owner &&
            RightHandPatch.TryTrigger(cardPlay.Card, this))
        {
            return DrawIfInHand(choiceContext);
        }
        return Task.CompletedTask;
    }

    internal Task DrawIfInHand(PlayerChoiceContext choiceContext) =>
        Pile?.Type == PileType.Hand && Owner.Creature.IsAlive
            ? CardPileCmd.Draw(choiceContext, 1, Owner)
            : Task.CompletedTask;

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
