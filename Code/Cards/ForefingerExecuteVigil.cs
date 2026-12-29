using Forefinger.Characters;
using Forefinger.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Cards;

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteVigil()
    : ForefingerExecutionCard(0, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override int InitialDeadline => 3;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { } target)
        {
            return;
        }

        // 先移除力量，再独立施加限制。升级后仅限制效果可被人工制品抵消。
        if (target.GetPower<StrengthPower>() is { } strength && (!IsUpgraded || strength.Amount > 0))
        {
            await PowerCmd.Remove(strength);
        }

        if (IsUpgraded)
        {
            await PowerCmd.Apply<ForefingerVigilPlus>(choiceContext, target, 1, Owner.Creature, this);
        }
        else
        {
            await PowerCmd.Apply<ForefingerVigil>(choiceContext, target, 1, Owner.Creature, this);
        }
    }
}
