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
public sealed class ForefingerNumbness : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.UnlockingId),
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.PrescriptId),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(4)];

    public ForefingerNumbness()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        await PowerCmd.Apply<Powers.ForefingerNumbness>(choiceContext, creature, 1, creature, this);
        await ForefingerPrescriptCardPool.AddRandomToHand(
            Owner, DynamicVars.Cards.IntValue, nameof(ForefingerNumbness), CardRarity.Common);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}
