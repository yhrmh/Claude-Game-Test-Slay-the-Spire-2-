using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Relic;

namespace SlayClone.UI
{
    public class RelicHUDView : MonoBehaviour
    {
        [Header("遗物图标容器")]
        public Transform IconContainer;

        [Header("图标预制体（可选，无则自动生成）")]
        public GameObject RelicIconPrefab;

        // 运行时 fallback：relic ID → Resources 路径（无扩展名）
        private static readonly Dictionary<string, string> RuntimeSpritePaths = new()
        {
            { "burning_sword",  "images/relics/everburning_effigy" },
            { "stone_skin",     "images/relics/oddly_smooth_stone"  },
            { "vampiric_fang",  "images/relics/darkstone_periapt"   },
            { "lucky_coin",     "images/relics/old_coin"            },
            { "ancient_coin",   "images/relics/seal_of_gold"        },
            { "energy_crystal", "images/relics/prismatic_gem"       },
            { "golden_shield",  "images/relics/parrying_shield"     },
            { "war_drum",       "images/relics/war_hammer"          },
            { "poison_vial",    "images/relics/blood_vial"          },
            { "ritual_dagger",  "images/relics/parrying_dagger"     },
        };

        private RelicManager _relicManager;
        private readonly List<GameObject> _icons = new();

        public void Setup(RelicManager rm)
        {
            _relicManager = rm;
            Refresh();
            rm.OnRelicsChanged += Refresh;
        }

        private void OnDestroy()
        {
            if (_relicManager != null)
                _relicManager.OnRelicsChanged -= Refresh;
        }

        private void Refresh()
        {
            if (IconContainer == null) return;

            foreach (var icon in _icons)
                if (icon != null) Destroy(icon);
            _icons.Clear();

            if (_relicManager == null) return;

            foreach (var relic in _relicManager.Relics)
                _icons.Add(CreateIcon(relic.Data));
        }

        private GameObject CreateIcon(RelicData data)
        {
            GameObject go;
            if (RelicIconPrefab != null)
            {
                go = Instantiate(RelicIconPrefab, IconContainer);
            }
            else
            {
                go = new GameObject(data.RelicId);
                go.transform.SetParent(IconContainer, false);

                var rt = go.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(48f, 48f);

                var img = go.AddComponent<Image>();
                img.color = RelicRarityColor(data.Rarity);

                // 优先用 ScriptableObject 上已赋值的 Icon，fallback 走 Resources
                var sprite = data.Icon;
                if (sprite == null && RuntimeSpritePaths.TryGetValue(data.RelicId, out var path))
                    sprite = Resources.Load<Sprite>(path);

                if (sprite != null)
                {
                    img.sprite = sprite;
                    img.color  = Color.white;   // 有图就不染色
                }

                var labelGo = new GameObject("Label");
                labelGo.transform.SetParent(go.transform, false);
                var labelRt = labelGo.AddComponent<RectTransform>();
                labelRt.anchorMin = Vector2.zero;
                labelRt.anchorMax = Vector2.one;
                labelRt.offsetMin = labelRt.offsetMax = Vector2.zero;
                var tmp = labelGo.AddComponent<TextMeshProUGUI>();
                tmp.text      = sprite == null ? data.RelicName : string.Empty;
                tmp.fontSize  = 9;
                tmp.color     = Color.white;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.enableWordWrapping = true;
            }

            var tooltip = go.AddComponent<RelicTooltipTrigger>();
            tooltip.Data = data;

            return go;
        }

        private static Color RelicRarityColor(RelicRarity rarity) => rarity switch
        {
            RelicRarity.Common   => new Color(0.6f, 0.6f, 0.6f),
            RelicRarity.Uncommon => new Color(0.2f, 0.6f, 0.2f),
            RelicRarity.Rare     => new Color(0.2f, 0.4f, 0.9f),
            RelicRarity.Boss     => new Color(0.7f, 0.2f, 0.8f),
            _                    => new Color(0.4f, 0.4f, 0.4f)
        };
    }

    public class RelicTooltipTrigger : MonoBehaviour,
        UnityEngine.EventSystems.IPointerEnterHandler,
        UnityEngine.EventSystems.IPointerExitHandler
    {
        public RelicData Data;

        public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData _)
        {
            if (Data != null)
                Debug.Log($"[遗物] {Data.RelicName}：{Data.Description}");
        }

        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData _) { }
    }
}
