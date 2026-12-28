using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Enchantments;
using Forefinger.Characters;
using Forefinger.Enchantments;
using Forefinger.Game;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

// 基础稀有度配合标签，涵盖各角色的打击、防御，排除双重打击等同标签牌。
[RegisterCard(typeof(ForefingerCardPool))]
[RegisterCharacterStarterCard(typeof(ForefingerCharacter), 1)]
public sealed class ForefingerSkimPrescript : ModCardTemplate
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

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

        CombatEnchantTracker.TryEnchantRandom<Sharp>(Owner, rng, CardType.Attack, 1, CardTag.Strike);
        CombatEnchantTracker.TryEnchantRandom<ForefingerSturdy>(Owner, rng, CardType.Skill, 1, CardTag.Defend);

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}
