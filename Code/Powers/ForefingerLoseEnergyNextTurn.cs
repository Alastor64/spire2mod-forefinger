using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerLoseEnergyNextTurn : ModPowerTemplate
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/lose_energy_next_turn.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IncludeEnergyHoverTip => true;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player.Creature != Owner)
        {
            return;
        }

        await PlayerCmd.LoseEnergy(Amount, player);
        await PowerCmd.Remove(this);
    }
}
