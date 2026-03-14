using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;

namespace SlayClone.UI
{
    public class MapView : MonoBehaviour
    {
        public static MapView Instance { get; private set; }

        [Header("UI 引用")]
        public RectTransform NodeContainer;
        public RectTransform LineContainer;
        public GameObject MapNodePrefab;

        [Header("布局")]
        public float FloorHeight = 80f;
        public float ColWidth    = 120f;
        public float NodeSize    = 60f;

        private MapData _data;
        private System.Action<MapNode> _onNodeClick;
        private readonly Dictionary<string, MapNodeView> _nodeViews = new();

        private void Awake() => Instance = this;

        public void BuildMap(MapData data, System.Action<MapNode> onNodeClick)
        {
            _data        = data;
            _onNodeClick = onNodeClick;
            _nodeViews.Clear();

            foreach (Transform t in NodeContainer) Destroy(t.gameObject);
            foreach (Transform t in LineContainer)  Destroy(t.gameObject);

            if (MapNodePrefab == null)
                MapNodePrefab = Resources.Load<GameObject>("Prefabs/MapNodeView");
            if (MapNodePrefab == null) { Debug.LogError("[MapView] 找不到 MapNodeView prefab"); return; }

            // 计算布局中心偏移，使地图垂直居中
            float totalH = (_data.TotalFloors - 1) * FloorHeight;
            float baseY  = -totalH * 0.5f;

            foreach (var node in data.Nodes)
            {
                var go = Instantiate(MapNodePrefab, NodeContainer);

                // 清除 prefab 上可能残留的 Canvas/GraphicRaycaster：
                // 嵌套 Canvas（尤其 WorldSpace 模式）会导致父 Canvas GR 无法 raycast 到节点。
                var nodeCanvas = go.GetComponent<Canvas>();
                if (nodeCanvas != null)
                {
                    var gr = go.GetComponent<UnityEngine.UI.GraphicRaycaster>();
                    if (gr != null) Destroy(gr);
                    Destroy(nodeCanvas);
                }

                var rt = go.GetComponent<RectTransform>();

                // Column 0/1/2 均匀居中排列，以列数中点为轴对称
                float colCount = 3f;
                float x = (node.Column - (colCount - 1) * 0.5f) * ColWidth;
                float y = baseY + node.Floor * FloorHeight;
                rt.anchoredPosition = new Vector2(x, y);
                rt.sizeDelta = Vector2.one * NodeSize;

                bool accessible = IsAccessible(node, data);
                var view = go.GetComponent<MapNodeView>();
                view.Setup(node, accessible, onNodeClick);
                _nodeViews[node.Id] = view;
            }

            DrawLines(data, baseY);
        }

        public void RefreshAccessibility(MapData data)
        {
            _data = data;
            foreach (var node in data.Nodes)
            {
                if (_nodeViews.TryGetValue(node.Id, out var view))
                    view.Setup(node, IsAccessible(node, data), _onNodeClick);
            }
        }

        private static bool IsAccessible(MapNode node, MapData data)
        {
            // 还没走过任何节点 → 第一层全部可走
            if (string.IsNullOrEmpty(data.CurrentNodeId))
                return node.Floor == 0;

            // 当前节点的 NextIds 里的节点可走
            var current = data.Nodes.Find(n => n.Id == data.CurrentNodeId);
            if (current == null) return false;
            return current.NextIds.Contains(node.Id);
        }

        private void DrawLines(MapData data, float baseY)
        {
            var nodeMap = new Dictionary<string, MapNode>();
            foreach (var n in data.Nodes) nodeMap[n.Id] = n;

            float colCount = 3f;
            foreach (var node in data.Nodes)
            {
                foreach (var nextId in node.NextIds)
                {
                    if (!nodeMap.TryGetValue(nextId, out var next)) continue;

                    float x0 = (node.Column - (colCount - 1) * 0.5f) * ColWidth;
                    float y0 = baseY + node.Floor * FloorHeight;
                    float x1 = (next.Column - (colCount - 1) * 0.5f) * ColWidth;
                    float y1 = baseY + next.Floor * FloorHeight;

                    CreateLine(new Vector2(x0, y0), new Vector2(x1, y1));
                }
            }
        }

        private void CreateLine(Vector2 from, Vector2 to)
        {
            var go = new GameObject("Line", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(LineContainer, false);

            var img = go.GetComponent<Image>();
            img.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);

            var rt  = go.GetComponent<RectTransform>();
            var dir = to - from;
            rt.sizeDelta        = new Vector2(2f, dir.magnitude);
            rt.anchoredPosition = (from + to) * 0.5f;
            rt.localRotation    = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.up, dir));
        }
    }
}
