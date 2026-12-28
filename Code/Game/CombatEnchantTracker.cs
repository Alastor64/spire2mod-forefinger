using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rooms;

namespace Forefinger.Game;

// 「指令预览」和「负隅顽抗」共用的临时附魔，战斗结束时统一清除。
internal static class CombatEnchantTracker
{
    private static readonly ConditionalWeakTable<ICombatState, List<CardModel>> TempEnchanted = new();

    public static bool TryEnchantRandom<T>(Player player, Rng rng, CardType type, int amount, CardTag? basicTag = null)
        where T : EnchantmentModel
    {
        if (player.PlayerCombatState is not { } piles || player.Creature.CombatState is not { } combat)
        {
            return false;
        }

        // 保持「指令预览」原有的选牌顺序，排除正在结算和已消耗的牌。
        var enchantment = ModelDb.Enchantment<T>();
        var candidates = piles.DrawPile.Cards.Concat(piles.DiscardPile.Cards).Concat(piles.Hand.Cards)
            .Where(card => card.Type == type && card.Enchantment is null &&
                (basicTag is null || (card.Rarity == CardRarity.Basic && card.Tags.Contains(basicTag.Value))) &&
                enchantment.CanEnchant(card))
            .ToList();
        if (candidates.Count == 0 || rng.NextItem(candidates) is not { } target
            || CardCmd.Enchant<T>(target, amount) is null)
        {
            return false;
        }

        TempEnchanted.GetOrCreateValue(combat).Add(target);
        return true;
    }

    public static void OnCombatEnded(CombatRoom room)
    {
        if (!TempEnchanted.TryGetValue(room.CombatState, out var cards))
        {
            return;
        }

        foreach (var card in cards)
        {
            if (card.Enchantment is not null)
            {
                CardCmd.ClearEnchantment(card);
            }
        }

        TempEnchanted.Remove(room.CombatState);
    }
}
