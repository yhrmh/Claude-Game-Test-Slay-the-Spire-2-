#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using SlayClone.Battle;

namespace SlayClone.Editor
{
    public static class EnemyDataCreator
    {
        [MenuItem("SlayClone/创建示例敌人")]
        public static void CreateSampleEnemies()
        {
            const string dir = "Assets/Resources/Enemies";
            if (!AssetDatabase.IsValidFolder(dir))
                AssetDatabase.CreateFolder("Assets/Resources", "Enemies");

            // ── 普通敌人 ────────────────────────────────────────────────
            Create(dir, "cultist", "邪教信徒", 48, EnemyTier.Normal,
                new EnemyMove { Intent = EnemyIntent.Attack,  Value = 8 },
                new EnemyMove { Intent = EnemyIntent.Attack,  Value = 8 },
                new EnemyMove { Intent = EnemyIntent.Block,   Value = 5 });

            Create(dir, "jaw_worm", "颚虫", 42, EnemyTier.Normal,
                new EnemyMove { Intent = EnemyIntent.Attack,     Value = 11 },
                new EnemyMove { Intent = EnemyIntent.AttackBuff, Value = 6, BuffId = BuffId.Strength, BuffStacks = 3 },
                new EnemyMove { Intent = EnemyIntent.Block,      Value = 9 });

            Create(dir, "louse_red", "红虱", 12, EnemyTier.Normal,
                new EnemyMove { Intent = EnemyIntent.Attack, Value = 5 },
                new EnemyMove { Intent = EnemyIntent.Attack, Value = 7 });

            // ── 精英敌人 ────────────────────────────────────────────────
            // 格林巨魔：先虚弱再连续重击，最后大爆发
            Create(dir, "gremlin_nob", "格林巨魔", 85, EnemyTier.Elite,
                new EnemyMove { Intent = EnemyIntent.Debuff,      Value = 0,  BuffId = BuffId.Vulnerable, BuffStacks = 2 },
                new EnemyMove { Intent = EnemyIntent.Attack,       Value = 14 },
                new EnemyMove { Intent = EnemyIntent.AttackBuff,   Value = 10, BuffId = BuffId.Strength,   BuffStacks = 2 },
                new EnemyMove { Intent = EnemyIntent.Attack,       Value = 18 });

            // 蓝奴隶主：攻击 + 削弱循环
            Create(dir, "blue_slaver", "蓝奴隶主", 64, EnemyTier.Elite,
                new EnemyMove { Intent = EnemyIntent.Attack,        Value = 12 },
                new EnemyMove { Intent = EnemyIntent.AttackDebuff,  Value = 7,  BuffId = BuffId.Weak,       BuffStacks = 2 },
                new EnemyMove { Intent = EnemyIntent.Block,         Value = 8 },
                new EnemyMove { Intent = EnemyIntent.AttackDebuff,  Value = 10, BuffId = BuffId.Vulnerable, BuffStacks = 2 });

            // ── Boss 敌人 ───────────────────────────────────────────────
            // 守护者：防御 → 强化 → 狂暴 → 重置循环
            Create(dir, "the_guardian", "守护者", 240, EnemyTier.Boss,
                new EnemyMove { Intent = EnemyIntent.Block,        Value = 30 },
                new EnemyMove { Intent = EnemyIntent.AttackBuff,   Value = 20, BuffId = BuffId.Strength, BuffStacks = 3 },
                new EnemyMove { Intent = EnemyIntent.Attack,       Value = 42 },
                new EnemyMove { Intent = EnemyIntent.Debuff,       Value = 0,  BuffId = BuffId.Vulnerable, BuffStacks = 3 });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 示例敌人创建完成（Normal×3 + Elite×2 + Boss×1）→ Assets/Resources/Enemies/");
        }

        private static void Create(string dir, string id, string enemyName, int hp,
            EnemyTier tier, params EnemyMove[] moves)
        {
            var path  = $"{dir}/{id}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<EnemyData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.EnemyId   = id;
            asset.EnemyName = enemyName;
            asset.MaxHP     = hp;
            asset.Tier      = tier;
            asset.MovePattern.Clear();
            asset.MovePattern.AddRange(moves);
            EditorUtility.SetDirty(asset);
        }
    }
}
#endif
