using MegaCrit.Sts2.Core.Entities.Cards;

namespace Forefinger.Cards;

// 带保留和消耗的执行指令。期限的倒计时和消耗奖励仍由基类处理。
public abstract class ForefingerExecutionCard(int energy, CardType type, CardRarity rarity, TargetType target)
    : ForefingerDeadlineCard(energy, type, rarity, target, true)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [.. base.CanonicalKeywords, CardKeyword.Retain, CardKeyword.Exhaust];
}
