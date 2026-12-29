using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

// 在敌方回合的普通结束效果（包括临时力量的归还）全部结算后扣一层。
public abstract class ForefingerRoundPower : ModPowerTemplate
{
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    public override Task AfterSideTurnEndLate(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants) =>
        side == CombatSide.Enemy ? PowerCmd.Decrement(this) : Task.CompletedTask;
}
