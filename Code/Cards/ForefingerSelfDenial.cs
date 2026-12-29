using Forefinger.Characters;
using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerSelfDenial : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust, ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.PrescriptId)];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<Powers.ForefingerSelfDenial>(1)];

    public ForefingerSelfDenial()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        await PowerCmd.Apply<Powers.ForefingerSelfDenial>(
            choiceContext, creature, DynamicVars[nameof(ForefingerSelfDenial)].BaseValue, creature, this);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
