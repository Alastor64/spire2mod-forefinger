using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerImitate : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(15, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.Static(StaticHoverTip.Fatal)];

    public ForefingerImitate()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var room = CombatState?.RunState.CurrentRoom as CombatRoom;
        // 与「狩猎」一样在攻击前判断爪牙等限制，死亡后目标的能力可能已清空。
        bool eligible = cardPlay.Target.Powers.All(power => power.ShouldOwnerDeathTriggerFatal());
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        if (room != null && eligible && attack.Results.SelectMany(hit => hit).Any(result => result.WasTargetKilled)
            && CreateReward() is { } reward)
        {
            room.AddExtraReward(Owner, reward);
            await PowerCmd.Apply<TheHuntPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        }
    }

    private CardReward? CreateReward()
    {
        // RitsuLib 扩展了 AllCharacters，并在存档时保存 CardPoolFilter 筛出的候选牌。
        var rarity = IsUpgraded ? CardRarity.Uncommon : CardRarity.Common;
        var candidates = new List<(CardCreationOptions Options, int Count)>();
        foreach (var character in ModelDb.AllCharacters.OrderBy(c => c.Id.Entry, StringComparer.Ordinal))
        {
            if (character.Id == Owner.Character.Id)
            {
                continue;
            }

            var options = new CardCreationOptions([character.CardPool], CardCreationSource.Encounter,
                CardRarityOddsType.Uniform, card => card.Rarity == rarity)
                .WithFlags(CardCreationFlags.NoCardPoolModifications | CardCreationFlags.NoRarityModification);
            // 原版奖励不重复抽取。小型模组卡池不足三张时只给实际可选数量。
            int count = options.GetPossibleCards(Owner)
                .Where(card => card.IsAllowedInRun(Owner.RunState)).Distinct().Take(3).Count();
            if (count > 0)
            {
                candidates.Add((options, count));
            }
        }

        if (candidates.Count == 0)
        {
            return null;
        }

        var rng = RitsuLibFramework.GetModPlayerRng(Owner, Entry.ModId, nameof(ForefingerImitate));
        var selected = rng.NextItem(candidates);
        return new CardReward(selected.Options, selected.Count, Owner);
    }
}
