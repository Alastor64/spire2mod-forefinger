using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Forefinger.Cards;

// “独一”判定工具。
// 按 keywords.md 的定义：两张牌“完全相同”需要比较升级状态、附魔、
// 具体内容（含任何临时修改）以及类（代码中）。
internal static class CardIdentity
{
    public static bool IsHandSingleton(Player player) =>
        player.PlayerCombatState?.Hand is not { } hand || IsSingleton([hand]);

    // 发光预判：只排除即将进入运行区的这一张，保留其他同名牌。
    public static bool IsHandSingletonExcluding(CardModel self) =>
        self.Owner?.PlayerCombatState?.Hand is not { } hand || IsSingleton([hand], self);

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
        return SameDynamicVars(a.DynamicVars, b.DynamicVars);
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
