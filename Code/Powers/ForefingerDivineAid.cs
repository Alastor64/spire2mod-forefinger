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

    internal CardPlay? Source { get; set; }

    public override async Task BeforeFlushLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || !Owner.Powers.Contains(this))
        {
            return;
        }

        // 升级版的两个状态按同一次出牌合计，敏捷和附魔只结算一次。重放有独立的 CardPlay。
        var aids = Owner.Powers.OfType<ForefingerDivineAid>()
            .Where(aid => aid == this || (Source is not null && aid.Source == Source))
            .ToList();
        int count = player.PlayerCombatState?.Hand.Cards.Count ?? 0;
        int block = 0;
        foreach (var aid in aids)
        {
            if (aid.Amount > 0 && count >= aid.Amount)
            {
                aid.Flash();
                block += count / aid.Amount;
            }
        }
        if (block > 0)
        {
            await CreatureCmd.GainBlock(Owner, block, ValueProp.Move, Source);
        }
        foreach (var aid in aids)
        {
            await PowerCmd.Remove(aid);
        }
    }
}
