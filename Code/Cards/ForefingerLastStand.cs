using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using LastStandPower = Forefinger.Powers.ForefingerLastStand;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerLastStand : ModCardTemplate
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Threshold", LastStandPower.BlockThreshold),
        new PowerVar<LastStandPower>(2m),
    ];

    private DynamicVar Stacks => DynamicVars[nameof(Powers.ForefingerLastStand)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => LastStandPower.GetTips(Stacks.IntValue);

    public ForefingerLastStand()
        : base(0, CardType.Power, CardRarity.Uncommon, TargetType.AnyPlayer, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target ?? Owner.Creature;
        await PowerCmd.Apply<LastStandPower>(choiceContext, target, Stacks.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => Stacks.UpgradeValueBy(1m);
}
