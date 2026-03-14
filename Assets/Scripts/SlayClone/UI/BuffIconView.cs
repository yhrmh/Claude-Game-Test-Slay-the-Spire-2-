using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlayClone.UI
{
    public class BuffIconView : MonoBehaviour
    {
        public Image Icon;
        public TextMeshProUGUI StackText;
        public TextMeshProUGUI BuffLabel;

        private static readonly Color[] BuffColors =
        {
            new(0.3f, 0.8f, 0.3f),   // Strength
            new(0.3f, 0.6f, 1.0f),   // Dexterity
            new(1.0f, 0.4f, 0.2f),   // Vulnerable
            new(0.7f, 0.7f, 0.2f),   // Weak
            new(0.8f, 0.5f, 0.2f),   // Frail
            new(0.5f, 0.9f, 0.2f),   // Poison
            new(1.0f, 0.3f, 0.1f),   // Burn
            new(0.6f, 0.6f, 0.6f),   // Thorns
            new(0.8f, 0.6f, 1.0f),   // Ritual
        };

        private static readonly string[] BuffShortNames =
            { "力", "敏", "易", "弱", "脆", "毒", "灼", "棘", "礼" };

        // Buff 图标 → Resources 路径（无扩展名），顺序对应 BuffId 枚举
        private static readonly string[] BuffSpritePaths =
        {
            "images/powers/strength_power",       // Strength
            "images/powers/dexterity_power",      // Dexterity
            "images/powers/vulnerable_power",     // Vulnerable
            "images/powers/weak_power",           // Weak
            "images/powers/frail_power",          // Frail
            "images/powers/poison_power",         // Poison
            "images/powers/flame_barrier_power",  // Burn（无专属图，用火焰屏障代替）
            "images/powers/thorns_power",         // Thorns
            "images/powers/ritual_power",         // Ritual
        };

        public void Setup(BuffId id, int stacks)
        {
            gameObject.SetActive(stacks > 0);
            int idx = (int)id;

            // 尝试加载图标，找不到退化为纯色方块
            Sprite spr = null;
            if (idx < BuffSpritePaths.Length)
                spr = Resources.Load<Sprite>(BuffSpritePaths[idx]);

            if (Icon)
            {
                if (spr != null)
                {
                    Icon.sprite = spr;
                    Icon.color  = Color.white;
                }
                else
                {
                    Icon.sprite = null;
                    Icon.color  = idx < BuffColors.Length ? BuffColors[idx] : Color.white;
                }
            }

            // 有图标时隐藏文字标签，避免重叠
            if (BuffLabel)
            {
                bool show = spr == null;
                BuffLabel.gameObject.SetActive(show);
                if (show)
                    BuffLabel.text = idx < BuffShortNames.Length ? BuffShortNames[idx] : "?";
            }

            if (StackText) StackText.text = stacks > 1 ? stacks.ToString() : string.Empty;

            var tooltip = GetComponent<BuffTooltip>();
            if (tooltip) tooltip.BuffId = id;
        }
    }
}

