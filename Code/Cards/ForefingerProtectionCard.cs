using Forefinger.Characters;
using Forefinger.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Cards;

public abstract class ForefingerProtectionCard<TDebuff, TProtection>()
    : ForefingerExecutionCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyPlayer)
    where TDebuff : PowerModel
    where TProtection : ForefingerProtection<TDebuff>
{
    protected override int InitialDeadline => 4;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [.. base.CanonicalVars, new DynamicVar("Turns", 2)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<TDebuff>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (ResolveTargetPlayer(cardPlay.Target)?.Creature is not { } target)
        {
            return;
        }

        await PowerCmd.Remove<TDebuff>(target);
        await PowerCmd.Apply<TProtection>(choiceContext, target, DynamicVars["Turns"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Turns"].UpgradeValueBy(1);
}

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteGinger : ForefingerProtectionCard<WeakPower, ForefingerGinger> { }

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteTurnip : ForefingerProtectionCard<FrailPower, ForefingerTurnip> { }

[RegisterCard(typeof(ForefingerPrescriptCardPool))]
public sealed class ForefingerExecuteMushroom : ForefingerProtectionCard<VulnerablePower, ForefingerMushroom> { }
