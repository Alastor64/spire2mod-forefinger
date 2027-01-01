using Forefinger.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Forefinger.Powers;

[RegisterPower]
public sealed class ForefingerRetribution : ForefingerRoundPower
{
    public override string CustomIconPath => $"{Entry.ResPath}/images/powers/retribution.res";
    public override string CustomBigIconPath => CustomIconPath;

    public override PowerType Type => PowerType.Debuff;
    protected override IEnumerable<string> RegisteredKeywordIds => [ForefingerKeywords.RetributionId];

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature == Owner && (int)amount > 0)
        {
            Flash();
            await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner, 2m * (int)amount,
                ValueProp.Unblockable | ValueProp.Unpowered, null, null);
        }
    }
}
