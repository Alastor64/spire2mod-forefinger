using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteRepair()
    : ForefingerExecutionCard(0, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override int InitialDeadline => 2;
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. base.CanonicalVars, new HealVar(9)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        cardPlay.Target is { Player: not null } ally && ally != Owner.Creature
            ? CreatureCmd.Heal(ally, DynamicVars.Heal.BaseValue)
            : Task.CompletedTask;

    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(3);
}
