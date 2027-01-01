using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerDrawLessNextTurn : ModPowerTemplate
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/draw_less_next_turn.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // 先合计原版额外抽牌，再扣除回合开始时已有的层数。
    public override decimal ModifyHandDrawLate(Player player, decimal count) =>
        player.Creature == Owner ? Math.Max(0m, count - Math.Min(Amount, AmountOnTurnStart)) : count;

    // 抽牌数原本就为 0 时，原版不会调用 AfterModifyingHandDraw。
    // 在起手抽牌后统一清算，保留本回合刚入手的「右」带来的新层数。
    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || AmountOnTurnStart <= 0)
        {
            return;
        }

        if (Amount <= AmountOnTurnStart)
        {
            await PowerCmd.Remove(this);
        }
        else
        {
            await PowerCmd.ModifyAmount(choiceContext, this, -AmountOnTurnStart, Owner, null);
        }
    }
}
