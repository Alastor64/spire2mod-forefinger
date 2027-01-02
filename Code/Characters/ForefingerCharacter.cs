using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Forefinger.Enchantments;
using Forefinger.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Characters;

namespace Forefinger.Characters;

[RegisterCharacter]
public sealed class ForefingerCharacter
    : ModCharacterTemplate<ForefingerCardPool, ForefingerRelicPool, ForefingerPotionPool>
{
    public static readonly Color ThemeColor = new(0.80f, 0.35f, 0.20f);

    public override Color NameColor => ThemeColor;
    public override Color EnergyLabelOutlineColor => new(0.20f, 0.08f, 0.05f);
    public override Color MapDrawingColor => ThemeColor;

    public override CharacterGender Gender => CharacterGender.Neutral;

    public override int StartingHp => 75;
    public override int StartingGold => 99;

    // 不提供贴图/场景，缺失资源一律从占位角色（铁甲战士）回退。
    public override string? PlaceholderCharacterId => "ironclad";

    // 随角色预载战斗中反复用到的图标。沿用模型解析出的路径，包括当前的占位图。
    protected override IEnumerable<string> ExtraAssetPaths =>
    [
        .. base.ExtraAssetPaths,
        ModelDb.Enchantment<ForefingerSturdy>().IconPath,
        ModelDb.Power<VigorPower>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerMessenger>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerNoJudgment>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerOracle>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerRetribution>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerNextExecution>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerAbsentminded>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerTrembling>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerCowered>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerLoseEnergyNextTurn>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerDrawLessNextTurn>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerAbsurdity>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerSelfDenial>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerImmaculateMantle>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerLastStand>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerNumbness>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerFanaticism>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerObsession>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerTempering>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerAwaitThePrescript>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerVigil>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerVigilPlus>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerTurnip>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerGinger>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerMushroom>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerThePrescriptsTarget>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerUnlocking>().ResolvedBigIconPath,
        ModelDb.Power<ForefingerBladeUnlocked>().ResolvedBigIconPath,
    ];

    // 不参与原版 epoch/timeline 解锁流程，可直接从角色选择界面开始游戏。
    public override bool RequiresEpochAndTimeline => false;

    public override float AttackAnimDelay => 0f;
    public override float CastAnimDelay => 0f;

    public override List<string> GetArchitectAttackVfx()
    {
        return
        [
            "vfx/vfx_attack_blunt",
            "vfx/vfx_heavy_blunt",
            "vfx/vfx_attack_slash"
        ];
    }
}

