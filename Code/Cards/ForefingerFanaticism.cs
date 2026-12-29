using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerFanaticism : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<DoubleDamagePower>(), HoverTipFactory.FromPower<StrengthPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<Powers.ForefingerFanaticism>(4)];

    public ForefingerFanaticism()
        : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        await PowerCmd.Apply<DoubleDamagePower>(choiceContext, creature, 1, creature, this);
        await PowerCmd.Apply<Powers.ForefingerFanaticism>(
            choiceContext, creature, DynamicVars[nameof(ForefingerFanaticism)].BaseValue, creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(ForefingerFanaticism)].UpgradeValueBy(-2);
}
