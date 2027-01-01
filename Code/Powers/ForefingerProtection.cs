using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

public abstract class ForefingerProtection<TPower> : ForefingerRoundPower where TPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    protected virtual bool BlockLoss => false;

    public override bool TryModifyPowerAmountReceived(
        PowerModel canonicalPower, Creature target, decimal amount, Creature? applier, out decimal modifiedAmount)
    {
        bool block = target == Owner && canonicalPower is TPower && (amount > 0 || (BlockLoss && amount < 0));
        modifiedAmount = block ? 0 : amount;
        return block;
    }
}

[RegisterPower]
public sealed class ForefingerGinger : ForefingerProtection<WeakPower>
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/ginger.res";
    public override string CustomBigIconPath => CustomIconPath;
}

[RegisterPower]
public sealed class ForefingerTurnip : ForefingerProtection<FrailPower>
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/turnip.res";
    public override string CustomBigIconPath => CustomIconPath;
}

[RegisterPower]
public sealed class ForefingerMushroom : ForefingerProtection<VulnerablePower>
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/mushroom.res";
    public override string CustomBigIconPath => CustomIconPath;
}
