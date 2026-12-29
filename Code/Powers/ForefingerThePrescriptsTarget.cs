using Forefinger.Cards;
using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerThePrescriptsTarget : ModPowerTemplate
{
    private const int PercentPerHit = 5;
    private int _hits;

    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/the_prescripts_target.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override IEnumerable<string> RegisteredKeywordIds => [ForefingerKeywords.ThePrescriptsTargetId];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("Change", "0")];

    // 标记本身只有一层。正负计数独立保存，归零或降至负数都不移除标记。
    private void SetHits(int hits)
    {
        _hits = Math.Max(-100 / PercentPerHit, hits);
        ((StringVar)DynamicVars["Change"]).StringValue = (_hits * PercentPerHit).ToString("+0;-0;0");
        InvokeDisplayAmountChanged();
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        target == Owner && props.IsPoweredAttack() ? 1m + _hits * PercentPerHit / 100m : 1m;

    // 逐段、逐目标结算。即使命中被完全格挡或击杀了其他敌人，也计入本次攻击。
    public override Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (target.Side == CombatSide.Enemy && props.IsPoweredAttack())
        {
            SetHits(_hits + (target == Owner ? 1 : -1));
        }
        return Task.CompletedTask;
    }

    public override Task AfterSideTurnEndLate(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        SetHits(0);
        return Task.CompletedTask;
    }

    // 从已经在场的标记拦截对任一敌人的重复施加，包含来自遗物的施加。
    public override async Task BeforePowerAmountChanged(
        PowerModel power, decimal amount, Creature target, Creature? applier, CardModel? cardSource)
    {
        if (power is ForefingerThePrescriptsTarget && amount > 0 &&
            (applier?.Player ?? cardSource?.Owner) is { } player && player.Creature.CombatState is { } combat)
        {
            var penalty = combat.CreateCard<ForefingerExecuteFingercut>(player);
            await CardPileCmd.AddGeneratedCardToCombat(penalty, PileType.Hand, player);
        }
    }

    public override bool TryModifyPowerAmountReceived(
        PowerModel canonicalPower, Creature target, decimal amount, Creature? applier, out decimal modifiedAmount)
    {
        bool block = canonicalPower is ForefingerThePrescriptsTarget && amount > 0;
        modifiedAmount = block ? 0 : amount;
        return block;
    }
}
