using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

namespace SlayClone.UI
{
    // 悬停时显示 Buff 说明，Phase 1 仅做占位，后续实现 Tooltip 弹窗
    public class BuffTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public BuffId BuffId;

        private static readonly string[] Descriptions =
        {
            "力量：提升攻击伤害",
            "灵巧：提升格挡值",
            "易伤：受到伤害 ×1.5，每回合 -1 层",
            "虚弱：造成伤害 ×0.75，每回合 -1 层",
            "虚弱(脆弱)：格挡减少 ×0.75，每回合 -1 层",
            "中毒：每回合受到等量伤害并 -1 层",
            "灼烧：每回合受到 1 点伤害",
            "荆棘：受到攻击时反弹伤害",
            "仪式：每回合获得力量",
        };

        public void OnPointerEnter(PointerEventData _)
        {
            int idx = (int)BuffId;
            if (idx < Descriptions.Length)
                Debug.Log($"[Buff] {BuffId}: {Descriptions[idx]}");
        }

        public void OnPointerExit(PointerEventData _) { }
    }
}
