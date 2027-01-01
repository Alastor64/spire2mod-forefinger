using Forefinger.Game;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Enchantments;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerLastStand : ModPowerTemplate
{
    internal const int BlockThreshold = 16;

    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/last_stand.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Threshold", BlockThreshold)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => GetTips(Amount);

    internal static IEnumerable<IHoverTip> GetTips(int amount) =>
        [HoverTipFactory.Static(StaticHoverTip.Block), .. HoverTipFactory.FromEnchantment<Nimble>(amount)];

    // 在原版遗物结算后检查格挡。每回合只选一张牌，附魔数值等于总层数。
    public override Task AfterSideTurnEndLate(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner) || Owner.Block < BlockThreshold
            || Amount <= 0 || Owner.Player is not { } player)
        {
            return Task.CompletedTask;
        }

        var rng = RitsuLibFramework.GetModPlayerRng(player, Entry.ModId, nameof(ForefingerLastStand));
        if (CombatEnchantTracker.TryEnchantRandom<Nimble>(player, rng, CardType.Skill, Amount))
        {
            Flash();
        }

        return Task.CompletedTask;
    }
}
