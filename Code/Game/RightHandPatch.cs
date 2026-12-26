using System.Runtime.CompilerServices;
using Forefinger.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Patching.Models;

namespace Forefinger.Game;

// BeforeCardPlayed 时牌已离手。按离手牌的实例记录它左边的「右」，嵌套打出时互不覆盖。
public sealed class RightHandPatch : IPatchMethod
{
    private static readonly ConditionalWeakTable<CardModel, List<ForefingerRight>> Sources = new();

    public static string PatchId => "forefinger_right_hand";
    public static string Description => "Remember copies of Right to the left of a departing hand card.";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.Method<CardPile>(nameof(CardPile.RemoveInternal), typeof(CardModel), typeof(bool)),
    ];

    public static void Prefix(CardPile __instance, CardModel card)
    {
        // 狡诈会先弃牌再自动打出。其他非手牌来源没有左右位置。
        if (__instance.Type != PileType.Hand)
        {
            if (__instance.Type != PileType.Play && Sources.TryGetValue(card, out _) &&
                !(__instance.Type == PileType.Discard && card.IsSlyThisTurn))
            {
                Sources.Remove(card);
            }
            return;
        }

        List<ForefingerRight>? sources = null;
        foreach (var candidate in __instance.Cards)
        {
            if (ReferenceEquals(candidate, card))
            {
                break;
            }
            if (candidate is ForefingerRight right)
            {
                (sources ??= []).Add(right);
            }
        }
        if (sources == null)
        {
            Sources.Remove(card);
        }
        else
        {
            Sources.AddOrUpdate(card, sources);
        }
    }

    internal static bool TryTrigger(CardModel card, ForefingerRight right) =>
        Sources.TryGetValue(card, out var sources) && sources.Remove(right);

    // 回合结束的手牌效果不经过 AfterCardPlayed，单独等其结算完毕再抽牌。
    public sealed class TurnEndPatch : IPatchMethod
    {
        public static string PatchId => "forefinger_right_turn_end";
        public static string Description => "Resolve Right after end-of-turn hand effects.";
        public static bool IsCritical => false;

        public static ModPatchTarget[] GetTargets() =>
        [
            PatchTarget.Method<CardModel>(nameof(CardModel.OnTurnEndInHandWrapper), typeof(PlayerChoiceContext)),
        ];

        public static void Postfix(CardModel __instance, PlayerChoiceContext choiceContext, ref Task __result)
        {
            if (Sources.TryGetValue(__instance, out var sources) && sources.Count > 0)
            {
                Sources.Remove(__instance);
                __result = DrawAfterEffect(__result, choiceContext, sources);
            }
        }

        private static async Task DrawAfterEffect(
            Task effect, PlayerChoiceContext choiceContext, List<ForefingerRight> sources)
        {
            await effect;
            foreach (var right in sources)
            {
                await right.DrawIfInHand(choiceContext);
            }
        }
    }
}
