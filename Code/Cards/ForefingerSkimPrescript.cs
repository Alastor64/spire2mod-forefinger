using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Enchantments;
using Forefinger.Characters;
using Forefinger.Enchantments;
using Forefinger.Game;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

// 指令预览：固有，打出后随机给卡组中一张未附魔的攻击牌附「锋利 1」、
// 一张未附魔的技能牌附「坚固 1」，然后消耗。升级后额外抽一张牌。
// 附魔仅在本场战斗内生效，战斗结束统一清除。
[RegisterCard(typeof(ForefingerCardPool))]
[RegisterCharacterStarterCard(typeof(ForefingerCharacter), 1)]
public sealed class ForefingerSkimPrescript : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Innate,
        CardKeyword.Exhaust,
    ];

    public ForefingerSkimPrescript()
        : base(0, CardType.Skill, CardRarity.Basic, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is null)
        {
            return;
        }

        var rng = RitsuLibFramework.GetModPlayerRng(Owner, Entry.ModId, nameof(ForefingerSkimPrescript));

        CombatEnchantTracker.TryEnchantRandom<Sharp>(Owner, rng, CardType.Attack, 1);
        CombatEnchantTracker.TryEnchantRandom<ForefingerSturdy>(Owner, rng, CardType.Skill, 1);

        if (IsUpgraded)
        {
            await CardPileCmd.Draw(choiceContext, 1, Owner);
        }
    }
}
