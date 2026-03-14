#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class MapSceneSetup
    {
        [MenuItem("SlayClone/设置地图界面")]
        public static void SetupMapScene()
        {
            const string scenePath = "Assets/slay.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("未找到 Canvas"); return; }

            EnsureMapLayer(canvas);
            EnsureMapNodePrefab();
            EnsureMapSystem(canvas);

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 地图界面设置完成");
        }

        [MenuItem("SlayClone/修复 MapNodeView Prefab（点击失效时用）")]
        public static void RebuildMapNodePrefab()
        {
            const string path = "Assets/Resources/Prefabs/MapNodeView.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
                Debug.Log("[MapSceneSetup] 删除旧 prefab，准备重建");
            }
            EnsureMapNodePrefab();
            AssetDatabase.Refresh();
            Debug.Log("[MapSceneSetup] MapNodeView.prefab 重建完成");
        }

        // ── MapLayer ──────────────────────────────────────────────────────────

        private static void EnsureMapLayer(Canvas canvas)
        {
            var mapLayer = canvas.transform.Find("MapLayer")?.gameObject;
            if (mapLayer == null)
            {
                mapLayer = new GameObject("MapLayer");
                mapLayer.transform.SetParent(canvas.transform, false);
                var rt = mapLayer.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }

            // 深色背景
            var bg = GetOrCreate(mapLayer.transform, "Background");
            {
                var rt = bg.GetComponent<RectTransform>();
                if (rt == null) rt = bg.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                var img = bg.GetComponent<Image>();
                if (img == null) img = bg.AddComponent<Image>();
                img.color = new Color(0.07f, 0.07f, 0.12f, 1f);
            }

            // 标题
            var title = GetOrCreate(mapLayer.transform, "TitleText");
            {
                var rt = title.GetComponent<RectTransform>();
                if (rt == null) rt = title.AddComponent<RectTransform>();
                rt.anchorMin        = new Vector2(0f, 0.9f);
                rt.anchorMax        = new Vector2(1f, 1f);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                var tmp = title.GetComponent<TextMeshProUGUI>();
                if (tmp == null) tmp = title.AddComponent<TextMeshProUGUI>();
                tmp.text      = "选择路线";
                tmp.fontSize  = 36;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color     = Color.white;
                SlayEditorUtils.ApplyFont(tmp);
            }

            // ── 右上角遗物栏 ──────────────────────────────────────────────────
            var relicHudGo = GetOrCreate(mapLayer.transform, "RelicHUDRow");
            {
                var rt = relicHudGo.GetComponent<RectTransform>();
                if (rt == null) rt = relicHudGo.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.55f, 0.88f);
                rt.anchorMax = new Vector2(1f,    1f);
                rt.offsetMin = new Vector2(-8f,  -4f);
                rt.offsetMax = new Vector2(-8f,  -4f);

                if (relicHudGo.GetComponent<HorizontalLayoutGroup>() == null)
                {
                    var hlg = relicHudGo.AddComponent<HorizontalLayoutGroup>();
                    hlg.childAlignment       = TextAnchor.MiddleRight;
                    hlg.spacing              = 6f;
                    hlg.childForceExpandWidth  = false;
                    hlg.childForceExpandHeight = false;
                    hlg.reverseArrangement   = true;
                    hlg.padding              = new RectOffset(0, 8, 0, 0);
                }

                var hudView = relicHudGo.GetComponent<RelicHUDView>();
                if (hudView == null) hudView = relicHudGo.AddComponent<RelicHUDView>();
                hudView.IconContainer = relicHudGo.transform;
            }

            // ── 查看卡组按钮（左下角）────────────────────────────────────────
            var deckBtnGo = GetOrCreate(mapLayer.transform, "ViewDeckButton");
            {
                var rt = deckBtnGo.GetComponent<RectTransform>();
                if (rt == null) rt = deckBtnGo.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f,   0f);
                rt.anchorMax = new Vector2(0.2f, 0.07f);
                rt.offsetMin = new Vector2(12f, 12f);
                rt.offsetMax = new Vector2(-4f, -4f);

                var img = deckBtnGo.GetComponent<Image>();
                if (img == null) img = deckBtnGo.AddComponent<Image>();
                img.color = new Color(0.22f, 0.18f, 0.32f, 1f);

                if (deckBtnGo.GetComponent<Button>() == null)
                    deckBtnGo.AddComponent<Button>();

                var labelGo = GetOrCreate(deckBtnGo.transform, "Label");
                var lRt = labelGo.GetComponent<RectTransform>();
                lRt.anchorMin = Vector2.zero;
                lRt.anchorMax = Vector2.one;
                lRt.offsetMin = lRt.offsetMax = Vector2.zero;
                var lTmp = labelGo.GetComponent<TextMeshProUGUI>();
                if (lTmp == null) lTmp = labelGo.AddComponent<TextMeshProUGUI>();
                lTmp.text      = "查看卡组";
                lTmp.fontSize  = 18;
                lTmp.alignment = TextAlignmentOptions.Center;
                lTmp.color     = Color.white;
                SlayEditorUtils.ApplyFont(lTmp);
            }

            // ── 查看卡组全屏面板 ──────────────────────────────────────────────
            var deckPanelGo = GetOrCreate(mapLayer.transform, "DeckViewPanel");
            {
                var rt = deckPanelGo.GetComponent<RectTransform>();
                if (rt == null) rt = deckPanelGo.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;

                // 半透明遮罩
                var overlay = deckPanelGo.GetComponent<Image>();
                if (overlay == null) overlay = deckPanelGo.AddComponent<Image>();
                overlay.color = new Color(0f, 0f, 0f, 0.75f);

                // 内容框
                var boxGo = GetOrCreate(deckPanelGo.transform, "ContentBox");
                var boxRt = boxGo.GetComponent<RectTransform>();
                boxRt.anchorMin = new Vector2(0.25f, 0.05f);
                boxRt.anchorMax = new Vector2(0.75f, 0.95f);
                boxRt.offsetMin = boxRt.offsetMax = Vector2.zero;
                var boxImg = boxGo.GetComponent<Image>();
                if (boxImg == null) boxImg = boxGo.AddComponent<Image>();
                boxImg.color = new Color(0.1f, 0.08f, 0.15f, 1f);

                // 标题
                var titleGo = GetOrCreate(boxGo.transform, "Title");
                var titleRt = titleGo.GetComponent<RectTransform>();
                titleRt.anchorMin = new Vector2(0f, 0.91f);
                titleRt.anchorMax = new Vector2(1f, 1f);
                titleRt.offsetMin = titleRt.offsetMax = Vector2.zero;
                var titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
                if (titleTmp == null) titleTmp = titleGo.AddComponent<TextMeshProUGUI>();
                titleTmp.text      = "当前卡组";
                titleTmp.fontSize  = 26;
                titleTmp.alignment = TextAlignmentOptions.Center;
                titleTmp.color     = Color.white;
                SlayEditorUtils.ApplyFont(titleTmp);

                // 关闭按钮
                var closeBtnGo = GetOrCreate(boxGo.transform, "CloseButton");
                var closeBtnRt = closeBtnGo.GetComponent<RectTransform>();
                closeBtnRt.anchorMin = new Vector2(0.75f, 0.92f);
                closeBtnRt.anchorMax = new Vector2(0.98f, 0.99f);
                closeBtnRt.offsetMin = closeBtnRt.offsetMax = Vector2.zero;
                var closeBtnImg = closeBtnGo.GetComponent<Image>();
                if (closeBtnImg == null) closeBtnImg = closeBtnGo.AddComponent<Image>();
                closeBtnImg.color = new Color(0.5f, 0.15f, 0.15f, 1f);
                if (closeBtnGo.GetComponent<Button>() == null)
                    closeBtnGo.AddComponent<Button>();
                var closeLabelGo = GetOrCreate(closeBtnGo.transform, "Label");
                var clRt = closeLabelGo.GetComponent<RectTransform>();
                clRt.anchorMin = Vector2.zero; clRt.anchorMax = Vector2.one;
                clRt.offsetMin = clRt.offsetMax = Vector2.zero;
                var clTmp = closeLabelGo.GetComponent<TextMeshProUGUI>();
                if (clTmp == null) clTmp = closeLabelGo.AddComponent<TextMeshProUGUI>();
                clTmp.text = "关闭"; clTmp.fontSize = 18;
                clTmp.alignment = TextAlignmentOptions.Center;
                clTmp.color = Color.white;
                SlayEditorUtils.ApplyFont(clTmp);

                // ScrollRect
                var scrollGo = GetOrCreate(boxGo.transform, "Scroll");
                var scrollRt = scrollGo.GetComponent<RectTransform>();
                scrollRt.anchorMin = new Vector2(0f, 0.01f);
                scrollRt.anchorMax = new Vector2(1f, 0.91f);
                scrollRt.offsetMin = new Vector2(8f, 4f);
                scrollRt.offsetMax = new Vector2(-8f, 0f);
                var sr = scrollGo.GetComponent<ScrollRect>();
                if (sr == null) sr = scrollGo.AddComponent<ScrollRect>();
                sr.horizontal = false;
                sr.vertical   = true;

                var vpGo = GetOrCreate(scrollGo.transform, "Viewport");
                var vpRt = vpGo.GetComponent<RectTransform>();
                vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one;
                vpRt.offsetMin = vpRt.offsetMax = Vector2.zero;
                var vpImg = vpGo.GetComponent<Image>();
                if (vpImg == null) vpImg = vpGo.AddComponent<Image>();
                vpImg.color = new Color(0f, 0f, 0f, 0.01f);
                var mask = vpGo.GetComponent<Mask>();
                if (mask == null) mask = vpGo.AddComponent<Mask>();
                mask.showMaskGraphic = false;
                sr.viewport = vpRt;

                var contentGo = GetOrCreate(vpGo.transform, "Content");
                var contentRt = contentGo.GetComponent<RectTransform>();
                contentRt.anchorMin = new Vector2(0f, 1f);
                contentRt.anchorMax = new Vector2(1f, 1f);
                contentRt.pivot     = new Vector2(0.5f, 1f);
                contentRt.offsetMin = contentRt.offsetMax = Vector2.zero;
                var vlg = contentGo.GetComponent<VerticalLayoutGroup>();
                if (vlg == null) vlg = contentGo.AddComponent<VerticalLayoutGroup>();
                vlg.spacing = 3f;
                vlg.childForceExpandWidth  = true;
                vlg.childForceExpandHeight = false;
                vlg.padding = new RectOffset(4, 4, 4, 4);
                var csf = contentGo.GetComponent<ContentSizeFitter>();
                if (csf == null) csf = contentGo.AddComponent<ContentSizeFitter>();
                csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                sr.content = contentRt;

                // DeckViewPanel 组件
                var dvp = deckPanelGo.GetComponent<DeckViewPanel>();
                if (dvp == null) dvp = deckPanelGo.AddComponent<DeckViewPanel>();
                dvp.Panel           = deckPanelGo;
                dvp.CardListContent = contentGo.transform;
                dvp.CloseButton     = closeBtnGo.GetComponent<Button>();
                dvp.TitleText       = titleTmp;

                deckPanelGo.SetActive(false);
            }

            // 滚动区域
            var scrollArea = GetOrCreate(mapLayer.transform, "ScrollArea");
            {
                var rt = scrollArea.GetComponent<RectTransform>();
                if (rt == null) rt = scrollArea.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.1f, 0.05f);
                rt.anchorMax = new Vector2(0.9f, 0.90f);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
            }

            var lineContainer = GetOrCreate(scrollArea.transform, "LineContainer");
            {
                var rt = lineContainer.GetComponent<RectTransform>();
                if (rt == null) rt = lineContainer.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
            }

            var nodeContainer = GetOrCreate(scrollArea.transform, "NodeContainer");
            {
                var rt = nodeContainer.GetComponent<RectTransform>();
                if (rt == null) rt = nodeContainer.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
            }

            // MapView 组件
            var mv = mapLayer.GetComponent<MapView>();
            if (mv == null) mv = mapLayer.AddComponent<MapView>();
            mv.NodeContainer = nodeContainer.GetComponent<RectTransform>();
            mv.LineContainer = lineContainer.GetComponent<RectTransform>();

            // GameManager 引用
            var gm = Object.FindObjectOfType<GameManager>();
            if (gm != null) gm.MapLayer = mapLayer;

            mapLayer.SetActive(false);
            Debug.Log("[MapSceneSetup] MapLayer 创建完成");
        }

        // ── MapSystem GameObject ──────────────────────────────────────────────

        private static void EnsureMapSystem(Canvas canvas)
        {
            // 找或建 Systems 父节点（复用已有）
            var systemsGo = GameObject.Find("Systems");
            if (systemsGo == null)
            {
                systemsGo = new GameObject("Systems");
            }

            var mapLayerGo = canvas.transform.Find("MapLayer")?.gameObject;

            var mmGo = systemsGo.transform.Find("MapSystem")?.gameObject;
            if (mmGo == null)
            {
                mmGo = new GameObject("MapSystem");
                mmGo.transform.SetParent(systemsGo.transform, false);
            }

            var mm = mmGo.GetComponent<MapManager>();
            if (mm == null) mm = mmGo.AddComponent<MapManager>();
            if (mapLayerGo != null)
            {
                mm.MapView        = mapLayerGo.GetComponent<MapView>();
                mm.RelicHUD       = mapLayerGo.transform.Find("RelicHUDRow")?.GetComponent<RelicHUDView>();
                mm.DeckPanel      = mapLayerGo.transform.Find("DeckViewPanel")?.GetComponent<DeckViewPanel>();
                mm.ViewDeckButton = mapLayerGo.transform.Find("ViewDeckButton")?.GetComponent<UnityEngine.UI.Button>();
            }

            Debug.Log("[MapSceneSetup] MapSystem 创建完成");
        }

        // ── MapNode Prefab ────────────────────────────────────────────────────

        private static void EnsureMapNodePrefab()
        {
            const string path = "Assets/Resources/Prefabs/MapNodeView.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            {
                Debug.Log("[MapSceneSetup] MapNodeView.prefab 已存在，跳过");
                return;
            }

            System.IO.Directory.CreateDirectory("Assets/Resources/Prefabs");

            var root = new GameObject("MapNodeView");
            // RectTransform 必须在 root 上，MapView.BuildMap() 依赖它定位节点。
            // 原来是 Canvas 顺带添加的，删掉 Canvas 后需要手动加。
            root.AddComponent<RectTransform>();

            // Background
            var bg    = new GameObject("Background");
            bg.transform.SetParent(root.transform, false);
            var bgImg = bg.AddComponent<Image>();
            bgImg.color = Color.gray;
            var bgRt  = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = bgRt.offsetMax = Vector2.zero;

            // Highlight
            var hl    = new GameObject("Highlight");
            hl.transform.SetParent(root.transform, false);
            var hlImg = hl.AddComponent<Image>();
            hlImg.color = new Color(1f, 1f, 1f, 0.35f);
            var hlRt  = hl.GetComponent<RectTransform>();
            hlRt.anchorMin = Vector2.zero;
            hlRt.anchorMax = Vector2.one;
            hlRt.offsetMin = hlRt.offsetMax = Vector2.zero;
            hl.SetActive(false);

            // IconText
            var iconGo  = new GameObject("IconText");
            iconGo.transform.SetParent(root.transform, false);
            var iconTmp = iconGo.AddComponent<TextMeshProUGUI>();
            iconTmp.text      = "⚔";
            iconTmp.fontSize  = 22;
            iconTmp.alignment = TextAlignmentOptions.Center;
            iconTmp.color     = Color.white;
            SlayEditorUtils.ApplyFont(iconTmp);
            var iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin        = new Vector2(0f, 0.4f);
            iconRt.anchorMax        = Vector2.one;
            iconRt.offsetMin = iconRt.offsetMax = Vector2.zero;

            // TypeLabel
            var labelGo  = new GameObject("TypeLabel");
            labelGo.transform.SetParent(root.transform, false);
            var labelTmp = labelGo.AddComponent<TextMeshProUGUI>();
            labelTmp.text      = "战斗";
            labelTmp.fontSize  = 12;
            labelTmp.alignment = TextAlignmentOptions.Center;
            labelTmp.color     = Color.white;
            SlayEditorUtils.ApplyFont(labelTmp);
            var labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.anchorMin        = Vector2.zero;
            labelRt.anchorMax        = new Vector2(1f, 0.4f);
            labelRt.offsetMin = labelRt.offsetMax = Vector2.zero;

            // MapNodeView component
            var view         = root.AddComponent<MapNodeView>();
            view.Background  = bgImg;
            view.Highlight   = hlImg;
            view.IconText    = iconTmp;
            view.TypeLabel   = labelTmp;
            // 不加 Canvas/GraphicRaycaster：父 Canvas 的 GR 负责 raycast，
            // IPointerClickHandler 通过事件冒泡从子 Image 传到 MapNodeView。
            // 加了 Canvas（尤其 WorldSpace 模式）反而会让点击全部失效。

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);

            Debug.Log($"[MapSceneSetup] MapNodeView.prefab 创建完成: {path}");
        }

        // ── Helper ────────────────────────────────────────────────────────────

        private static GameObject GetOrCreate(Transform parent, string name)
        {
            var t = parent.Find(name);
            if (t != null) return t.gameObject;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            return go;
        }
    }
}
#endif
