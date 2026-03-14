#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class HUDPrefabCreator
    {
        private const string Dir = "Assets/Resources/Prefabs";

        [MenuItem("SlayClone/创建 HUD 预制体")]
        public static void CreateHUDPrefabs()
        {
            EnsureDir("Assets/Resources");
            EnsureDir(Dir);

            CreatePlayerPanel();
            CreateBuffIconPrefab();
            CreateDeckStatusPrefab();
            CreateDamageNumberPrefab();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[SlayClone] HUD 预制体已生成 → {Dir}");
        }

        // ── PlayerPanel ───────────────────────────────────────────────

        private static void CreatePlayerPanel()
        {
            var root = MakeRect("PlayerPanel", 280f, 160f);

            // 背景
            var bg = MakeImage(root, "Background", new Color(0f, 0f, 0f, 0.65f));
            StretchFull(bg);

            var view = root.AddComponent<PlayerHUDView>();

            // HP
            var hpGroup = MakeRect(root, "HPGroup", 260f, 28f);
            Anchor(hpGroup, 0.5f, 0.72f);

            var hpBar = MakeSlider(hpGroup, "HpBar", new Color(0.8f, 0.15f, 0.15f));
            StretchFull(hpBar);
            view.HpBar = hpBar.GetComponent<Slider>();

            var hpText = MakeTMP(hpBar, "HpText", "80/80", 12, TextAlignmentOptions.Center);
            StretchFull(hpText);
            view.HpText = hpText.GetComponent<TextMeshProUGUI>();

            // Block
            var blockGroup = new GameObject("BlockGroup");
            blockGroup.transform.SetParent(root.transform, false);
            var blockRt = blockGroup.AddComponent<RectTransform>();
            blockRt.sizeDelta = new Vector2(80f, 36f);
            Anchor(blockGroup, 0.15f, 0.42f);
            blockGroup.SetActive(false);
            view.BlockGroup = blockGroup;

            MakeImage(blockGroup, "ShieldIcon", new Color(0.3f, 0.5f, 0.9f));
            var blockText = MakeTMP(blockGroup, "BlockText", "0", 16, TextAlignmentOptions.Center);
            StretchFull(blockText);
            view.BlockText = blockText.GetComponent<TextMeshProUGUI>();

            // Buff Container（水平布局）
            var buffContainer = MakeRect(root, "BuffContainer", 260f, 32f);
            Anchor(buffContainer, 0.5f, 0.14f);
            var hlg = buffContainer.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4f;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = false;
            view.BuffContainer = buffContainer.transform;
            // BuffIconPrefab 在外面单独创建后拖入

            Save(root, "PlayerPanel");
        }

        // ── BuffIcon ──────────────────────────────────────────────────

        private static void CreateBuffIconPrefab()
        {
            var root = MakeRect("BuffIconView", 32f, 32f);
            var img  = root.AddComponent<Image>();
            img.color = Color.green;

            root.AddComponent<BuffTooltip>();

            var bv  = root.AddComponent<BuffIconView>();
            bv.Icon = img;

            // 上半：buff 名称缩写
            var label = MakeTMP(root, "BuffLabel", "力", 10, TextAlignmentOptions.Center);
            var labelRt = label.GetComponent<RectTransform>();
            labelRt.anchorMin = new Vector2(0f, 0.5f);
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            bv.BuffLabel = label.GetComponent<TextMeshProUGUI>();

            // 下半：层数
            var text = MakeTMP(root, "StackText", "", 11, TextAlignmentOptions.BottomRight);
            var textRt = text.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = new Vector2(1f, 0.5f);
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            bv.StackText = text.GetComponent<TextMeshProUGUI>();

            Save(root, "BuffIconView");
        }

        // ── DeckStatus ────────────────────────────────────────────────

        private static void CreateDeckStatusPrefab()
        {
            var root = MakeRect("DeckStatusView", 160f, 50f);
            var ds   = root.AddComponent<DeckStatusView>();

            // 抽牌堆
            var drawBtn = MakeButton(root, "DrawBtn", new Color(0.2f, 0.3f, 0.5f), "15");
            var drawRt  = (RectTransform)drawBtn.transform;
            drawRt.sizeDelta        = new Vector2(70f, 44f);
            drawRt.anchoredPosition = new Vector2(-42f, 0f);
            ds.DrawButton = drawBtn.GetComponent<Button>();
            ds.DrawText   = drawBtn.GetComponentInChildren<TextMeshProUGUI>();

            // 弃牌堆
            var discardBtn = MakeButton(root, "DiscardBtn", new Color(0.4f, 0.2f, 0.2f), "0");
            var discardRt  = (RectTransform)discardBtn.transform;
            discardRt.sizeDelta        = new Vector2(70f, 44f);
            discardRt.anchoredPosition = new Vector2(42f, 0f);
            ds.DiscardButton = discardBtn.GetComponent<Button>();
            ds.DiscardText   = discardBtn.GetComponentInChildren<TextMeshProUGUI>();

            Save(root, "DeckStatusView");
        }

        private static void CreateDamageNumberPrefab()
        {
            var root = MakeRect("DamageNumber", 100f, 50f);
            var dn   = root.AddComponent<DamageNumber>();

            var tmp = MakeTMP(root, "Text", "10", 26, TextAlignmentOptions.Center);
            var t   = tmp.GetComponent<TextMeshProUGUI>();
            t.fontStyle = FontStyles.Bold;
            t.color     = new Color(1f, 0.3f, 0.2f);
            StretchFull(tmp);
            dn.Text = t;

            Save(root, "DamageNumber");
        }

        // ── 工具方法 ──────────────────────────────────────────────────

        private static GameObject MakeRect(string name, float w, float h)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(w, h);
            return go;
        }

        private static GameObject MakeRect(GameObject parent, string name, float w, float h)
        {
            var go = MakeRect(name, w, h);
            go.transform.SetParent(parent.transform, false);
            return go;
        }

        private static GameObject MakeImage(GameObject parent, string name, Color color)
        {
            var go  = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<RectTransform>();
            var img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private static GameObject MakeTMP(GameObject parent, string name, string text, int size,
            TextAlignmentOptions align)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<RectTransform>();
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text      = text;
            tmp.fontSize  = size;
            tmp.color     = Color.white;
            tmp.alignment = align;
            SlayEditorUtils.ApplyFont(tmp);
            return go;
        }

        private static GameObject MakeSlider(GameObject parent, string name, Color fillColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var rt     = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(260f, 24f);
            var slider = go.AddComponent<Slider>();
            slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f;

            var bgGo = MakeImage(go, "BG", new Color(0.15f, 0.15f, 0.15f));
            StretchFull(bgGo);

            var fillArea = new GameObject("FillArea"); fillArea.transform.SetParent(go.transform, false);
            var faRt     = fillArea.AddComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero; faRt.anchorMax = Vector2.one;
            faRt.offsetMin = Vector2.zero; faRt.offsetMax = Vector2.zero;

            var fill   = MakeImage(fillArea, "Fill", fillColor);
            var fillRt = (RectTransform)fill.transform;
            fillRt.anchorMin = Vector2.zero; fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero; fillRt.offsetMax = Vector2.zero;
            slider.fillRect  = fillRt;

            return go;
        }

        private static GameObject MakeButton(GameObject parent, string name, Color color, string label)
        {
            var go = MakeImage(parent, name, color);
            go.AddComponent<Button>();
            MakeTMP(go, "Label", label, 18, TextAlignmentOptions.Center);
            return go;
        }

        private static void StretchFull(GameObject go)
        {
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            rt.anchorMin  = Vector2.zero; rt.anchorMax  = Vector2.one;
            rt.offsetMin  = Vector2.zero; rt.offsetMax  = Vector2.zero;
        }

        private static void Anchor(GameObject go, float cx, float cy)
        {
            var rt      = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(cx, cy);
            rt.anchoredPosition = Vector2.zero;
        }

        private static void Save(GameObject go, string fileName)
        {
            PrefabUtility.SaveAsPrefabAsset(go, $"{Dir}/{fileName}.prefab");
            Object.DestroyImmediate(go);
        }

        private static void EnsureDir(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parts = path.Split('/');
            AssetDatabase.CreateFolder(string.Join("/", parts[..^1]), parts[^1]);
        }
    }
}
#endif
