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
public sealed class ForefingerOracle : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.PrescriptId)];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<Powers.ForefingerOracle>(2)];

    public ForefingerOracle()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        if (IsUpgraded)
        {
            await ForefingerPrescriptCardPool.AddRandomToHand(Owner, 1, nameof(ForefingerOracle), CardRarity.Rare);
        }
        await PowerCmd.Apply<Powers.ForefingerOracle>(
            choiceContext, creature, DynamicVars[nameof(ForefingerOracle)].BaseValue, creature, this);
    }
}
