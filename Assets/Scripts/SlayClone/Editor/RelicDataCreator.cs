#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using SlayClone.Relic;

namespace SlayClone.Editor
{
    public static class RelicDataCreator
    {
        [MenuItem("SlayClone/创建遗物资产")]
        public static void CreateRelicAssets()
        {
            const string dir = "Assets/Resources/Relics";
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);

            // ── 原有遗物 ──────────────────────────────────────────────────
            CreateRelic(dir, "burning_sword",  "燃烧之剑",  "回合开始时，对所有敌人造成 1 点伤害。",          RelicRarity.Uncommon);
            CreateRelic(dir, "stone_skin",     "护甲基石",  "回合开始时，获得 4 点格挡。",                    RelicRarity.Common);
            CreateRelic(dir, "vampiric_fang",  "吸血牙",    "造成伤害时，回复 1 点生命值。",                   RelicRarity.Rare);
            CreateRelic(dir, "lucky_coin",     "幸运硬币",  "回合结束时，额外抽 1 张牌。",                    RelicRarity.Uncommon);
            CreateRelic(dir, "ancient_coin",   "古老金币",  "战斗开始时，获得 +15 金币。",                    RelicRarity.Common);

            // ── 新增遗物 ──────────────────────────────────────────────────
            CreateRelic(dir, "energy_crystal", "能量水晶",  "战斗开始时，最大能量永久 +1。",                   RelicRarity.Rare);
            CreateRelic(dir, "golden_shield",  "黄金盾",    "战斗开始时，获得 10 点格挡。",                    RelicRarity.Common);
            CreateRelic(dir, "war_drum",       "战鼓",      "每打出一张攻击牌，获得 1 层力量。",               RelicRarity.Uncommon);
            CreateRelic(dir, "poison_vial",    "毒液瓶",    "每回合开始时，对所有敌人施加 1 层中毒。",         RelicRarity.Uncommon);
            CreateRelic(dir, "ritual_dagger",  "仪式匕首",  "战斗开始时，获得 1 层力量。",                    RelicRarity.Common);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 10 个遗物资产创建/更新完成！路径：" + dir);
        }

        private static void CreateRelic(string dir, string id, string relicName, string desc, RelicRarity rarity)
        {
            string path = $"{dir}/{id}.asset";
            var data = AssetDatabase.LoadAssetAtPath<RelicData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<RelicData>();
                AssetDatabase.CreateAsset(data, path);
            }

            // 保留已有 Icon
            var savedIcon    = data.Icon;
            data.RelicId     = id;
            data.RelicName   = relicName;
            data.Description = desc;
            data.Rarity      = rarity;
            data.Icon        = savedIcon;

            EditorUtility.SetDirty(data);
        }
    }
}
#endif
