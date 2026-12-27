using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Forefinger.Characters;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Forefinger.Cards;

// 眷顾：0 费稀有技能，对象自身。[消耗]；将随机[指令]加入手中直到塞满，升级后获得[固有]。
//
// 「塞满手中」照原版「潦草急就」的口径：目标张数 = 手牌上限 − 当前手牌数。打出中的这张牌
// 此刻已经离开手牌、进了运行区，所以这里数到的就是剩余手牌；手牌上限走 RitsuLib，
// 与「心理暗示」共用同一个来源，加成自动生效。手牌已经满（差 0）时什么都不加。
//
// 升级只加关键词 CardKeyword.Innate：卡面上那行「固有」由原版 CardModel.GetDescriptionForPile
// 自动插到描述第一行之前，正合设计里「第一行之前插入：[固有]」，不必改描述文本。
[RegisterCard(typeof(ForefingerCardPool))]
public sealed class ForefingerGodFavor : ModCardTemplate
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public ForefingerGodFavor()
        : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner is not { } owner || owner.PlayerCombatState?.Hand is not { } hand)
        {
            return;
        }

        int missing = RitsuLibFramework.GetMaxHandSize(owner) - hand.Cards.Count;
        await ForefingerPrescriptCardPool.AddRandomToHand(owner, missing, nameof(ForefingerGodFavor));
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}
