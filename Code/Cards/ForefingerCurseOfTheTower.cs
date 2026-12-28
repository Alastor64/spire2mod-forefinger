using Forefinger.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerCurseOfTheTower : ModCardTemplate
{
    private const int Penalty = 3;
    private int? _leftAtTurnEnd;

    public override bool GainsBlock => true;
    public override bool HasTurnEndInHandEffect => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(9),
        new CalculationExtraVar(Penalty),
        new ExtraDamageVar(Penalty),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier(PositionModifier),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(PositionModifier),
    ];

    public ForefingerCurseOfTheTower()
        : base(-1, CardType.Attack, CardRarity.Common, TargetType.RandomEnemy, true)
    {
    }

    private int CountLeft()
    {
        if (Pile is not { Type: PileType.Hand } hand)
        {
            return 0;
        }
        return hand.Cards.TakeWhile(card => card != this).Count();
    }

    // 预览和结算共用同一公式。仅将基础值截到零，之后仍可获得力量和敏捷加成。
    private static decimal PositionModifier(CardModel card, Creature? target)
    {
        var tower = (ForefingerCurseOfTheTower)card;
        int left = tower._leftAtTurnEnd ?? tower.CountLeft();
        return -Math.Min(left, tower.DynamicVars.CalculationBase.BaseValue / Penalty);
    }

    public override Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        // 与原版「悔恨」同一时点记录，避免左侧的虚无牌和回合结束牌先离手。
        if (side == CombatSide.Player && participants.Contains(Owner.Creature) && Pile?.Type == PileType.Hand)
        {
            _leftAtTurnEnd = CountLeft();
        }
        return Task.CompletedTask;
    }

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        try
        {
            // GainBlock 通过 CardPlay 取来源牌，传入来源才能让「灵巧」等附魔与预览一致。
            // 仅供本次效果使用，不调用打出流程，也不额外触发打出事件。
            var source = new CardPlay
            {
                Card = this,
                Player = Owner,
                Target = null,
                Resources = default,
                ResultPile = Keywords.Contains(CardKeyword.Ethereal) ? PileType.Exhaust : PileType.Discard,
                IsAutoPlay = true,
                PlayIndex = 0,
                PlayCount = 1,
            };
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(null),
                ValueProp.Move, source);
            if (CombatState is { } combat)
            {
                await DamageCmd.Attack(DynamicVars.CalculatedDamage)
                    .FromCard(this, source)
                    .TargetingRandomOpponents(combat)
                    .Execute(choiceContext);
            }
        }
        finally
        {
            _leftAtTurnEnd = null;
        }
    }

    protected override void OnUpgrade() => DynamicVars.CalculationBase.UpgradeValueBy(3);
}
