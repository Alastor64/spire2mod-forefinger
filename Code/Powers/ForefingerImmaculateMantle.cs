using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerImmaculateMantle : ForefingerHandEntryPower<int>
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/immaculate_mantle.res";
    public override string CustomBigIconPath => CustomIconPath;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => GetTips();

    internal static IEnumerable<IHoverTip> GetTips() =>
        [HoverTipFactory.FromKeyword(CardKeyword.Exhaust), HoverTipFactory.FromPower<PlatingPower>()];

    protected override int? Capture(CardModel card, PlayerCombatState state) =>
        card.Type == CardType.Status &&
        state.Hand.Cards.Any(other => !ReferenceEquals(other, card) && other.Id == card.Id)
            ? Amount : null;

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (!TryTakeTrigger(card, out int stacks) || card.Pile?.Type != PileType.Hand || card.Owner.Creature != Owner)
        {
            return;
        }

        var context = new BlockingPlayerChoiceContext();
        if (await CardCmd.Exhaust(context, card) is { success: true })
        {
            Flash();
            await PowerCmd.Apply<PlatingPower>(context, Owner, stacks, Owner, null);
        }
    }
}
