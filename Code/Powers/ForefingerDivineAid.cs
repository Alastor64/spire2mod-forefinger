using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerDivineAid : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    // 每次打出独立记录来源和每组张数，避免混合升级版本时合并，格挡只受一次敏捷和附魔加成。
    internal CardPlay? Source { get; set; }

    public override async Task BeforeFlushLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner)
        {
            return;
        }

        int count = player.PlayerCombatState?.Hand.Cards.Count ?? 0;
        if (Amount > 0 && count >= Amount)
        {
            Flash();
            await CreatureCmd.GainBlock(Owner, count / Amount, ValueProp.Move, Source);
        }
        await PowerCmd.Remove(this);
    }
}
