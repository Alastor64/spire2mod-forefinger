using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteFeed()
    : ForefingerExecutionCard(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override int InitialDeadline => 0;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [.. base.CanonicalVars, new DamageVar(10, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat)
        {
            return;
        }

        var player = Owner.Creature;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(combat)
            .Execute(choiceContext);
        // 原版增加上限时已恢复等量生命。整次攻击只结算一次。
        await CreatureCmd.GainMaxHp(player, 1);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(5);
}
