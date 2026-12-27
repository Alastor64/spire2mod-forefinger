using Forefinger.Characters;
using Forefinger.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerOminousPower : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(3)];

    public ForefingerOminousPower()
        : base(0, CardType.Skill, CardRarity.Ancient, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        int energy = DynamicVars.Energy.IntValue;
        await PlayerCmd.GainEnergy(energy, Owner);
        await PowerCmd.Apply<ForefingerLoseEnergyNextTurn>(choiceContext, creature, energy, creature, this);

        // 即使人工制品挡下扣能量，仍由原版梦魇独立记录本次打出的牌。
        var nightmare = await PowerCmd.Apply<NightmarePower>(choiceContext, creature, 1, creature, this);
        nightmare?.SetSelectedCard(this);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
