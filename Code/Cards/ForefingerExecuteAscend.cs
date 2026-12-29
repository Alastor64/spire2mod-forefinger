using Forefinger.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteAscend()
    : ForefingerExecutionCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override int InitialDeadline => 7;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner.Creature;
        if (IsUpgraded)
        {
            await CreatureCmd.SetMaxHp(player, 1);
        }

        // 直接触发死亡，保留额外生命等原版死亡拦截。
        await CreatureCmd.Kill(player, force: false);
    }
}
