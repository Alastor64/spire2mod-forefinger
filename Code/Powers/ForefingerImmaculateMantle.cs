using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerImmaculateMantle : ModPowerTemplate
{
    private HashSet<CardModel>? _pending;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => GetTips();

    internal static IEnumerable<IHoverTip> GetTips() =>
        [HoverTipFactory.FromKeyword(CardKeyword.Exhaust), HoverTipFactory.FromPower<PlatingPower>()];

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (Owner.Player?.PlayerCombatState?.Hand is { } hand)
        {
            hand.CardAdded += OnCardAdded;
        }
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.Player?.PlayerCombatState?.Hand is { } hand)
        {
            hand.CardAdded -= OnCardAdded;
        }
        _pending = null;
        return Task.CompletedTask;
    }

    // 批量加牌时，整批入手后才逐张触发 AfterCardChangedPiles。
    // 在每张牌实际入手时比较 ID，避免把同批后到的牌算作已有手牌。
    private void OnCardAdded(CardModel card)
    {
        if (card.Type == CardType.Status && card.Pile is { } hand &&
            hand.Cards.Any(other => !ReferenceEquals(other, card) && other.Id == card.Id))
        {
            (_pending ??= []).Add(card);
        }
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (_pending?.Remove(card) != true || card.Pile?.Type != PileType.Hand || card.Owner.Creature != Owner)
        {
            return;
        }

        var context = new BlockingPlayerChoiceContext();
        int stacks = Amount;
        if (await CardCmd.Exhaust(context, card) is { success: true })
        {
            Flash();
            await PowerCmd.Apply<PlatingPower>(context, Owner, stacks, Owner, null);
        }
    }
}
