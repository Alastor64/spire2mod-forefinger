using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerVigil : ForefingerProtection<StrengthPower>
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/vigil.res";
    public override string CustomBigIconPath => CustomIconPath;

    protected override bool BlockLoss => true;
}

[RegisterPower]
public sealed class ForefingerVigilPlus : ForefingerProtection<StrengthPower>
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/vigil_plus.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Debuff;
}
