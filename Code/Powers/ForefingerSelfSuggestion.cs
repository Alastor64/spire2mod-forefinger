using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using STS2RitsuLib.Combat.HandSize;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

// 心理暗示：可叠加、可为负的永久 buff。
// RitsuLib 会遍历战斗中所有修正器，只对持有者生效。上限由框架在全部修正后统一限制为非负数。
// 负层时按原版「力量」「敏捷」的做法，由 PowerModel.GetTypeForAmount 自动当成 debuff 显示（数字标红），
// 并且 AllowNegative 的 power 在层数恰好为 0 时整条移除，所以正负层共用同一条 buff。
[RegisterPower]
public sealed class ForefingerSelfSuggestion : ModPowerTemplate, IMaxHandSizeModifier
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/self_suggestion.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => true;

    public int ModifyMaxHandSize(Player player, int currentMaxHandSize) =>
        player.Creature == Owner ? currentMaxHandSize + Amount : currentMaxHandSize;

    // 层数为负时描述改成「手牌上限减少{n}」，n 取层数绝对值（原版 abs() 格式化器）。
    public override LocString Description =>
        Loc(Amount < 0 ? ".descriptionDown" : ".description");

    protected override string SmartDescriptionLocKey =>
        Id.Entry + (Amount < 0 ? ".smartDescriptionDown" : ".smartDescription");

    private LocString Loc(string suffix) => new("powers", Id.Entry + suffix);
}
