using Godot;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Patching.Models;
using Forefinger.Cards;

namespace Forefinger.Game;

// 手牌变化和升级已由 CombatStateTracker 通知 NPlayerHand 刷新，包括满手减费和独一金光。
// 只有「斩杀指令」还依赖悬停目标。沿用原版 UpdateCard，保留可打出判定和高亮动画。
public sealed class HandGlowRefreshPatch : IPatchMethod
{
    private static bool _refreshQueued;

    public static string PatchId => "forefinger_hand_glow_refresh";
    public static string Description => "Refresh Prescript of Beheading when hovering creatures or finishing targeting.";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.Method<NTargetManager>(nameof(NTargetManager.OnCreatureHovered), typeof(NCreature)),
        PatchTarget.Method<NTargetManager>(nameof(NTargetManager.OnCreatureUnhovered), typeof(NCreature)),
        PatchTarget.Method<NTargetManager>(nameof(NTargetManager.FinishTargeting), typeof(bool)),
    ];

    public static void Postfix()
    {
        if (_refreshQueued)
        {
            return;
        }

        // 同帧离开旧目标、进入新目标时，只对最终目标判定一次。
        _refreshQueued = true;
        Callable.From(RefreshTargetGlows).CallDeferred();
    }

    private static void RefreshTargetGlows()
    {
        _refreshQueued = false;
        try
        {
            if (NPlayerHand.Instance is not { } hand)
            {
                return;
            }

            // 拖出的牌可能已离开手牌容器。焦点也可能指向前两组中的同一张牌。
            var holders = hand.Holders;
            var awaiting = hand._holdersAwaitingQueue;
            foreach (var holder in holders)
            {
                RefreshIfTargetDependent(holder);
            }
            foreach (var holder in awaiting)
            {
                if (!holders.Contains(holder))
                {
                    RefreshIfTargetDependent(holder);
                }
            }
            if (hand.FocusedHolder is { } focused && !holders.Contains(focused) && !awaiting.Contains(focused))
            {
                RefreshIfTargetDependent(focused);
            }
        }
        catch (Exception ex)
        {
            Entry.Logger.Error($"Forefinger: 刷新斩杀指令发光失败：{ex}");
        }
    }

    private static void RefreshIfTargetDependent(NHandCardHolder holder)
    {
        if (holder.CardModel is ForefingerPrescriptOfBeheading)
        {
            holder.UpdateCard();
        }
    }
}
