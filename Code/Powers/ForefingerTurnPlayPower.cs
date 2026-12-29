using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

// 每次打出（包括重放）各自记录打出前的层数。这样叠层牌只触发原有层数，
// 嵌套打出的其他牌也不会覆盖外层的记录。
public abstract class ForefingerTurnPlayPower : ModPowerTemplate
{
    private Dictionary<CardPlay, int>? _pending;

    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    protected abstract bool Matches(CardModel card);
    protected abstract Task Trigger(PlayerChoiceContext context, CardPlay play, int stacks);

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Player.Creature == Owner && Amount > 0 && Matches(cardPlay.Card))
        {
            (_pending ??= [])[cardPlay] = Amount;
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_pending is not null && _pending.Remove(cardPlay, out int stacks) && Owner.IsAlive)
        {
            Flash();
            return Trigger(choiceContext, cardPlay, stacks);
        }
        return Task.CompletedTask;
    }

    public override Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants) =>
        participants.Contains(Owner) ? PowerCmd.Remove(this) : Task.CompletedTask;
}
