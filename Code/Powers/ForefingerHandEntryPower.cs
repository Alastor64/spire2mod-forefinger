using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

// 批量加牌时，整批入手后才逐张触发 AfterCardChangedPiles。
// 同步记录每张牌入手瞬间的判定，异步结算时不受后续加牌、消耗或叠层影响。
public abstract class ForefingerHandEntryPower<T> : ModPowerTemplate where T : struct
{
    private Dictionary<CardModel, T>? _pending;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (Owner.Player?.PlayerCombatState is { } state)
        {
            state.Hand.CardAdded += OnCardAdded;
        }
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.Player?.PlayerCombatState is { } state)
        {
            state.Hand.CardAdded -= OnCardAdded;
        }
        _pending = null;
        return Task.CompletedTask;
    }

    private void OnCardAdded(CardModel card)
    {
        if (Owner.Player?.PlayerCombatState is { } state && Capture(card, state) is { } trigger)
        {
            (_pending ??= [])[card] = trigger;
        }
    }

    protected abstract T? Capture(CardModel card, PlayerCombatState state);

    protected bool TryTakeTrigger(CardModel card, out T trigger)
    {
        // 手牌内转化也会报告原牌堆为 Hand。按入手记录取出一次，嵌套消耗不会重复结算。
        trigger = default;
        return _pending is not null && _pending.Remove(card, out trigger);
    }
}
