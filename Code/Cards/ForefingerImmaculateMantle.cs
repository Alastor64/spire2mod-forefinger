using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using MantlePower = Forefinger.Powers.ForefingerImmaculateMantle;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerImmaculateMantle : ModCardTemplate
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<MantlePower>(1m)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => MantlePower.GetTips();

    public ForefingerImmaculateMantle()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        await PowerCmd.Apply<MantlePower>(
            choiceContext, creature, DynamicVars[nameof(ForefingerImmaculateMantle)].BaseValue, creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
