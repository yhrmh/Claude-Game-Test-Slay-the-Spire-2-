#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class ShopSceneSetup
    {
        [MenuItem("SlayClone/设置商店界面")]
        public static void Setup()
        {
            const string scenePath = "Assets/slay.unity";
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("未找到 Canvas"); return; }

            // 找或建 ShopLayer
            var layerT = canvas.transform.Find("ShopLayer");
            GameObject layer;
            if (layerT != null)
            {
                layer = layerT.gameObject;
                foreach (Transform c in layer.transform) Object.DestroyImmediate(c.gameObject);
            }
            else
            {
                layer = new GameObject("ShopLayer");
                layer.AddComponent<RectTransform>();
                layer.transform.SetParent(canvas.transform, false);
                Stretch(layer.GetComponent<RectTransform>());
            }

            // 背景
            var bg = Make(layer, "Background");
            Stretch(bg.GetComponent<RectTransform>());
            bg.AddComponent<Image>().color = new Color(0.1f, 0.07f, 0.03f, 1f);

            // 标题
            var title = MakeTMP(layer, "Title", "商  店", 40);
            Place(title, 0.3f, 0.91f, 0.7f, 0.99f);

            // 金币
            var goldGo = MakeTMP(layer, "GoldText", "金币：0", 24);
            Place(goldGo, 0.02f, 0.91f, 0.28f, 0.99f);
            goldGo.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.MidlineLeft;

            // ── 卡牌区 ────────────────────────────────────────────────────────

            var cardLabel = MakeTMP(layer, "CardLabel", "── 出售卡牌 ──", 18);
            Place(cardLabel, 0.05f, 0.79f, 0.95f, 0.90f);
            cardLabel.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.85f, 0.5f);

            var cardContainer = Make(layer, "CardContainer");
            Place(cardContainer, 0.05f, 0.54f, 0.95f, 0.79f);

            // ── 遗物区 ────────────────────────────────────────────────────────

            var relicLabel = MakeTMP(layer, "RelicLabel", "── 出售遗物 ──", 18);
            Place(relicLabel, 0.05f, 0.40f, 0.95f, 0.53f);
            relicLabel.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.85f, 0.5f);

            // ScrollRect 包裹遗物列表，避免条目溢出
            var relicScroll = Make(layer, "RelicScroll");
            Place(relicScroll, 0.05f, 0.20f, 0.95f, 0.40f);
            var relicSr = relicScroll.AddComponent<ScrollRect>();
            relicSr.horizontal = false;

            var relicVp = Make(relicScroll, "RelicViewport");
            Stretch(relicVp.GetComponent<RectTransform>());
            relicVp.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
            var relicMask = relicVp.AddComponent<Mask>();
            relicMask.showMaskGraphic = false;
            relicSr.viewport = relicVp.GetComponent<RectTransform>();

            var relicContainer = Make(relicVp, "RelicContainer");
            var relicContentRt = relicContainer.GetComponent<RectTransform>();
            relicContentRt.anchorMin = new Vector2(0f, 1f);
            relicContentRt.anchorMax = new Vector2(1f, 1f);
            relicContentRt.pivot     = new Vector2(0.5f, 1f);
            relicContentRt.sizeDelta = Vector2.zero;
            var relicVlg = relicContainer.AddComponent<VerticalLayoutGroup>();
            relicVlg.spacing              = 6f;
            relicVlg.childControlWidth    = true;
            relicVlg.childControlHeight   = false;
            relicVlg.childForceExpandWidth  = true;
            relicVlg.childForceExpandHeight = false;
            relicVlg.padding = new RectOffset(4, 4, 4, 4);
            var relicCsf = relicContainer.AddComponent<ContentSizeFitter>();
            relicCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            relicSr.content = relicContentRt;

            // ── 商店服务 ──────────────────────────────────────────────────────

            var serviceLabel = MakeTMP(layer, "ServiceLabel", "── 商店服务 ──", 18);
            Place(serviceLabel, 0.05f, 0.16f, 0.95f, 0.22f);
            serviceLabel.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.85f, 0.5f);

            // 消除卡牌按钮
            var removeBtnGo = Make(layer, "RemoveCardButton");
            Place(removeBtnGo, 0.05f, 0.07f, 0.55f, 0.16f);
            removeBtnGo.AddComponent<Image>().color = new Color(0.45f, 0.2f, 0.1f);
            removeBtnGo.AddComponent<Button>();
            var removePriceTmp = MakeTMP(removeBtnGo, "RemoveCardPriceText", "消除一张卡牌（75 金）", 17);
            Stretch(removePriceTmp.GetComponent<RectTransform>());

            // 离开商店按钮
            var continueBtn = MakeButton(layer, "ContinueButton", new Color(0.25f, 0.25f, 0.35f), "离开商店", 22);
            Place(continueBtn, 0.60f, 0.07f, 0.95f, 0.16f);

            // ── 消除面板（全屏覆盖，初始隐藏）────────────────────────────────

            var removePanel = Make(layer, "RemoveCardPanel");
            Stretch(removePanel.GetComponent<RectTransform>());
            removePanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);

            var panelBox = Make(removePanel, "PanelBox");
            Place(panelBox, 0.15f, 0.1f, 0.85f, 0.9f);
            panelBox.AddComponent<Image>().color = new Color(0.12f, 0.08f, 0.05f, 1f);

            var panelTitle = MakeTMP(panelBox, "PanelTitle", "选择要消除的卡牌", 24);
            Place(panelTitle, 0.04f, 0.87f, 0.78f, 0.98f);
            panelTitle.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.MidlineLeft;

            var closePanelBtn = MakeButton(panelBox, "ClosePanelButton", new Color(0.5f, 0.1f, 0.1f), "关闭", 18);
            Place(closePanelBtn, 0.80f, 0.87f, 0.98f, 0.98f);

            // ScrollRect → Viewport → Content
            var scrollGo = Make(panelBox, "Scroll");
            Place(scrollGo, 0f, 0f, 1f, 0.87f);
            var scroll    = scrollGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;

            var viewport = Make(scrollGo, "Viewport");
            Stretch(viewport.GetComponent<RectTransform>());
            viewport.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
            var mask = viewport.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            scroll.viewport = viewport.GetComponent<RectTransform>();

            var content   = Make(viewport, "Content");
            var contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot     = new Vector2(0.5f, 1f);
            contentRt.sizeDelta = Vector2.zero;
            var vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing              = 4f;
            vlg.childControlWidth    = true;
            vlg.childControlHeight   = true;
            vlg.childForceExpandWidth  = true;
            vlg.childForceExpandHeight = false;
            vlg.padding = new RectOffset(6, 6, 6, 6);
            var csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content  = contentRt;

            removePanel.SetActive(false);

            // ── ShopSystem ────────────────────────────────────────────────────

            var systems  = GameObject.Find("Systems") ?? new GameObject("Systems");
            var existing = systems.transform.Find("ShopSystem");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            var sysGo = new GameObject("ShopSystem");
            sysGo.transform.SetParent(systems.transform, false);
            var sm = sysGo.AddComponent<ShopManager>();

            sm.GoldText               = goldGo.GetComponent<TextMeshProUGUI>();
            sm.CardContainer          = cardContainer.transform;
            sm.RelicContainer         = relicContainer.transform;
            sm.RemoveCardButton       = removeBtnGo.GetComponent<Button>();
            sm.RemoveCardPriceText    = removePriceTmp.GetComponent<TextMeshProUGUI>();
            sm.RemoveCardPanel        = removePanel;
            sm.RemoveCardListContent  = content.transform;
            sm.CloseRemovePanelButton = closePanelBtn.GetComponent<Button>();
            sm.ContinueButton         = continueBtn.GetComponent<Button>();

            // GameManager 引用
            var gm = Object.FindObjectOfType<GameManager>();
            if (gm != null) gm.ShopLayer = layer;

            layer.SetActive(false);

            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 商店界面设置完成（含遗物区 + 卡牌消除服务）");
        }

        // ── 辅助方法 ──────────────────────────────────────────────────────────

        private static GameObject Make(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.AddComponent<RectTransform>();           // 必须在 SetParent 之前！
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
