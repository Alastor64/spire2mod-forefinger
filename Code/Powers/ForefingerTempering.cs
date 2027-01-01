using Forefinger.Cards;
using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerTempering : ForefingerHandEntryPower<(int Stacks, bool Draw)>
{
    private int _lastTriggeredTurn = -1;

    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/tempering.res";
    public override string CustomBigIconPath => CustomIconPath;

    protected override IEnumerable<string> RegisteredKeywordIds => [ForefingerKeywords.HandSingletonId];

    protected override (int Stacks, bool Draw)? Capture(CardModel card, PlayerCombatState state)
    {
        if (_lastTriggeredTurn == state.TurnNumber || state.Hand.Cards.Count != RitsuLibFramework.GetMaxHandSize(card.Owner))
        {
            return null;
        }

        // 入手时即占用本回合的触发次数，后续叠层和本次额外抽牌均不会再次触发。
        _lastTriggeredTurn = state.TurnNumber;
        return (Amount, CardIdentity.IsHandSingleton(card.Owner));
    }

    public override async Task AfterCardChangedPilesLate(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (!TryTakeTrigger(card, out var trigger) || !Owner.IsAlive || Owner.Player is not { } player)
        {
            return;
        }

        Flash();
        var context = new BlockingPlayerChoiceContext();
        await PowerCmd.Apply<ForefingerSelfSuggestion>(context, Owner, trigger.Stacks, Owner, null);
        if (trigger.Draw)
        {
            await CardPileCmd.Draw(context, trigger.Stacks, player);
        }
    }
}
