#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SlayClone.Editor
{
    public static class CardDataCreator
    {
        private const string CardDir = "Assets/Resources/Cards";
        private const string DataDir = "Assets/Resources";

        [MenuItem("SlayClone/创建示例卡牌 + CardDatabase")]
        public static void CreateSampleCards()
        {
            EnsureDir("Assets/Resources");
            EnsureDir(CardDir);

            var allCards = new List<CardData>();

            // ── Starter ──────────────────────────────────────────────────
            var strike      = MakeCard("strike",       "打击",       CardType.Attack, CardRarity.Starter, 1, CardTargetType.Enemy,    Dmg(6));
            var strike_p    = MakeCard("strike_plus",  "打击+",      CardType.Attack, CardRarity.Starter, 1, CardTargetType.Enemy,    Dmg(9));
            var defend      = MakeCard("defend",       "防御",       CardType.Skill,  CardRarity.Starter, 1, CardTargetType.Self,     Blk(5));
            var defend_p    = MakeCard("defend_plus",  "防御+",      CardType.Skill,  CardRarity.Starter, 1, CardTargetType.Self,     Blk(8));
            var bash        = MakeCard("bash",         "重击",       CardType.Attack, CardRarity.Starter, 2, CardTargetType.Enemy,    Dmg(8), Debuff(BuffId.Vulnerable, 2));
            var bash_p      = MakeCard("bash_plus",    "重击+",      CardType.Attack, CardRarity.Starter, 2, CardTargetType.Enemy,    Dmg(10), Debuff(BuffId.Vulnerable, 3));
            SetUpgrade(strike,  strike_p);  SetUpgrade(defend,  defend_p);  SetUpgrade(bash,  bash_p);
            allCards.AddRange(new[]{ strike, defend, bash });

            // ── Common Attack ─────────────────────────────────────────────
            var anger      = MakeCard("anger",         "愤怒",       CardType.Attack, CardRarity.Common, 0, CardTargetType.Enemy,      Dmg(6));
            var anger_p    = MakeCard("anger_plus",    "愤怒+",      CardType.Attack, CardRarity.Common, 0, CardTargetType.Enemy,      Dmg(8));
            var cleave     = MakeCard("cleave",        "劈砍",       CardType.Attack, CardRarity.Common, 1, CardTargetType.AllEnemies, Dmg(8));
            var cleave_p   = MakeCard("cleave_plus",   "劈砍+",      CardType.Attack, CardRarity.Common, 1, CardTargetType.AllEnemies, Dmg(11));
            var clothesline     = MakeCard("clothesline",      "衣架",     CardType.Attack, CardRarity.Common, 2, CardTargetType.Enemy, Dmg(12), Debuff(BuffId.Weak, 2));
            var clothesline_p   = MakeCard("clothesline_plus", "衣架+",    CardType.Attack, CardRarity.Common, 2, CardTargetType.Enemy, Dmg(14), Debuff(BuffId.Weak, 3));
            var iron_wave    = MakeCard("iron_wave",      "铁浪",      CardType.Attack, CardRarity.Common, 1, CardTargetType.Enemy, Dmg(5), Blk(5));
            var iron_wave_p  = MakeCard("iron_wave_plus", "铁浪+",     CardType.Attack, CardRarity.Common, 1, CardTargetType.Enemy, Dmg(7), Blk(7));
            var pommel      = MakeCard("pommel_strike",      "球形剑击",  CardType.Attack, CardRarity.Common, 1, CardTargetType.Enemy, Dmg(9),  Draw(1));
            var pommel_p    = MakeCard("pommel_strike_plus", "球形剑击+", CardType.Attack, CardRarity.Common, 1, CardTargetType.Enemy, Dmg(10), Draw(2));
            var twin        = MakeCard("twin_strike",      "双击",      CardType.Attack, CardRarity.Common, 1, CardTargetType.Enemy, Dmg(5, 2));
            var twin_p      = MakeCard("twin_strike_plus", "双击+",     CardType.Attack, CardRarity.Common, 1, CardTargetType.Enemy, Dmg(7, 2));
            var wild        = MakeCard("wild_strike",      "狂野打击",  CardType.Attack, CardRarity.Common, 1, CardTargetType.Enemy, Dmg(12));
            var wild_p      = MakeCard("wild_strike_plus", "狂野打击+", CardType.Attack, CardRarity.Common, 1, CardTargetType.Enemy, Dmg(17));
            SetUpgrade(anger, anger_p); SetUpgrade(cleave, cleave_p); SetUpgrade(clothesline, clothesline_p);
            SetUpgrade(iron_wave, iron_wave_p); SetUpgrade(pommel, pommel_p); SetUpgrade(twin, twin_p);
            SetUpgrade(wild, wild_p);
            allCards.AddRange(new[]{ anger, cleave, clothesline, iron_wave, pommel, twin, wild });

            // ── Common Skill ──────────────────────────────────────────────
            var shrug      = MakeCard("shrug_it_off",      "抖落灰尘",   CardType.Skill, CardRarity.Common, 1, CardTargetType.Self, Blk(8),  Draw(1));
            var shrug_p    = MakeCard("shrug_it_off_plus", "抖落灰尘+",  CardType.Skill, CardRarity.Common, 1, CardTargetType.Self, Blk(11), Draw(1));
            var armaments    = MakeCard("armaments",      "军械",       CardType.Skill, CardRarity.Common, 1, CardTargetType.Self, Blk(5));
            var armaments_p  = MakeCard("armaments_plus", "军械+",      CardType.Skill, CardRarity.Common, 0, CardTargetType.Self, Blk(5));
            var flex      = MakeCard("flex",      "屈伸",       CardType.Skill, CardRarity.Common, 0, CardTargetType.Self, Buff(BuffId.Strength, 2));
            var flex_p    = MakeCard("flex_plus", "屈伸+",      CardType.Skill, CardRarity.Common, 0, CardTargetType.Self, Buff(BuffId.Strength, 4));
            var blood      = MakeCard("bloodletting",      "放血",       CardType.Skill, CardRarity.Common, 0, CardTargetType.Self, Energy(2));
            var blood_p    = MakeCard("bloodletting_plus", "放血+",      CardType.Skill, CardRarity.Common, 0, CardTargetType.Self, Energy(3));
            var grit      = MakeCard("true_grit",      "真正的勇气",  CardType.Skill, CardRarity.Common, 1, CardTargetType.Self, Blk(7));
            var grit_p    = MakeCard("true_grit_plus", "真正的勇气+", CardType.Skill, CardRarity.Common, 1, CardTargetType.Self, Blk(10));
            SetUpgrade(shrug, shrug_p); SetUpgrade(armaments, armaments_p); SetUpgrade(flex, flex_p);
            SetUpgrade(blood, blood_p); SetUpgrade(grit, grit_p);
            allCards.AddRange(new[]{ shrug, armaments, flex, blood, grit });

            // ── Common Power ──────────────────────────────────────────────
            var inflame      = MakeCard("inflame",      "激怒",   CardType.Power, CardRarity.Common, 1, CardTargetType.Self, Buff(BuffId.Strength, 2));
            var inflame_p    = MakeCard("inflame_plus", "激怒+",  CardType.Power, CardRarity.Common, 1, CardTargetType.Self, Buff(BuffId.Strength, 3));
            var metall       = MakeCard("metallicize",      "金属化",  CardType.Power, CardRarity.Common, 1, CardTargetType.Self, Buff(BuffId.Dexterity, 2));
            var metall_p     = MakeCard("metallicize_plus", "金属化+", CardType.Power, CardRarity.Common, 1, CardTargetType.Self, Buff(BuffId.Dexterity, 3));
            SetUpgrade(inflame, inflame_p); SetUpgrade(metall, metall_p);
            allCards.AddRange(new[]{ inflame, metall });

            // ── Uncommon Attack ───────────────────────────────────────────
            var carnage      = MakeCard("carnage",      "大屠杀",  CardType.Attack, CardRarity.Uncommon, 2, CardTargetType.Enemy, Dmg(20));
            var carnage_p    = MakeCard("carnage_plus", "大屠杀+", CardType.Attack, CardRarity.Uncommon, 1, CardTargetType.Enemy, Dmg(20));
            var dropkick     = MakeCard("dropkick",      "飞踢",    CardType.Attack, CardRarity.Uncommon, 1, CardTargetType.Enemy, Dmg(5),  Energy(1), Draw(1));
            var dropkick_p   = MakeCard("dropkick_plus", "飞踢+",   CardType.Attack, CardRarity.Uncommon, 1, CardTargetType.Enemy, Dmg(8),  Energy(1), Draw(1));
            var pummel       = MakeCard("pummel",      "连击",    CardType.Attack, CardRarity.Uncommon, 1, CardTargetType.Enemy, Dmg(2, 4));
            var pummel_p     = MakeCard("pummel_plus", "连击+",   CardType.Attack, CardRarity.Uncommon, 1, CardTargetType.Enemy, Dmg(3, 4));
            SetUpgrade(carnage, carnage_p); SetUpgrade(dropkick, dropkick_p); SetUpgrade(pummel, pummel_p);
            allCards.AddRange(new[]{ carnage, dropkick, pummel });

            // ── Uncommon Skill ────────────────────────────────────────────
            var shockwave    = MakeCard("shockwave",      "冲击波",    CardType.Skill, CardRarity.Uncommon, 2, CardTargetType.AllEnemies, Debuff(BuffId.Vulnerable, 3), Debuff(BuffId.Weak, 3));
            var shockwave_p  = MakeCard("shockwave_plus", "冲击波+",   CardType.Skill, CardRarity.Uncommon, 2, CardTargetType.AllEnemies, Debuff(BuffId.Vulnerable, 4), Debuff(BuffId.Weak, 4));
            var power_through    = MakeCard("power_through",      "强行突破",  CardType.Skill, CardRarity.Uncommon, 1, CardTargetType.Self, Blk(15));
            var power_through_p  = MakeCard("power_through_plus", "强行突破+", CardType.Skill, CardRarity.Uncommon, 1, CardTargetType.Self, Blk(20));
            var second_wind    = MakeCard("second_wind",      "第二春",    CardType.Skill, CardRarity.Uncommon, 1, CardTargetType.Self, Blk(5),  Draw(2));
            var second_wind_p  = MakeCard("second_wind_plus", "第二春+",   CardType.Skill, CardRarity.Uncommon, 1, CardTargetType.Self, Blk(7),  Draw(3));
            SetUpgrade(shockwave, shockwave_p); SetUpgrade(power_through, power_through_p); SetUpgrade(second_wind, second_wind_p);
            allCards.AddRange(new[]{ shockwave, power_through, second_wind });

            // ── Rare ──────────────────────────────────────────────────────
            var heavy_blade    = MakeCard("heavy_blade",      "重型刀刃",  CardType.Attack, CardRarity.Rare, 2, CardTargetType.Enemy, Dmg(14));
            var heavy_blade_p  = MakeCard("heavy_blade_plus", "重型刀刃+", CardType.Attack, CardRarity.Rare, 2, CardTargetType.Enemy, Dmg(18));
            var bludgeon    = MakeCard("bludgeon",      "棍击",      CardType.Attack, CardRarity.Rare, 3, CardTargetType.Enemy, Dmg(32));
            var bludgeon_p  = MakeCard("bludgeon_plus", "棍击+",     CardType.Attack, CardRarity.Rare, 3, CardTargetType.Enemy, Dmg(42));
            var barricade    = MakeCard("barricade",      "路障",      CardType.Power, CardRarity.Rare, 3, CardTargetType.Self, Buff(BuffId.Dexterity, 3));
            var barricade_p  = MakeCard("barricade_plus", "路障+",     CardType.Power, CardRarity.Rare, 2, CardTargetType.Self, Buff(BuffId.Dexterity, 3));
            SetUpgrade(heavy_blade, heavy_blade_p); SetUpgrade(bludgeon, bludgeon_p); SetUpgrade(barricade, barricade_p);
            allCards.AddRange(new[]{ heavy_blade, bludgeon, barricade });

            AssetDatabase.SaveAssets();

            // ── CardDatabase ──────────────────────────────────────────────
            var db = AssetDatabase.LoadAssetAtPath<CardDatabase>($"{DataDir}/CardDatabase.asset");
            if (db == null)
            {
                db = ScriptableObject.CreateInstance<CardDatabase>();
                AssetDatabase.CreateAsset(db, $"{DataDir}/CardDatabase.asset");
            }

            db.AllCards.Clear();
            db.AllCards.AddRange(allCards);
            EditorUtility.SetDirty(db);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[SlayClone] 创建基础卡牌 {allCards.Count} 张（含升级版本），CardDatabase 已更新");
        }

        // ── 卡牌构建 ──────────────────────────────────────────────────────

        private static CardData MakeCard(string id, string cardName,
            CardType type, CardRarity rarity, int cost, CardTargetType target,
            params CardEffectData[] effects)
        {
            var path = $"{CardDir}/{id}.asset";
            var card = AssetDatabase.LoadAssetAtPath<CardData>(path);
            if (card == null)
            {
                card = ScriptableObject.CreateInstance<CardData>();
                AssetDatabase.CreateAsset(card, path);
            }

            // 保留已有 Artwork，不覆盖（分配工具另外处理）
            var savedArtwork         = card.Artwork;
            var savedUpgraded        = card.UpgradedVersion;

            card.CardId   = id;
            card.CardName = cardName;
            card.Type     = type;
            card.Rarity   = rarity;
            card.Cost     = cost;
            card.TargetType = target;
            card.Effects.Clear();
            card.Effects.AddRange(effects);

            card.Artwork         = savedArtwork;
            card.UpgradedVersion = savedUpgraded;

            EditorUtility.SetDirty(card);
            return card;
        }

        private static void SetUpgrade(CardData original, CardData upgraded)
        {
            original.UpgradedVersion = upgraded;
            EditorUtility.SetDirty(original);
        }

        // ── Effect 快捷构造 ───────────────────────────────────────────────

        private static CardEffectData Dmg(int value, int times = 1) =>
            new() { EffectType = CardEffectType.Damage, Value = value, Times = times };

        private static CardEffectData Blk(int value) =>
            new() { EffectType = CardEffectType.Block, Value = value };

        private static CardEffectData Buff(BuffId id, int stacks) =>
            new() { EffectType = CardEffectType.ApplyBuff, BuffId = id, BuffStacks = stacks };

        private static CardEffectData Debuff(BuffId id, int stacks) =>
            new() { EffectType = CardEffectType.ApplyBuff, BuffId = id, BuffStacks = stacks };

        private static CardEffectData Draw(int count) =>
            new() { EffectType = CardEffectType.DrawCards, Value = count };

        private static CardEffectData Energy(int amount) =>
            new() { EffectType = CardEffectType.GainEnergy, Value = amount };

        private static void EnsureDir(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parts = path.Split('/');
                AssetDatabase.CreateFolder(
                    string.Join("/", parts[..^1]), parts[^1]);
            }
        }
    }
}
#endif
