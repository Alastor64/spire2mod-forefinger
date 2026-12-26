using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Forefinger.Characters;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerLeft : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Unplayable, CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    public ForefingerLeft()
        : base(-1, CardType.Skill, CardRarity.Uncommon, TargetType.Self, true)
    {
    }

    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (ReferenceEquals(card, this))
        {
            await Cmd.Wait(0.25f);
            await PlayerCmd.LoseEnergy(DynamicVars.Energy.IntValue, Owner);
        }
    }

    // 每次查询费用时重新找左邻，不在目标牌上写入减费，换位或离手后自然失效。
    public override bool TryModifyEnergyCostInCombat(
        CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (originalCost <= 0 || card.EnergyCost.CostsX || card is ForefingerDeadlineCard ||
            Owner?.PlayerCombatState?.Hand.Cards is not { } hand)
        {
            return false;
        }

        // 预判打出夹在两张牌中间的牌时，跳过即将离手的那一张。
        for (int i = 1; i < hand.Count; i++)
        {
            if (!ReferenceEquals(hand[i], this))
            {
                continue;
            }

            int neighbor = ReferenceEquals(hand[i - 1], CardIdentity.PreviewedPlay) ? i - 2 : i - 1;
            if (neighbor < 0 || !ReferenceEquals(hand[neighbor], card))
            {
                return false;
            }

            modifiedCost = Math.Max(0m, originalCost - 1m);
            return true;
        }
        return false;
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
