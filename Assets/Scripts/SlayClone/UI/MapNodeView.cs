using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using SlayClone.Data;

namespace SlayClone.UI
{
    public class MapNodeView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public Image Background;
        public Image Highlight;
        public TextMeshProUGUI IconText;
        public TextMeshProUGUI TypeLabel;

        public MapNode Node { get; private set; }

        private System.Action<MapNode> _onClick;
        private bool _accessible;

        private static readonly Color[] NodeColors =
        {
            new(0.75f, 0.18f, 0.18f),  // Combat
            new(0.55f, 0.15f, 0.75f),  // Elite
            new(0.15f, 0.65f, 0.25f),  // Rest
            new(0.75f, 0.65f, 0.1f),   // Shop
            new(0.15f, 0.45f, 0.85f),  // Event
            new(0.4f,  0.02f, 0.02f),  // Boss
        };

        private static readonly string[] NodeIcons  = { "⚔", "★", "床", "$", "?", "☠" };
        private static readonly string[] NodeLabels = { "战斗", "精英", "休息", "商店", "事件", "Boss" };

        public void Setup(MapNode node, bool accessible, System.Action<MapNode> onClick)
        {
            Node        = node;
            _accessible = accessible;
            _onClick    = onClick;

            int idx   = (int)node.Type;
            var color = idx < NodeColors.Length ? NodeColors[idx] : Color.gray;

            if (Background) Background.color = accessible ? color : color * 0.35f;
            if (IconText)   IconText.text     = idx < NodeIcons.Length  ? NodeIcons[idx]  : "?";
            if (TypeLabel)  TypeLabel.text    = node.Completed ? "✓"
                                              : idx < NodeLabels.Length ? NodeLabels[idx] : "";
            if (TypeLabel)  TypeLabel.color   = accessible ? Color.white : new Color(0.5f, 0.5f, 0.5f);
            if (Highlight)  Highlight.gameObject.SetActive(false);
        }

        public void OnPointerEnter(PointerEventData _)
        {
            if (_accessible && Highlight) Highlight.gameObject.SetActive(true);
        }

        public void OnPointerExit(PointerEventData _)
        {
            if (Highlight) Highlight.gameObject.SetActive(false);
        }

        public void OnPointerClick(PointerEventData _)
        {
            if (_accessible) _onClick?.Invoke(Node);
        }
    }
}
