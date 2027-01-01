using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerFanaticism : ForefingerTurnPlayPower
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/fanaticism.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Debuff;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override bool Matches(CardModel card) => card.Type != CardType.Attack;

    protected override Task Trigger(PlayerChoiceContext context, CardPlay play, int stacks) =>
        PowerCmd.Apply<DarkShacklesPower>(context, Owner, stacks, Owner, play.Card);
}
