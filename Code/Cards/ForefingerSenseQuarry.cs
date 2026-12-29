using Forefinger.Characters;
using Forefinger.Keywords;
using Forefinger.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerSenseQuarry()
    : ModCardTemplate(1, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy, true)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.HandSingletonId),
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.ThePrescriptsTargetId),
    ];

    protected override bool ShouldGlowGoldInternal => CardIdentity.IsHandSingletonExcluding(this);
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<ForefingerExecuteFingercut>()];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6, ValueProp.Move), new PowerVar<StrengthPower>(0)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 减力量、攻击和标记必须共用同一次随机选择。
        if (CombatState?.HittableEnemies is not { Count: > 0 } enemies ||
            Owner.RunState.Rng.CombatTargets.NextItem(enemies) is not { } target)
        {
            return;
        }

        if (IsUpgraded)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, target,
                -DynamicVars[nameof(StrengthPower)].BaseValue, Owner.Creature, this);
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        if (target.IsAlive && CardIdentity.IsHandSingleton(Owner))
        {
            await PowerCmd.Apply<ForefingerThePrescriptsTarget>(choiceContext, target, 1, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars[nameof(StrengthPower)].UpgradeValueBy(2);
}
