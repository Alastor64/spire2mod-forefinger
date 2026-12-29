using Forefinger.Characters;
using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerPatrol : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.HandSingletonId),
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.PrescriptId),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<ForefingerExecuteExamine>()];
    protected override bool ShouldGlowGoldInternal => CardIdentity.IsHandSingletonExcluding(this);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    public ForefingerPatrol()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self, true)
    {
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        ForefingerPrescriptCardPool.AddForHandSingleton<ForefingerExecuteExamine>(
            Owner, DynamicVars.Cards.IntValue, nameof(ForefingerPatrol));

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}
