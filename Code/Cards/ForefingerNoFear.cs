using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerNoFear : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate, CardKeyword.Retain];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(5), new EnergyVar(1)];

    public ForefingerNoFear()
        : base(0, CardType.Skill, CardRarity.Common, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.PlayerCombatState?.Hand.Cards.Count >= DynamicVars.Cards.IntValue)
        {
            await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
            EnergyCost.AddThisTurn(1);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(-1);
}
