using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteFeeteat()
    : ForefingerExecutionCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyPlayer)
{
    protected override int InitialDeadline => 4;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [.. base.CanonicalVars, new HpLossVar(1), new RepeatVar(8), new PowerVar<DexterityPower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (ResolveTargetPlayer(cardPlay.Target)?.Creature is not { } target)
        {
            return;
        }

        for (int hit = 0; hit < DynamicVars.Repeat.IntValue && target.IsAlive; hit++)
        {
            await CreatureCmd.Damage(choiceContext, target, DynamicVars.HpLoss.BaseValue,
                ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        }

        if (target.IsAlive)
        {
            await PowerCmd.Apply<DexterityPower>(choiceContext, target,
                -DynamicVars[nameof(DexterityPower)].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Repeat.UpgradeValueBy(2);
}
