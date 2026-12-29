using Forefinger.Characters;
using Forefinger.Keywords;
using Forefinger.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerSlayWhereThePrescriptLeads()
    : ModCardTemplate(0, CardType.Attack, CardRarity.Ancient, TargetType.AllEnemies, true)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.HandSingletonId),
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.RetributionId),
    ];

    protected override bool ShouldGlowGoldInternal => CardIdentity.IsHandSingletonExcluding(this);
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move), new RepeatVar(4),
        new PowerVar<StrengthPower>(1), new PowerVar<ForefingerRetribution>(4),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat || !CardIdentity.IsHandSingleton(Owner))
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(combat)
            .WithHitCount(DynamicVars.Repeat.IntValue)
            .Execute(choiceContext);

        foreach (var enemy in combat.HittableEnemies)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, enemy,
                -DynamicVars[nameof(StrengthPower)].BaseValue, Owner.Creature, this);
        }
        foreach (var enemy in combat.HittableEnemies)
        {
            await PowerCmd.Apply<ForefingerRetribution>(choiceContext, enemy,
                DynamicVars[nameof(ForefingerRetribution)].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(1);
        DynamicVars[nameof(StrengthPower)].UpgradeValueBy(1);
    }
}
