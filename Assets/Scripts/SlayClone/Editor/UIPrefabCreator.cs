#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class UIPrefabCreator
    {
        private const string PrefabDir = "Assets/Resources/Prefabs";

        [MenuItem("SlayClone/创建 UI 预制体 (Card + Enemy)")]
        public static void CreateUIPrefabs()
        {
            EnsureDir("Assets/Resources");
            EnsureDir(PrefabDir);

            CreateCardPrefab();
            CreateEnemyPrefab();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[SlayClone] UI 预制体已生成 → {PrefabDir}");
        }

        // ── Card Prefab ───────────────────────────────────────────────

        private static void CreateCardPrefab()
        {
            var root = new GameObject("CardView");
            var rt   = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(160f, 240f);

            // Canvas（用于控制渲染层级）
            var canvas = root.AddComponent<Canvas>();
            canvas.overrideSorting = true;
            root.AddComponent<GraphicRaycaster>();

            var cv = root.AddComponent<CardView>();

            // Background
            var bg = CreateImage(root, "Background", Color.white);
            bg.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            bg.GetComponent<RectTransform>().anchorMax = Vector2.one;
            bg.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            bg.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            cv.Background = bg.GetComponent<Image>();

            // RarityBorder（略大于背景，作为边框）
            var border = CreateImage(root, "RarityBorder", Color.gray);
            var borderRt = border.GetComponent<RectTransform>();
            borderRt.anchorMin = Vector2.zero;
            borderRt.anchorMax = Vector2.one;
            borderRt.offsetMin = new Vector2(-3f, -3f);
            borderRt.offsetMax = new Vector2(3f, 3f);
            border.transform.SetSiblingIndex(0); // 置于最底层
            cv.RarityBorder = border.GetComponent<Image>();

            // Cost Circle
            var costBg = CreateImage(root, "CostCircle", new Color(0.15f, 0.15f, 0.6f));
            var costRt  = costBg.GetComponent<RectTransform>();
            costRt.anchorMin = new Vector2(0f, 1f);
            costRt.anchorMax = new Vector2(0f, 1f);
            costRt.pivot     = new Vector2(0.5f, 0.5f);
            costRt.sizeDelta = new Vector2(38f, 38f);
            costRt.anchoredPosition = new Vector2(22f, -22f);
            var costTmp = CreateTMP(costBg, "CostText", "1", 22);
            // 让文字填满 CostCircle，否则 sizeDelta 默认 (0,0) 文字不可见
            var costTextRt = costTmp.GetComponent<RectTransform>();
            costTextRt.anchorMin = Vector2.zero;
            costTextRt.anchorMax = Vector2.one;
            costTextRt.offsetMin = Vector2.zero;
            costTextRt.offsetMax = Vector2.zero;
            costTmp.fontStyle = TMPro.FontStyles.Bold;
            cv.CostText = costTmp;

            // Name Text
            var nameTmp = CreateTMP(root, "NameText", "卡牌名", 13);
            var nameRt  = nameTmp.GetComponent<RectTransform>();
            nameRt.anchorMin        = new Vector2(0f, 0.72f);
            nameRt.anchorMax        = new Vector2(1f, 0.88f);
            nameRt.offsetMin        = new Vector2(6f, 0f);
            nameRt.offsetMax        = new Vector2(-6f, 0f);
            cv.NameText = nameTmp;

            // Artwork placeholder
            var art   = CreateImage(root, "Artwork", new Color(0.3f, 0.3f, 0.4f));
            var artRt = art.GetComponent<RectTransform>();
            artRt.anchorMin = new Vector2(0.05f, 0.38f);
            artRt.anchorMax = new Vector2(0.95f, 0.72f);
            artRt.offsetMin = Vector2.zero;
            artRt.offsetMax = Vector2.zero;
            cv.Artwork = art.GetComponent<Image>();

            // Desc Text
            var descTmp = CreateTMP(root, "DescText", "描述", 10);
            var descRt  = descTmp.GetComponent<RectTransform>();
            descRt.anchorMin = new Vector2(0.05f, 0.04f);
            descRt.anchorMax = new Vector2(0.95f, 0.36f);
            descRt.offsetMin = Vector2.zero;
            descRt.offsetMax = Vector2.zero;
            descTmp.alignment       = TextAlignmentOptions.TopLeft;
            descTmp.enableWordWrapping = true;
            cv.DescText = descTmp;

            SavePrefab(root, "CardView");
        }

        // ── Enemy Prefab ──────────────────────────────────────────────

        private static void CreateEnemyPrefab()
        {
            var root = new GameObject("EnemyView");
            var rt   = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(180f, 280f);
            root.AddComponent<GraphicRaycaster>();

            var ev = root.AddComponent<EnemyView>();

            // 角色占位图
            var body = CreateImage(root, "Body", new Color(0.5f, 0.3f, 0.3f));
            var bodyRt = body.GetComponent<RectTransform>();
            bodyRt.anchorMin = new Vector2(0.1f, 0.3f);
            bodyRt.anchorMax = new Vector2(0.9f, 0.9f);
            bodyRt.offsetMin = Vector2.zero;
            bodyRt.offsetMax = Vector2.zero;

            // HP Bar
            var hpBar = CreateSlider(root, "HpBar");
            var hpRt  = ((RectTransform)hpBar.transform);
            hpRt.anchorMin        = new Vector2(0f, 0.22f);
            hpRt.anchorMax        = new Vector2(1f, 0.30f);
            hpRt.offsetMin        = new Vector2(4f, 0f);
            hpRt.offsetMax        = new Vector2(-4f, 0f);
            ev.HpBar = hpBar;

            // HP Text
            var hpTmp = CreateTMP(root, "HpText", "80/80", 11);
            var hpTmpRt = hpTmp.GetComponent<RectTransform>();
            hpTmpRt.anchorMin = new Vector2(0f, 0.22f);
            hpTmpRt.anchorMax = new Vector2(1f, 0.30f);
            hpTmpRt.offsetMin = Vector2.zero;
            hpTmpRt.offsetMax = Vector2.zero;
            hpTmp.alignment   = TextAlignmentOptions.Center;
            ev.HpText = hpTmp;

            // Block Icon（蓝色方块占位）
            var blockIcon = CreateImage(root, "BlockIcon", new Color(0.25f, 0.55f, 0.95f));
            var blockIconRt = blockIcon.GetComponent<RectTransform>();
            blockIconRt.anchorMin = new Vector2(0f, 0.13f);
            blockIconRt.anchorMax = new Vector2(0f, 0.21f);
            blockIconRt.pivot     = new Vector2(0f, 0.5f);
            blockIconRt.sizeDelta = new Vector2(24f, 0f);
            blockIconRt.anchoredPosition = new Vector2(4f, 0f);
            blockIcon.SetActive(false);
            ev.BlockIcon = blockIcon.GetComponent<Image>();

            // Block Text
            var blockTmp = CreateTMP(root, "BlockText", "0", 11);
            var blockRt  = blockTmp.GetComponent<RectTransform>();
            blockRt.anchorMin = new Vector2(0f, 0.13f);
            blockRt.anchorMax = new Vector2(0.5f, 0.21f);
            blockRt.offsetMin = new Vector2(30f, 0f);
            blockRt.offsetMax = Vector2.zero;
            blockTmp.alignment = TextAlignmentOptions.Left;
            blockTmp.color     = new Color(0.25f, 0.55f, 0.95f);
            blockTmp.gameObject.SetActive(false);
            ev.BlockText = blockTmp;

            // Intent Icon（彩色方块，颜色随意图类型变化）
            var intentIcon = CreateImage(root, "IntentIcon", new Color(0.9f, 0.25f, 0.2f));
            var intentIconRt = intentIcon.GetComponent<RectTransform>();
            intentIconRt.anchorMin = new Vector2(0f, 0.04f);
            intentIconRt.anchorMax = new Vector2(0f, 0.12f);
            intentIconRt.pivot     = new Vector2(0f, 0.5f);
            intentIconRt.sizeDelta = new Vector2(20f, 0f);
            intentIconRt.anchoredPosition = new Vector2(4f, 0f);
            ev.IntentIcon = intentIcon.GetComponent<Image>();

            // Intent Text
            var intentTmp = CreateTMP(root, "IntentText", "⚔ 8", 11);
            var intentRt  = intentTmp.GetComponent<RectTransform>();
            intentRt.anchorMin = new Vector2(0f, 0.04f);
            intentRt.anchorMax = new Vector2(1f, 0.12f);
            intentRt.offsetMin = new Vector2(28f, 0f);
            intentRt.offsetMax = Vector2.zero;
            intentTmp.alignment = TextAlignmentOptions.Left;
            intentTmp.color     = new Color(0.9f, 0.25f, 0.2f);
            ev.IntentText = intentTmp;

            // Buff Container（敌人身上的 buff 图标行）
            var buffContainer = new GameObject("BuffContainer");
            buffContainer.transform.SetParent(root.transform, false);
            var buffRt = buffContainer.AddComponent<RectTransform>();
            buffRt.anchorMin = new Vector2(0f, 0.91f);
            buffRt.anchorMax = new Vector2(1f, 1f);
            buffRt.offsetMin = Vector2.zero;
            buffRt.offsetMax = Vector2.zero;
            var hlg2 = buffContainer.AddComponent<HorizontalLayoutGroup>();
            hlg2.spacing               = 2f;
            hlg2.childForceExpandWidth  = false;
            hlg2.childForceExpandHeight = false;
            hlg2.childAlignment        = TextAnchor.MiddleCenter;
            ev.BuffContainer = buffContainer.transform;

            // Name Text（敌人名，放在 BuffContainer 下方）
            var nameTmp = CreateTMP(root, "NameText", "敌人名", 13);
            var nameRt  = nameTmp.GetComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0f, 0.82f);
            nameRt.anchorMax = new Vector2(1f, 0.91f);
            nameRt.offsetMin = Vector2.zero;
            nameRt.offsetMax = Vector2.zero;
            nameTmp.alignment = TextAlignmentOptions.Center;
            ev.NameText = nameTmp;

            // Highlight（点击目标高亮）
            var hl   = CreateImage(root, "Highlight", new Color(1f, 0.9f, 0.2f, 0.35f));
            var hlRt = hl.GetComponent<RectTransform>();
            hlRt.anchorMin = Vector2.zero;
            hlRt.anchorMax = Vector2.one;
            hlRt.offsetMin = Vector2.zero;
            hlRt.offsetMax = Vector2.zero;
            hl.SetActive(false);
            ev.Highlight = hl.GetComponent<Image>();

            SavePrefab(root, "EnemyView");
        }

        // ── 工具方法 ──────────────────────────────────────────────────

        private static GameObject CreateImage(GameObject parent, string name, Color color)
        {
            var go  = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            go.AddComponent<RectTransform>();
            return go;
        }

        private static TextMeshProUGUI CreateTMP(GameObject parent, string name, string text, int size)
        {
            var go  = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<RectTransform>();
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text     = text;
            tmp.fontSize = size;
            tmp.color    = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            SlayEditorUtils.ApplyFont(tmp);
            return tmp;
        }

        private static Slider CreateSlider(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(160f, 16f);
            var slider = go.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value    = 1f;

            // Background
            var bgGo = new GameObject("Background");
            bgGo.transform.SetParent(go.transform, false);
            var bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;
            var bgImg = bgGo.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f);

            // Fill Area + Fill
            var fillArea   = new GameObject("Fill Area");
            fillArea.transform.SetParent(go.transform, false);
            var fillAreaRt = fillArea.AddComponent<RectTransform>();
            fillAreaRt.anchorMin = Vector2.zero; fillAreaRt.anchorMax = Vector2.one;
            fillAreaRt.offsetMin = Vector2.zero; fillAreaRt.offsetMax = Vector2.zero;

            var fill   = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            var fillRt = fill.AddComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero; fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero; fillRt.offsetMax = Vector2.zero;
            var fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.8f, 0.15f, 0.15f);

            slider.fillRect = fillRt;
            return slider;
        }

        private static void SavePrefab(GameObject go, string fileName)
        {
            var path = $"{PrefabDir}/{fileName}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }

        private static void EnsureDir(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parts = path.Split('/');
                AssetDatabase.CreateFolder(string.Join("/", parts[..^1]), parts[^1]);
            }
        }
    }
}
#endif
