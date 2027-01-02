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
public sealed class ForefingerAwaitThePrescript : ModPowerTemplate
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/await_the_prescript.res";
    public override string CustomBigIconPath => CustomIconPath;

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
        var matchingPowers = Owner.Powers.OfType<ForefingerAwaitThePrescript>()
            .Where(power => power == this || (Source is not null && power.Source == Source))
            .ToList();
        int count = player.PlayerCombatState?.Hand.Cards.Count ?? 0;
        int block = 0;
        foreach (var power in matchingPowers)
        {
            if (power.Amount > 0 && count >= power.Amount)
            {
                power.Flash();
                block += count / power.Amount;
            }
        }
        if (block > 0)
        {
            await CreatureCmd.GainBlock(Owner, block, ValueProp.Move, Source);
        }
        foreach (var power in matchingPowers)
        {
            await PowerCmd.Remove(power);
        }
    }
}
