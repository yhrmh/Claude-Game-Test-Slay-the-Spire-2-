#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using SlayClone.Relic;

namespace SlayClone.Editor
{
    /// <summary>
    /// 一键把 images/ 目录下的图片资源分配给 CardData 和 EnemyData ScriptableObject。
    /// 菜单：SlayClone/分配图片资源
    /// </summary>
    public static class SpriteAssignerSetup
    {
        // ── 卡牌 ID → 图片文件名（无扩展名）────────────────────────────────
        // 路径基准：Assets/Resources/images/packed/card_portraits/ironclad/
        private static readonly Dictionary<string, string> CardSpriteMap = new()
        {
            // Starter
            { "strike",         "strike_ironclad"   },
            { "defend",         "defend_ironclad"   },
            { "bash",           "bash"               },
            // Common Attack
            { "anger",          "anger"              },
            { "cleave",         "thunderclap"        },   // AOE fallback
            { "clothesline",    "uppercut"           },   // 近战带削弱 fallback
            { "iron_wave",      "iron_wave"          },
            { "pommel_strike",  "pommel_strike"      },
            { "twin_strike",    "twin_strike"        },
            { "wild_strike",    "rampage"            },   // 狂打 fallback
            // Common Skill
            { "shrug_it_off",   "shrug_it_off"      },
            { "armaments",      "armaments"          },
            { "flex",           "limit_break"        },   // 增益技能 fallback
            { "bloodletting",   "bloodletting"       },
            { "true_grit",      "true_grit"          },
            // Common Power
            { "inflame",        "inflame"            },
            { "metallicize",    "stone_armor"        },   // 防御异能 fallback
            // Uncommon Attack
            { "carnage",        "vicious"            },
            { "dropkick",       "stomp"              },
            { "pummel",         "one_two_punch"      },
            // Uncommon Skill
            { "shockwave",      "whirlwind"          },
            { "power_through",  "unmovable"          },
            { "second_wind",    "second_wind"        },
            // Rare
            { "heavy_blade",    "tear_asunder"       },
            { "bludgeon",       "bludgeon"           },
            { "barricade",      "barricade"          },
        };

        private const string IroncladPortraitDir =
            "Assets/Resources/images/packed/card_portraits/ironclad";

        // ── 敌人 ID → 图片文件名（无扩展名）────────────────────────────────
        // 路径基准：Assets/Resources/images/monsters/
        private static readonly Dictionary<string, string> EnemySpriteMap = new()
        {
            // 普通敌人
            { "cultist",       "skulkling_colomy"          },
            { "jaw_worm",      "mad_crab"                  },
            { "louse_red",     "battle_friend_v1"          },
            // 精英敌人
            { "gremlin_nob",   "battle_friend_v2"          },
            { "blue_slaver",   "battle_friend_v3"          },
            // Boss
            { "the_guardian",  "the_adversary_placeholder" },
        };

        private const string MonsterDir = "Assets/Resources/images/monsters";

        // ── 遗物 ID → 图片文件名（无扩展名）────────────────────────────────
        // 路径基准：Assets/Resources/images/relics/
        private static readonly Dictionary<string, string> RelicSpriteMap = new()
        {
            { "burning_sword",  "everburning_effigy"  },
            { "stone_skin",     "oddly_smooth_stone"  },
            { "vampiric_fang",  "darkstone_periapt"   },
            { "lucky_coin",     "old_coin"             },
            { "ancient_coin",   "seal_of_gold"         },
            { "energy_crystal", "prismatic_gem"        },
            { "golden_shield",  "parrying_shield"      },
            { "war_drum",       "war_hammer"           },
            { "poison_vial",    "blood_vial"           },
            { "ritual_dagger",  "parrying_dagger"      },
        };

        private const string RelicDir = "Assets/Resources/images/relics";

        [MenuItem("SlayClone/分配图片资源")]
        public static void AssignSprites()
        {
            int cardCount  = AssignCardSprites();
            int enemyCount = AssignEnemySprites();
            int relicCount = AssignRelicSprites();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[SpriteAssigner] 完成：卡牌 {cardCount} 张，敌人 {enemyCount} 个，遗物 {relicCount} 个 图片已分配");
        }

        // ── 卡牌 ──────────────────────────────────────────────────────────

        private static int AssignCardSprites()
        {
            var guids = AssetDatabase.FindAssets("t:CardData", new[] { "Assets/Resources/Cards" });
            int count = 0;

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var card = AssetDatabase.LoadAssetAtPath<CardData>(path);
                if (card == null) continue;

                // 升级卡（_plus 后缀）复用原版图片
                var lookupId = card.CardId.EndsWith("_plus")
                    ? card.CardId[..^5]   // strip "_plus"
                    : card.CardId;

                if (!CardSpriteMap.TryGetValue(lookupId, out var imgName)) continue;

                var spritePath = $"{IroncladPortraitDir}/{imgName}.png";
                var sprite     = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                if (sprite == null)
                {
                    Debug.LogWarning($"[SpriteAssigner] 找不到卡牌图片: {spritePath}");
                    continue;
                }

                card.Artwork = sprite;
                EditorUtility.SetDirty(card);
                count++;
            }

            return count;
        }

        // ── 敌人 ──────────────────────────────────────────────────────────

        private static int AssignEnemySprites()
        {
            var guids = AssetDatabase.FindAssets("t:EnemyData", new[] { "Assets/Resources/Enemies" });
            int count = 0;

            foreach (var guid in guids)
            {
                var path  = AssetDatabase.GUIDToAssetPath(guid);
                var enemy = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
                if (enemy == null) continue;

                if (!EnemySpriteMap.TryGetValue(enemy.EnemyId, out var imgName)) continue;

                var spritePath = $"{MonsterDir}/{imgName}.png";
                var sprite     = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                if (sprite == null)
                {
                    Debug.LogWarning($"[SpriteAssigner] 找不到怪物图片: {spritePath}");
                    continue;
                }

                enemy.Portrait = sprite;
                EditorUtility.SetDirty(enemy);
                count++;
            }

            return count;
        }

        // ── 遗物 ──────────────────────────────────────────────────────────

        private static int AssignRelicSprites()
        {
            var guids = AssetDatabase.FindAssets("t:RelicData", new[] { "Assets/Resources/Relics" });
            int count = 0;

            foreach (var guid in guids)
            {
                var path  = AssetDatabase.GUIDToAssetPath(guid);
                var relic = AssetDatabase.LoadAssetAtPath<RelicData>(path);
                if (relic == null) continue;

                if (!RelicSpriteMap.TryGetValue(relic.RelicId, out var imgName)) continue;

                var spritePath = $"{RelicDir}/{imgName}.png";
                var sprite     = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                if (sprite == null)
                {
                    Debug.LogWarning($"[SpriteAssigner] 找不到遗物图片: {spritePath}");
                    continue;
                }

                relic.Icon = sprite;
                EditorUtility.SetDirty(relic);
                count++;
            }

            return count;
        }
    }
}
#endif
