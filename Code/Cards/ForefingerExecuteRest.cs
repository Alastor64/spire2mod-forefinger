using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteRest()
    : ForefingerExecutionCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override int InitialDeadline => 0;
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. base.CanonicalVars, new HealVar(5)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);

    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(3);
}
