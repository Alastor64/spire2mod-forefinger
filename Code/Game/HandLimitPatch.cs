using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Potions;
using STS2RitsuLib;
using STS2RitsuLib.Patching.Models;

namespace Forefinger.Game;

// 0.115.0 的这四个效果仍直接读取 CardPile.MaxCardsInHand，未列入 RitsuLib 0.6.26
// 的 MaxHandSizePatchInstaller。后续框架接管时移除对应目标。
public sealed class HandLimitPatch : IPatchMethod
{
    public static string PatchId => "forefinger_hand_limit";
    public static string Description => "Use the effective hand size for additional card and potion effects.";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.AsyncMethod<TheLovers>("OnPlay"),
        PatchTarget.AsyncMethod<TheMoon>("OnPlay"),
        PatchTarget.AsyncMethod<TheWorld>("OnPlay"),
        PatchTarget.AsyncMethod<CrystallineEuphoria>("OnUse"),
    ];

    public static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
    {
        var getter = AccessTools.PropertyGetter(typeof(CardPile), nameof(CardPile.MaxCardsInHand));
        var limit = AccessTools.Method(typeof(RitsuLibFramework), nameof(RitsuLibFramework.GetMaxHandSize));
        var code = instructions.ToList();
        for (int i = 0; i < code.Count; i++)
        {
            var instruction = code[i];
            // 其他模组可能已将该值传给自己的上限计算器，此时保留原有调用。
            if (!instruction.Calls(getter) || (i + 1 < code.Count && code[i + 1].opcode == OpCodes.Call))
            {
                yield return instruction;
                continue;
            }

            // 三张卡取自身的 Owner，药水取原版保存在异步状态机里的目标玩家。
            var source = AccessTools.GetDeclaredFields(__originalMethod.DeclaringType)
                .Single(f => f.FieldType == typeof(Player) || typeof(CardModel).IsAssignableFrom(f.FieldType));
            yield return new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(instruction).MoveBlocksFrom(instruction);
            yield return new CodeInstruction(OpCodes.Ldfld, source);
            if (source.FieldType != typeof(Player))
            {
                yield return CodeInstruction.Call(typeof(CardModel), "get_Owner");
            }
            yield return new CodeInstruction(OpCodes.Call, limit);
        }
    }
}
