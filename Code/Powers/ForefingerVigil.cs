using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerVigil : ForefingerProtection<StrengthPower>
{
    protected override bool BlockLoss => true;
}

[RegisterPower]
public sealed class ForefingerVigilPlus : ForefingerProtection<StrengthPower>
{
    public override PowerType Type => PowerType.Debuff;
}
