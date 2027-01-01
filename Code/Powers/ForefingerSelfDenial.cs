using Forefinger.Characters;
using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerSelfDenial : ForefingerTurnPlayPower
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/self_denial.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Buff;
    protected override IEnumerable<string> RegisteredKeywordIds => [ForefingerKeywords.PrescriptId];

    protected override bool Matches(CardModel card) => card.Pool is not ForefingerPrescriptCardPool;

    protected override Task Trigger(PlayerChoiceContext context, CardPlay play, int stacks) =>
        ForefingerPrescriptCardPool.AddRandomToHand(
            play.Player, stacks, nameof(ForefingerSelfDenial), CardRarity.Uncommon);
}
