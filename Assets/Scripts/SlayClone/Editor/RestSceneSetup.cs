#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class RestSceneSetup
    {
        [MenuItem("SlayClone/设置休息点界面")]
        public static void Setup()
        {
            const string scenePath = "Assets/slay.unity";
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("未找到 Canvas"); return; }

            var layerT = canvas.transform.Find("RestSiteLayer");
            GameObject layer;
            if (layerT != null)
            {
                layer = layerT.gameObject;
                foreach (Transform c in layer.transform) Object.DestroyImmediate(c.gameObject);
            }
            else
            {
                layer = new GameObject("RestSiteLayer");
                layer.AddComponent<RectTransform>();
                layer.transform.SetParent(canvas.transform, false);
                Stretch(layer.GetComponent<RectTransform>());
            }

            // 背景
            var bg = Make(layer, "Background");
            Stretch(bg.GetComponent<RectTransform>());
            bg.AddComponent<Image>().color = new Color(0.08f, 0.06f, 0.04f, 1f);

            // 篝火图标
            var fire = MakeTMP(layer, "FireIcon", "🔥", 72);
            Place(fire, 0.35f, 0.56f, 0.65f, 0.86f);

            // 标题
            var title = MakeTMP(layer, "Title", "休息点", 40);
            Place(title, 0.25f, 0.83f, 0.75f, 0.95f);

            // HP 显示
            var hpText = MakeTMP(layer, "HpText", "HP：80 / 80", 28);
            Place(hpText, 0.25f, 0.46f, 0.75f, 0.56f);

            // 治疗按钮
            var healBtn = MakeButton(layer, "HealButton", new Color(0.2f, 0.5f, 0.2f), "休息（恢复 30% HP）", 24);
            Place(healBtn, 0.3f, 0.35f, 0.7f, 0.45f);

            // 升级牌组按钮
            var upgradeBtn = MakeButton(layer, "UpgradeButton", new Color(0.2f, 0.35f, 0.6f), "升级卡牌", 24);
            Place(upgradeBtn, 0.3f, 0.22f, 0.7f, 0.32f);

            // 继续按钮
            var continueBtn = MakeButton(layer, "ContinueButton", new Color(0.25f, 0.25f, 0.35f), "继续前进", 24);
            Place(continueBtn, 0.3f, 0.08f, 0.7f, 0.18f);

            // 升级面板（初始隐藏）
            var upgradePanel = BuildUpgradePanel(layer, out var cardListContent, out var closePanelBtn);

            // RestSystem
            var systems = GameObject.Find("Systems") ?? new GameObject("Systems");
            var existing = systems.transform.Find("RestSystem");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            var sysGo = new GameObject("RestSystem");
            sysGo.transform.SetParent(systems.transform, false);
            var rm = sysGo.AddComponent<RestManager>();
            rm.HpText          = hpText.GetComponent<TextMeshProUGUI>();
            rm.HealButton      = healBtn.GetComponent<Button>();
            rm.UpgradeButton   = upgradeBtn.GetComponent<Button>();
            rm.ContinueButton  = continueBtn.GetComponent<Button>();
            rm.UpgradePanel    = upgradePanel;
            rm.CardListContent = cardListContent;
            rm.ClosePanelButton = closePanelBtn;

            var gm = Object.FindObjectOfType<GameManager>();
            if (gm != null) gm.RestSiteLayer = layer;

            layer.SetActive(false);

            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 休息点界面（含升级功能）设置完成");
        }

        // ── 升级面板构建 ──────────────────────────────────────────────────────

        private static GameObject BuildUpgradePanel(GameObject layer,
            out Transform cardListContent, out Button closePanelBtn)
        {
            // 全屏半透明遮罩
            var panel = Make(layer, "UpgradePanel");
            Stretch(panel.GetComponent<RectTransform>());
            panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);

            // 内容框
            var box = Make(panel, "Box");
            Place(box, 0.15f, 0.1f, 0.85f, 0.9f);
            box.AddComponent<Image>().color = new Color(0.1f, 0.08f, 0.06f, 1f);

            // 标题
            var titleGo = MakeTMP(box, "Title", "选择一张要升级的卡牌（每次休息限 1 张）", 24);
            Place(titleGo, 0f, 0.88f, 1f, 1f);

            // 关闭按钮
            var closeGo = MakeButton(box, "CloseButton", new Color(0.5f, 0.15f, 0.15f), "✕ 关闭", 22);
            Place(closeGo, 0.75f, 0.01f, 0.99f, 0.1f);
            closePanelBtn = closeGo.GetComponent<Button>();

            // ScrollRect
            var scrollGo = Make(box, "ScrollRect");
            Place(scrollGo, 0.01f, 0.11f, 0.99f, 0.87f);
            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical   = true;

            var viewportGo = Make(scrollGo, "Viewport");
            Stretch(viewportGo.GetComponent<RectTransform>());
            viewportGo.AddComponent<Image>().color = Color.clear;
            var mask = viewportGo.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            scroll.viewport = viewportGo.GetComponent<RectTransform>();

            var contentGo = Make(viewportGo, "Content");
            var contentRt = contentGo.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot     = new Vector2(0.5f, 1f);
            contentRt.offsetMin = contentRt.offsetMax = Vector2.zero;
            var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
            vlg.spacing               = 6f;
            vlg.padding               = new RectOffset(8, 8, 8, 8);
            vlg.childForceExpandWidth = true;
            vlg.childControlHeight    = true;
            var csf = contentGo.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = contentRt;

            cardListContent = contentGo.transform;

            panel.SetActive(false);
            return panel;
        }

        // ── 辅助方法 ──────────────────────────────────────────────────────────

        private static GameObject Make(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.AddComponent<RectTransform>();
            go.transform.SetParent(parent.transform, false);
            return go;
        }

        private static GameObject MakeTMP(GameObject parent, string name, string text, int size)
        {
            var go  = Make(parent, name);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text      = text;
            tmp.fontSize  = size;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color     = Color.white;
            SlayEditorUtils.ApplyFont(tmp);
            return go;
        }

        private static GameObject MakeButton(GameObject parent, string name, Color color, string label, int fontSize)
        {
            var go = Make(parent, name);
            go.AddComponent<Image>().color = color;
            go.AddComponent<Button>();
            var lbl = MakeTMP(go, "Label", label, fontSize);
            Stretch(lbl.GetComponent<RectTransform>());
            return go;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private static void Place(GameObject go, float x0, float y0, float x1, float y1)
        {
            var rt       = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
#endif
