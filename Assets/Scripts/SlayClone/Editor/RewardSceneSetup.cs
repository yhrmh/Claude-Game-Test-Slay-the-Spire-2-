#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone.UI;namespace SlayClone.Editor
{
    public static class RewardSceneSetup
    {
        [MenuItem("SlayClone/设置奖励界面")]
        public static void Setup()
        {
            const string scenePath = "Assets/slay.unity";
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            // GameObject.Find 找不到未激活对象，从 Canvas 子层级里找
            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("未找到 Canvas"); return; }

            var rewardLayerT = canvas.transform.Find("RewardLayer");
            if (rewardLayerT == null) { Debug.LogError("未找到 RewardLayer（Canvas 下）"); return; }
            var rewardLayer = rewardLayerT.gameObject;

            // 清空旧占位节点（必须倒序删，正向 foreach + DestroyImmediate 会跳节点）
            for (int i = rewardLayer.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(rewardLayer.transform.GetChild(i).gameObject);

            // ── 背景 ──────────────────────────────────────────────────
            var bg = MakeImage(rewardLayer, "Background", new Color(0.06f, 0.05f, 0.1f, 0.95f));
            Stretch(bg);

            // ── 标题 ──────────────────────────────────────────────────
            var title = MakeTMP(rewardLayer, "Title", "战斗奖励", 36);
            var titleRt = title.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0.2f, 0.85f);
            titleRt.anchorMax = new Vector2(0.8f, 0.97f);
            titleRt.offsetMin = titleRt.offsetMax = Vector2.zero;

            // ── 金币区 ────────────────────────────────────────────────
            var goldPanel = MakeRect(rewardLayer, "GoldPanel", new Color(0.15f, 0.12f, 0.05f, 0.9f));
            var goldRt = goldPanel.GetComponent<RectTransform>();
            goldRt.anchorMin = new Vector2(0.3f, 0.73f);
            goldRt.anchorMax = new Vector2(0.7f, 0.85f);
            goldRt.offsetMin = goldRt.offsetMax = Vector2.zero;

            var goldText = MakeTMP(goldPanel, "GoldText", "+ 25 金币", 28);
            var gt = goldText.GetComponent<RectTransform>();
            gt.anchorMin = new Vector2(0f, 0f);
            gt.anchorMax = new Vector2(0.65f, 1f);
            gt.offsetMin = new Vector2(20f, 0f);
            gt.offsetMax = Vector2.zero;

            var takeBtn = MakeButton(goldPanel, "TakeGoldButton", new Color(0.7f, 0.55f, 0.1f), "收下");
            var takeBtnRt = takeBtn.GetComponent<RectTransform>();
            takeBtnRt.anchorMin = new Vector2(0.68f, 0.1f);
            takeBtnRt.anchorMax = new Vector2(0.97f, 0.9f);
            takeBtnRt.offsetMin = takeBtnRt.offsetMax = Vector2.zero;

            // ── 卡牌奖励区 ────────────────────────────────────────────
            var cardPanel = MakeRect(rewardLayer, "CardRewardPanel", new Color(0f, 0f, 0f, 0f));
            var cardPanelRt = cardPanel.GetComponent<RectTransform>();
            cardPanelRt.anchorMin = new Vector2(0.05f, 0.18f);
            cardPanelRt.anchorMax = new Vector2(0.95f, 0.72f);
            cardPanelRt.offsetMin = cardPanelRt.offsetMax = Vector2.zero;

            // 卡牌标题
            var cardTitle = MakeTMP(cardPanel, "CardTitle", "选择一张卡牌", 22);
            var ctRt = cardTitle.GetComponent<RectTransform>();
            ctRt.anchorMin = new Vector2(0f, 0.85f);
            ctRt.anchorMax = new Vector2(1f, 1f);
            ctRt.offsetMin = ctRt.offsetMax = Vector2.zero;

            // 卡牌容器（手动定位，不用 LayoutGroup 以免与 CardView 动画冲突）
            var container = new GameObject("CardChoiceContainer");
            container.transform.SetParent(cardPanel.transform, false);
            var containerRt = container.AddComponent<RectTransform>();
            containerRt.anchorMin = new Vector2(0.05f, 0f);
            containerRt.anchorMax = new Vector2(0.95f, 0.83f);
            containerRt.offsetMin = containerRt.offsetMax = Vector2.zero;

            // 跳过按钮
            var skipBtn = MakeButton(cardPanel, "SkipCardButton", new Color(0.3f, 0.3f, 0.3f), "跳过");
            var skipRt = skipBtn.GetComponent<RectTransform>();
            skipRt.anchorMin = new Vector2(0.38f, -0.18f);
            skipRt.anchorMax = new Vector2(0.62f, -0.02f);
            skipRt.offsetMin = skipRt.offsetMax = Vector2.zero;

            // ── 遗物奖励区 ────────────────────────────────────────────
            var relicPanel = MakeRect(rewardLayer, "RelicRewardPanel", new Color(0.1f, 0.08f, 0.15f, 0.95f));
            var relicPanelRt = relicPanel.GetComponent<RectTransform>();
            relicPanelRt.anchorMin = new Vector2(0.25f, 0.56f);
            relicPanelRt.anchorMax = new Vector2(0.75f, 0.72f);
            relicPanelRt.offsetMin = relicPanelRt.offsetMax = Vector2.zero;

            var relicNameText = MakeTMP(relicPanel, "RelicNameText", "遗物名称", 20);
            var relicNameRt = relicNameText.GetComponent<RectTransform>();
            relicNameRt.anchorMin = new Vector2(0f, 0.55f);
            relicNameRt.anchorMax = new Vector2(0.65f, 1f);
            relicNameRt.offsetMin = new Vector2(10f, 0f);
            relicNameRt.offsetMax = Vector2.zero;

            var relicDescText = MakeTMP(relicPanel, "RelicDescText", "遗物描述", 14);
            var relicDescRt = relicDescText.GetComponent<RectTransform>();
            relicDescRt.anchorMin = new Vector2(0f, 0f);
            relicDescRt.anchorMax = new Vector2(0.65f, 0.55f);
            relicDescRt.offsetMin = new Vector2(10f, 4f);
            relicDescRt.offsetMax = Vector2.zero;

            var takeRelicBtn = MakeButton(relicPanel, "TakeRelicButton", new Color(0.6f, 0.45f, 0.1f), "取走");
            var takeRelicRt = takeRelicBtn.GetComponent<RectTransform>();
            takeRelicRt.anchorMin = new Vector2(0.67f, 0.55f);
            takeRelicRt.anchorMax = new Vector2(0.97f, 0.95f);
            takeRelicRt.offsetMin = takeRelicRt.offsetMax = Vector2.zero;

            var skipRelicBtn = MakeButton(relicPanel, "SkipRelicButton", new Color(0.3f, 0.3f, 0.3f), "跳过");
            var skipRelicRt = skipRelicBtn.GetComponent<RectTransform>();
            skipRelicRt.anchorMin = new Vector2(0.67f, 0.05f);
            skipRelicRt.anchorMax = new Vector2(0.97f, 0.5f);
            skipRelicRt.offsetMin = skipRelicRt.offsetMax = Vector2.zero;

            // ── 继续按钮（返回地图）────────────────────────────────────
            var continueBtn = MakeButton(rewardLayer, "ContinueButton", new Color(0.15f, 0.4f, 0.15f), "继续");
            var continueRt  = continueBtn.GetComponent<RectTransform>();
            continueRt.anchorMin = new Vector2(0.38f, 0.02f);
            continueRt.anchorMax = new Vector2(0.62f, 0.10f);
            continueRt.offsetMin = continueRt.offsetMax = Vector2.zero;

            // ── RewardManager ─────────────────────────────────────────
            var systemsGo = GameObject.Find("Systems") ?? new GameObject("Systems");

            // 找已有的 RewardSystem，避免每次运行都重复创建
            var rewardSystemT = systemsGo.transform.Find("RewardSystem");
            GameObject rewardSystemGo;
            if (rewardSystemT != null)
            {
                rewardSystemGo = rewardSystemT.gameObject;
                // 移除旧组件，用新引用重新赋值
                var old = rewardSystemGo.GetComponent<RewardManager>();
                if (old != null) Object.DestroyImmediate(old);
            }
            else
            {
                rewardSystemGo = new GameObject("RewardSystem");
                rewardSystemGo.transform.SetParent(systemsGo.transform, false);
            }

            var rm = rewardSystemGo.AddComponent<RewardManager>();
            rm.GoldText            = goldText.GetComponent<TextMeshProUGUI>();
            rm.TakeGoldButton      = takeBtn.GetComponent<Button>();
            rm.CardRewardPanel     = cardPanel;
            rm.CardChoiceContainer = container.transform;
            rm.SkipCardButton      = skipBtn.GetComponent<Button>();
            rm.RelicRewardPanel    = relicPanel;
            rm.RelicNameText       = relicNameText.GetComponent<TextMeshProUGUI>();
            rm.RelicDescText       = relicDescText.GetComponent<TextMeshProUGUI>();
            rm.TakeRelicButton     = takeRelicBtn.GetComponent<Button>();
            rm.SkipRelicButton     = skipRelicBtn.GetComponent<Button>();
            rm.ContinueButton      = continueBtn.GetComponent<Button>();

            EditorSceneManager.SaveScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 奖励界面设置完成");
        }

        // ── helpers ───────────────────────────────────────────────────

        private static GameObject MakeRect(GameObject parent, string name, Color bgColor)
        {
            var go  = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<RectTransform>();
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            return go;
        }

        private static GameObject MakeImage(GameObject parent, string name, Color color)
        {
            var go  = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<RectTransform>();
            go.AddComponent<Image>().color = color;
            return go;
        }

        private static GameObject MakeTMP(GameObject parent, string name, string text, int size)
        {
            var go  = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<RectTransform>();
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text      = text;
            tmp.fontSize  = size;
            tmp.color     = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            SlayEditorUtils.ApplyFont(tmp);
            return go;
        }

        private static GameObject MakeButton(GameObject parent, string name, Color color, string label)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<RectTransform>();
            go.AddComponent<Image>().color = color;
            go.AddComponent<Button>();
            MakeTMP(go, "Label", label, 20);
            var labelRt = go.transform.GetChild(0).GetComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = labelRt.offsetMax = Vector2.zero;
            return go;
        }

        private static void Stretch(GameObject go)
        {
            var rt        = go.GetComponent<RectTransform>();
            rt.anchorMin  = Vector2.zero;
            rt.anchorMax  = Vector2.one;
            rt.offsetMin  = rt.offsetMax = Vector2.zero;
        }
    }
}
#endif
