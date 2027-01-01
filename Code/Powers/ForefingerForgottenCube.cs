using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerForgottenCube : ModPowerTemplate
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/forgotten_cube.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyMaxEnergy(Player player, decimal amount) =>
        player.Creature == Owner ? Math.Max(0m, amount - Amount) : amount;

    // 不限制攻击来源。主动失去生命也逐次触发，完全格挡时不触发。
    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner && result.UnblockedDamage > 0 && Owner.Player is { } player)
        {
            Flash();
            await CardPileCmd.Draw(choiceContext, Amount, player);
        }
    }
}
