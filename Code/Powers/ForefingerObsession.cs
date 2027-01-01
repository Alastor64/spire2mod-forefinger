using Forefinger.Cards;
using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerObsession : ForefingerHandEntryPower<int>
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/obsession.res";
    public override string CustomBigIconPath => CustomIconPath;

    protected override IEnumerable<string> RegisteredKeywordIds => [ForefingerKeywords.HandSingletonId];

    // 只与新入手的牌比较。即使手里已有多张相同牌，也只结算一次伤害。
    protected override int? Capture(CardModel card, PlayerCombatState state) =>
        state.Hand.Cards.Any(other => !ReferenceEquals(other, card) && CardIdentity.AreIdentical(other, card))
            ? Amount : null;

    public override async Task AfterCardChangedPilesLate(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (TryTakeTrigger(card, out int damage) && Owner.IsAlive)
        {
            Flash();
            await CreatureCmd.Damage(new BlockingPlayerChoiceContext(), Owner, damage, ValueProp.Unpowered, Owner);
        }
    }
}
