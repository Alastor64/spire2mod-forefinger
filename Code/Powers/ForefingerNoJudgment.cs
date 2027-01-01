using Forefinger.Characters;
using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerNoJudgment : ModPowerTemplate
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/no_judgment.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    protected override IEnumerable<string> RegisteredKeywordIds => [ForefingerKeywords.PrescriptId];

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        // 沿用 Hello World 的回合开始层数，避免抽牌前刚获得的能力当场触发。
        if (player.Creature != Owner || AmountOnTurnStart <= 0)
        {
            return;
        }

        Flash();
        await ForefingerPrescriptCardPool.AddRandomToHand(
            player, AmountOnTurnStart, nameof(ForefingerNoJudgment), CardRarity.Common);
    }
}
