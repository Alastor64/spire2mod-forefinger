using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerFate : ModCardTemplate
{
    // 伤害、弃牌及其引发的抽牌可能再次改变手牌。每名玩家只由最外层循环结算。
    private static readonly HashSet<CardPile> ResolvingHands = [];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(7), new DamageVar(12, ValueProp.Move)];

    public ForefingerFate()
        : base(-1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies, true)
    {
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Owner != Owner || Pile is not { Type: PileType.Hand } hand ||
            (oldPileType != PileType.Hand && card.Pile != hand) ||
            hand.Cards.Count <= DynamicVars.Cards.IntValue || CombatState is not { } combat ||
            !ResolvingHands.Add(hand))
        {
            return;
        }

        try
        {
            var context = new BlockingPlayerChoiceContext();
            // 每次重新从左找第一张达标的牌，允许普通版与升级版交错。
            while (Owner.Creature.IsAlive && hand.Cards.OfType<ForefingerFate>()
                .FirstOrDefault(f => hand.Cards.Count > f.DynamicVars.Cards.IntValue) is { } fate)
            {
                await DamageCmd.Attack(fate.DynamicVars.Damage.BaseValue)
                    .FromCard(fate, null)
                    .TargetingAllOpponents(combat)
                    .Execute(context);

                // 直接弃牌，不经过可打出判定或打出后的去向修改，保留弃牌联动。
                if (fate.Pile == hand)
                {
                    await CardCmd.Discard(context, fate);
                    if (fate.Pile == hand) // 战斗结束时原版会跳过弃牌。
                    {
                        break;
                    }
                }
            }
        }
        finally
        {
            ResolvingHands.Remove(hand);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(-1);
}
