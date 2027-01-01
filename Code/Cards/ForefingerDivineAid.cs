using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerDivineAid : ModCardTemplate
{
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Retain)];

    public ForefingerDivineAid()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        await PowerCmd.Apply<RetainHandPower>(choiceContext, creature, 1, creature, this);
        await ApplyAid(1);
        if (IsUpgraded)
        {
            await ApplyAid(2);
        }

        async Task ApplyAid(int cardsPerBlock)
        {
            var aid = await PowerCmd.Apply<Powers.ForefingerDivineAid>(
                choiceContext, creature, cardsPerBlock, creature, this);
            if (aid is not null)
            {
                aid.Source = cardPlay;
            }
        }
    }
}
