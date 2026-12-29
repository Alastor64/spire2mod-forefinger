using Forefinger.Characters;
using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerUndertakePrescript : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.PrescriptId)];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    public ForefingerUndertakePrescript()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self, true)
    {
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        ForefingerPrescriptCardPool.AddRandomToHand(
            Owner, DynamicVars.Cards.IntValue, nameof(ForefingerUndertakePrescript), CardRarity.Common);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
