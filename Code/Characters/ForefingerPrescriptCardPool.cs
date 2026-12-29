using Forefinger.Cards;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Characters;

// 指令池：与角色池、奖励池分开的卡牌池，卡牌总览中暂用无色图标。
// 必须注册为共享卡池，否则卡牌池解析（CardModel.Pool）会落到测试用的 MockCardPool
// 并在生成卡牌节点时抛异常，导致「下回合执行」无法把指令牌加入手牌。
[RegisterSharedCardPool]
public sealed class ForefingerPrescriptCardPool : TypeListCardPoolModel
{
    public override string Title => "指令";
    public override string EnergyColorName => "colorless";

    public override Color DeckEntryCardColor => ForefingerCharacter.ThemeColor;
    public override Color EnergyOutlineColor => new(0.20f, 0.08f, 0.05f);

    public override bool IsColorless => true;

    // 巡视和指令所料都在结算时判定一次。第一张新牌入手后不再重判。
    internal static async Task AddForHandSingleton<T>(Player owner, int count, string rngKey)
        where T : ForefingerDeadlineCard
    {
        if (!CardIdentity.IsHandSingleton(owner))
        {
            await AddRandomToHand(owner, count, rngKey, CardRarity.Common);
            return;
        }

        if (owner.Creature.CombatState is { } combat)
        {
            var cards = Enumerable.Range(0, count).Select(_ => combat.CreateCard<T>(owner));
            await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, owner, CardPilePosition.Random);
        }
    }

    internal static async Task AddRandomToHand(
        Player owner, int count, string rngKey, CardRarity? rarity = null)
    {
        if (count <= 0)
        {
            return;
        }

        if (ModelDb.AllCardPools.OfType<ForefingerPrescriptCardPool>().FirstOrDefault() is not { } pool)
        {
            Entry.Logger.Error($"{rngKey}：找不到指令池，跳过生成指令。");
            return;
        }

        var candidates = pool.AllCards.Where(card => rarity is null || card.Rarity == rarity).ToList();
        if (candidates.Count == 0)
        {
            return;
        }

        // 各张来源牌使用独立的玩家随机序列，原版工厂逐张等概率抽取，允许重复。
        var rng = RitsuLibFramework.GetModPlayerRng(owner, Entry.ModId, rngKey);
        var generated = CardFactory.GetForCombat(owner, candidates, count, rng);
        await CardPileCmd.AddGeneratedCardsToCombat(generated, PileType.Hand, owner, CardPilePosition.Random);
    }
}
