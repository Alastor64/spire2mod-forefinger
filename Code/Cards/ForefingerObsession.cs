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
public sealed class ForefingerObsession : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.HandSingletonId),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<Powers.ForefingerObsession>(1m)];

    public ForefingerObsession()
        : base(0, CardType.Power, CardRarity.Rare, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        await PowerCmd.Apply<Powers.ForefingerObsession>(
            choiceContext, creature, DynamicVars[nameof(ForefingerObsession)].BaseValue, creature, this);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
