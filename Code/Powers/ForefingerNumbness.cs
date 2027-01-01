using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerNumbness : ModPowerTemplate
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/numbness.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    protected override IEnumerable<string> RegisteredKeywordIds => [ForefingerKeywords.UnlockingId];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || Owner.CombatState is not { } combat)
        {
            return;
        }

        // 每层单独结算，前一次结算可能使部分敌人离场。
        int repeats = Amount;
        for (int i = 0; i < repeats; i++)
        {
            int hpLoss = Owner.GetPowerAmount<ForefingerUnlocking>();
            var enemies = combat.HittableEnemies;
            if (hpLoss <= 0 || enemies.Count == 0 || !Owner.IsAlive)
            {
                break;
            }

            Flash();
            await CreatureCmd.Damage(
                choiceContext, enemies, hpLoss, ValueProp.Unblockable | ValueProp.Unpowered, Owner);
        }
    }
}
