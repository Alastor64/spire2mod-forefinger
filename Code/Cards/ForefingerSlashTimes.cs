using Forefinger.Characters;
using Forefinger.Keywords;
using Forefinger.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerSlashTimes : ModCardTemplate
{
    private const int MaxAttacks = 4;
    private HashSet<CardPlay>? _playsInHand;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Unplayable,
        CardKeyword.Retain,
        ModKeywordExtensions.GetModCardKeyword(ForefingerKeywords.KarmaId),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Karma", 5), new EnergyVar(1)];

    // Dampen 会重建整套 DynamicVars。进度只随入手和打出改变，降级再恢复时也要保留。
    internal int Remaining { get; private set; }

    public ForefingerSlashTimes()
        : base(-1, CardType.Skill, CardRarity.Uncommon, TargetType.Self, true)
    {
    }

    // 每场战斗的手牌堆独立创建。先于「魔怔」等入手判定初始化数值，让独一比较看到真实进度。
    internal static void OnCombatSetUp(CombatState combat)
    {
        foreach (var player in combat.Players)
        {
            if (player.PlayerCombatState is { } state)
            {
                state.Hand.CardAdded += OnHandCardAdded;
            }
        }
    }

    private static void OnHandCardAdded(CardModel card)
    {
        if (card is ForefingerSlashTimes slash)
        {
            var rng = RitsuLibFramework.GetModPlayerRng(card.Owner, Entry.ModId, nameof(ForefingerSlashTimes));
            slash.Remaining = 1 + rng.NextInt(MaxAttacks);
            slash._playsInHand = [];
        }
    }

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        description.Add("AttackCount", Remaining > 0 ? Remaining.ToString() : $"1–{MaxAttacks}");
    }

    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card == this && Pile?.Type != PileType.Hand)
        {
            Remaining = 0;
            _playsInHand = null;
        }
        return Task.CompletedTask;
    }

    // 每次重放都有单独的 CardPlay。结算途中才抽到的连切不追溯触发这次打出。
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Player == Owner && Pile?.Type == PileType.Hand && Remaining > 0)
        {
            _playsInHand?.Add(cardPlay);
        }
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_playsInHand is not { } plays || !plays.Remove(cardPlay) ||
            Pile?.Type != PileType.Hand || Remaining <= 0)
        {
            return;
        }

        if (cardPlay.Card.Type == CardType.Attack)
        {
            Remaining--;
            var rng = RitsuLibFramework.GetModPlayerRng(Owner, Entry.ModId, nameof(ForefingerSlashTimes));
            if (rng.NextInt(2) == 0)
            {
                await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
            }
            else
            {
                await CardPileCmd.Draw(choiceContext, 1, Owner);
            }
        }
        else
        {
            Remaining = 0;
            await ForefingerKarma.AddKarma(choiceContext, Owner, DynamicVars["Karma"].IntValue);
        }

        // 奖励抽牌可能引起离手、重新入手等连锁效果，不能弃掉新一轮的连切。
        if (_playsInHand == plays && Remaining == 0 && Pile?.Type == PileType.Hand)
        {
            await CardCmd.Discard(choiceContext, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars["Karma"].UpgradeValueBy(-2);
}
