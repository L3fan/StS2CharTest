using System.Runtime.CompilerServices;
using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using TheSpawn.Code.Relics;
using TheSpawn.Code.Cards;

namespace TheSpawn.Code.Character;

#pragma warning disable STS001
public class Spawn : CustomCharacterModel
#pragma warning restore STS001
{
    public const string CharacterId = "Spawn";

    public override List<string> GetArchitectAttackVfx()
    {
        return
        [
            "vfx/vfx_attack_blunt", "vfx/vfx_attack_slash", "vfx/vfx_attack_slash", "vfx/vfx_fire_burst",
            "vfx/vfx_fire_burst"
        ];
    }

    public static readonly Color Color = new(0.9f, 0.9f, 0.6f);
    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 70;
    public override int StartingGold => 99;
    public override CardPoolModel CardPool => ModelDb.CardPool<SpawnCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<SpawnRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<SpawnPotionPool>();

    public override float AttackAnimDelay => 0.2f;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeSpawn>(),
        ModelDb.Card<StrikeSpawn>(),
        ModelDb.Card<StrikeSpawn>(),
        ModelDb.Card<StrikeSpawn>(),
        ModelDb.Card<DefendSpawn>(),
        ModelDb.Card<DefendSpawn>(),
        ModelDb.Card<DefendSpawn>(),
        ModelDb.Card<DefendSpawn>(),
        ModelDb.Card<TailSwipe>(),
        ModelDb.Card<ManifestAnger>()
    ];

    public override string CustomAttackSfx {
        get
        {
            DefaultInterpolatedStringHandler interpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
            interpolatedStringHandler.AppendLiteral("event:/sfx/characters/");
            interpolatedStringHandler.AppendFormatted("ironclad");
            interpolatedStringHandler.AppendLiteral("/");
            interpolatedStringHandler.AppendFormatted("ironclad");
            interpolatedStringHandler.AppendLiteral("_attack");
            return interpolatedStringHandler.ToStringAndClear();
        }
    }

    public override string CustomCastSfx
    {
        get
        {
            DefaultInterpolatedStringHandler interpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
            interpolatedStringHandler.AppendLiteral("event:/sfx/characters/");
            interpolatedStringHandler.AppendFormatted("ironclad");
            interpolatedStringHandler.AppendLiteral("/");
            interpolatedStringHandler.AppendFormatted("ironclad");
            interpolatedStringHandler.AppendLiteral("_cast");
            return interpolatedStringHandler.ToStringAndClear();
        }
    }
    public override string CustomDeathSfx => "res://";
    public override string? CustomCharacterSelectBg => "res://scenes/spawn/char_select_bg_spawn.tscn";

    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<VoidEye>()];
    public override string CustomVisualPath => "res://scenes/spawn/Spawn.tscn";
    
    public override string CustomIconTexturePath => "res://images/spawn/character_icon_spawn.png";
    public override string CustomCharacterSelectIconPath => "res://images/spawn/char_select_spawn.png";
    public override string CustomCharacterSelectLockedIconPath => "res://images/spawn/char_select_spawn_locked.png";
    public override string CustomMapMarkerPath => "res://images/spawn/map_marker_spawn.png";

    public override string CustomCharacterSelectTransitionPath => "res://materials/transitions/fade_transition_mat.tres";

    public override string CustomMerchantAnimPath => "res://scenes/spawn/merchant_anim_spawn.tscn";

    public override string CustomEnergyCounterPath => "res://scenes/spawn/energy_counter_spawn.tscn";
    public override string CustomRestSiteAnimPath => "res://scenes/spawn/rest_site_anim_spawn.tscn";
    public override string CustomIconPath => "res://scenes/spawn/SpawnIcon.tscn";

    public string CustomStaticHoverTipsPath => "res://TheSpawn/localization/eng/static_hover_tips.json";
    
    public override Color EnergyLabelOutlineColor => new Color("8d5216");

    [CustomEnum] 
    public static CardTag Nails;
}