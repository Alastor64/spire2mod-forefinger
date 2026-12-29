using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Forefinger.Cards;

// “独一”判定工具。
// 按 keywords.md 的定义：两张牌“完全相同”需要比较升级状态、附魔、
// 当前费用、具体内容（含任何临时修改）以及类（代码中）。
internal static class CardIdentity
{
    // 仅在同步计算金光时让费用钩子看到离手后的顺序，不改动实际手牌。
    [field: ThreadStatic]
    internal static CardModel? PreviewedPlay { get; private set; }

    // 魔怔只覆盖手牌条件和金光，不改变卡组独一和实际重复牌判定。
    private static bool HasObsession(Player? player) => player?.Creature?.HasPower<Powers.ForefingerObsession>() == true;

    public static bool IsHandSingleton(Player player) =>
        player.PlayerCombatState?.Hand is not { } hand || HasObsession(player) || IsSingleton([hand]);

    // 发光预判：只排除即将进入运行区的这一张，保留其他同名牌。
    public static bool IsHandSingletonExcluding(CardModel self) =>
        HasObsession(self.Owner) || PreviewSingleton(self, handOnly: true);

    // 进入运行区的牌仍计入卡组，但不再占据手牌位置。
    public static bool IsDeckSingletonAfterPlaying(CardModel self) => PreviewSingleton(self, handOnly: false);

    private static bool PreviewSingleton(CardModel self, bool handOnly)
    {
        if (self.Owner?.PlayerCombatState is not { } state)
        {
            return true;
        }

        var previous = PreviewedPlay;
        try
        {
            PreviewedPlay = self;
            return handOnly ? IsSingleton([state.Hand], self) : IsDeckSingleton(self.Owner);
        }
        finally
        {
            PreviewedPlay = previous;
        }
    }

    // 卡组独一和「苦行之刃」的伤害都计入运行区，不计消耗堆。
    public static bool IsDeckSingleton(Player player) =>
        player.PlayerCombatState is not { } state ||
        IsSingleton([state.DrawPile, state.Hand, state.PlayPile, state.DiscardPile]);

    public static int GetDeckCount(Player? player) =>
        player?.PlayerCombatState is { } state
            ? state.DrawPile.Cards.Count + state.Hand.Cards.Count +
              state.PlayPile.Cards.Count + state.DiscardPile.Cards.Count
            : 0;

    // 直接比较各堆的卡牌，避免每次发光判定都复制手牌或拼出完整卡组。
    private static bool IsSingleton(ReadOnlySpan<CardPile> piles, CardModel? excluded = null)
    {
        for (int p = 0; p < piles.Length; p++)
        {
            var cards = piles[p].Cards;
            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                if (!ReferenceEquals(card, excluded) && HasLaterMatch(card, piles[p..], i + 1, excluded))
                {
                    return false;
                }
            }
        }

        return true;
    }

    // 本堆从下一张开始比较，后面的牌堆从头比较，每对牌最多检查一次。
    private static bool HasLaterMatch(CardModel card, ReadOnlySpan<CardPile> piles, int start, CardModel? excluded)
    {
        foreach (var pile in piles)
        {
            var cards = pile.Cards;
            for (int i = start; i < cards.Count; i++)
            {
                if (!ReferenceEquals(cards[i], excluded) && AreIdentical(card, cards[i]))
                {
                    return true;
                }
            }
            start = 0;
        }

        return false;
    }

    public static bool AreIdentical(CardModel a, CardModel b)
    {
        if (ReferenceEquals(a, b))
        {
            return true;
        }

        // 类（代码中）
        if (a.GetType() != b.GetType())
        {
            return false;
        }

        // 升级状态
        if (a.IsUpgraded != b.IsUpgraded)
        {
            return false;
        }

        // 附魔（类型 + 数量）
        if (!SameEnchantment(a.Enchantment, b.Enchantment))
        {
            return false;
        }

        // 具体内容（含任何临时修改内容）
        if (a is ForefingerSlashTimes left && b is ForefingerSlashTimes right && left.Remaining != right.Remaining)
        {
            return false;
        }

        return SameDynamicVars(a.DynamicVars, b.DynamicVars) && SameCost(a, b);
    }

    // X 费按费用类型比较，不把剩余能量当成固定费用。指令期限按锁定费用比较。
    private static bool SameCost(CardModel a, CardModel b)
    {
        if (a.EnergyCost.CostsX != b.EnergyCost.CostsX || a.HasStarCostX != b.HasStarCostX)
        {
            return false;
        }

        return (a.EnergyCost.CostsX || EnergyCost(a) == EnergyCost(b)) &&
               (a.HasStarCostX || StarCost(a) == StarCost(b));

        static int EnergyCost(CardModel card) => card is ForefingerDeadlineCard
            ? card.EnergyCost.Canonical
            : card.EnergyCost.GetWithModifiers(CostModifiers.All);

        static int StarCost(CardModel card)
        {
            int cost = card.CurrentStarCost;
            return cost < 0 ? cost : card.GetStarCostWithModifiers();
        }
    }

    private static bool SameEnchantment(EnchantmentModel? a, EnchantmentModel? b)
    {
        if (a is null || b is null)
        {
            return a is null && b is null;
        }

        return a.GetType() == b.GetType() && a.Amount == b.Amount;
    }

    private static bool SameDynamicVars(DynamicVarSet a, DynamicVarSet b)
    {
        if (a.Count != b.Count)
        {
            return false;
        }

        foreach (var va in a.Values)
        {
            if (!b.TryGetValue(va.Name, out var vb))
            {
                return false;
            }

            if (va.BaseValue != vb.BaseValue || va.EnchantedValue != vb.EnchantedValue)
            {
                return false;
            }
        }

        return true;
    }
}
