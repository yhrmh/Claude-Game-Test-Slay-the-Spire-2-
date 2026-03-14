#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class MainMenuSetup
    {
        [MenuItem("SlayClone/设置主菜单界面")]
        public static void Setup()
        {
            const string scenePath = "Assets/slay.unity";
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("未找到 Canvas"); return; }

            var layer = EnsureLayer(canvas);
            var mm    = EnsureManager(layer);
            WireGameManager(layer);

            layer.SetActive(false);
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 主菜单界面设置完成");
        }

        // ── 构建 MainMenuLayer ────────────────────────────────────────────────

        private static GameObject EnsureLayer(Canvas canvas)
        {
            var t = canvas.transform.Find("MainMenuLayer");
            GameObject layer;
            if (t != null)
            {
                layer = t.gameObject;
                foreach (Transform c in layer.transform) Object.DestroyImmediate(c.gameObject);
            }
            else
            {
                layer = new GameObject("MainMenuLayer");
                layer.AddComponent<RectTransform>();
                layer.transform.SetParent(canvas.transform, false);
                Stretch(layer.GetComponent<RectTransform>());
            }

            // 深色渐变背景
            var bg = Make(layer, "Background");
            Stretch(bg.GetComponent<RectTransform>());
            bg.AddComponent<Image>().color = new Color(0.05f, 0.04f, 0.08f, 1f);

            // 游戏标题
            var titleGo = Make(layer, "TitleText");
            Place(titleGo, 0.1f, 0.72f, 0.9f, 0.92f);
            var title = titleGo.AddComponent<TextMeshProUGUI>();
            title.text      = "深渊之下";
            title.fontSize  = 72;
            title.alignment = TextAlignmentOptions.Center;
            title.color     = new Color(0.9f, 0.8f, 0.4f, 1f);
            SlayEditorUtils.ApplyFont(title);

            // 副标题
            var subGo = Make(layer, "SubTitle");
            Place(subGo, 0.2f, 0.65f, 0.8f, 0.73f);
            var sub = subGo.AddComponent<TextMeshProUGUI>();
            sub.text      = "一个爬塔 Roguelike 的故事";
            sub.fontSize  = 22;
            sub.alignment = TextAlignmentOptions.Center;
            sub.color     = new Color(0.7f, 0.7f, 0.7f, 1f);
            SlayEditorUtils.ApplyFont(sub);

            // 存档状态文本
            var saveStatusGo = Make(layer, "SaveStatusText");
            Place(saveStatusGo, 0.2f, 0.58f, 0.8f, 0.65f);
            var saveStatus = saveStatusGo.AddComponent<TextMeshProUGUI>();
            saveStatus.text      = "暂无存档";
            saveStatus.fontSize  = 20;
            saveStatus.alignment = TextAlignmentOptions.Center;
            saveStatus.color     = new Color(0.6f, 0.6f, 0.6f, 1f);
            SlayEditorUtils.ApplyFont(saveStatus);

            // 按钮列表（居中纵向排列）
            var continueBtn = MakeBtn(layer, "ContinueButton",  new Color(0.15f, 0.45f, 0.2f),  "继续冒险",     0.33f, 0.52f, 0.67f, 0.61f);
            var newGameBtn  = MakeBtn(layer, "NewGameButton",   new Color(0.35f, 0.2f, 0.55f),  "开始新游戏",   0.33f, 0.40f, 0.67f, 0.49f);
            var saveBtn     = MakeBtn(layer, "SaveButton",      new Color(0.25f, 0.35f, 0.5f),  "手动保存",     0.33f, 0.28f, 0.67f, 0.37f);
            var quitBtn     = MakeBtn(layer, "QuitButton",      new Color(0.4f, 0.12f, 0.12f),  "退出游戏",     0.33f, 0.16f, 0.67f, 0.25f);

            // 确认面板（初始隐藏）
            var confirmPanel = BuildConfirmPanel(layer,
                out var confirmText, out var confirmYes, out var confirmNo);

            // 存引用到 layer（由 EnsureManager 读取）
            layer.name = "MainMenuLayer";

            // 存到临时结构
            var store = layer.AddComponent<MainMenuLayerRefs>();
            store.TitleText       = title;
            store.SaveStatusText  = saveStatus;
            store.ContinueButton  = continueBtn.GetComponent<Button>();
            store.NewGameButton   = newGameBtn.GetComponent<Button>();
            store.SaveButton      = saveBtn.GetComponent<Button>();
            store.QuitButton      = quitBtn.GetComponent<Button>();
            store.ConfirmPanel    = confirmPanel;
            store.ConfirmText     = confirmText;
            store.ConfirmYesButton = confirmYes;
            store.ConfirmNoButton  = confirmNo;

            return layer;
        }

        private static GameObject EnsureManager(GameObject layer)
        {
            var systems = GameObject.Find("Systems") ?? new GameObject("Systems");
            var existing = systems.transform.Find("MainMenuSystem");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            var sysGo = new GameObject("MainMenuSystem");
            sysGo.transform.SetParent(systems.transform, false);
            var mm = sysGo.AddComponent<MainMenuManager>();

            var refs = layer.GetComponent<MainMenuLayerRefs>();
            if (refs != null)
            {
                mm.TitleText        = refs.TitleText;
                mm.SaveStatusText   = refs.SaveStatusText;
                mm.ContinueButton   = refs.ContinueButton;
                mm.NewGameButton    = refs.NewGameButton;
                mm.SaveButton       = refs.SaveButton;
                mm.QuitButton       = refs.QuitButton;
                mm.ConfirmPanel     = refs.ConfirmPanel;
                mm.ConfirmText      = refs.ConfirmText;
                mm.ConfirmYesButton = refs.ConfirmYesButton;
                mm.ConfirmNoButton  = refs.ConfirmNoButton;
                Object.DestroyImmediate(refs);
            }

            return sysGo;
        }

        private static void WireGameManager(GameObject layer)
        {
            var gm = Object.FindObjectOfType<GameManager>();
            if (gm != null) gm.MainMenuLayer = layer;
        }

        // ── 确认面板 ──────────────────────────────────────────────────────────

        private static GameObject BuildConfirmPanel(GameObject layer,
            out TextMeshProUGUI confirmText,
            out Button confirmYes, out Button confirmNo)
        {
            var panel = Make(layer, "ConfirmPanel");
            Stretch(panel.GetComponent<RectTransform>());
            panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

            var box = Make(panel, "Box");
            Place(box, 0.25f, 0.35f, 0.75f, 0.65f);
            box.AddComponent<Image>().color = new Color(0.1f, 0.08f, 0.12f, 1f);

            var msgGo = Make(box, "Message");
            Place(msgGo, 0.05f, 0.45f, 0.95f, 0.95f);
            confirmText           = msgGo.AddComponent<TextMeshProUGUI>();
            confirmText.text      = "确认？";
            confirmText.fontSize  = 22;
            confirmText.alignment = TextAlignmentOptions.Center;
            confirmText.color     = Color.white;
            SlayEditorUtils.ApplyFont(confirmText);

            var yesGo = MakeBtn(box, "ConfirmYes", new Color(0.15f, 0.5f, 0.15f), "确认", 0.08f, 0.05f, 0.46f, 0.38f);
            var noGo  = MakeBtn(box, "ConfirmNo",  new Color(0.5f, 0.15f, 0.15f), "取消", 0.54f, 0.05f, 0.92f, 0.38f);

            confirmYes = yesGo.GetComponent<Button>();
            confirmNo  = noGo.GetComponent<Button>();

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

        private static GameObject MakeBtn(GameObject parent, string name,
            Color color, string label, float x0, float y0, float x1, float y1)
        {
            var go = Make(parent, name);
            Place(go, x0, y0, x1, y1);
            go.AddComponent<Image>().color = color;
            go.AddComponent<Button>();

            var lblGo = Make(go, "Label");
            Stretch(lblGo.GetComponent<RectTransform>());
            var tmp = lblGo.AddComponent<TextMeshProUGUI>();
            tmp.text      = label;
            tmp.fontSize  = 26;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color     = Color.white;
            SlayEditorUtils.ApplyFont(tmp);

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

    // 临时容器，用于在同一帧内传递 UI 引用，完成后销毁
    internal class MainMenuLayerRefs : MonoBehaviour
    {
        public TextMeshProUGUI TitleText;
        public TextMeshProUGUI SaveStatusText;
        public Button ContinueButton;
        public Button NewGameButton;
        public Button SaveButton;
        public Button QuitButton;
        public GameObject ConfirmPanel;
        public TextMeshProUGUI ConfirmText;
        public Button ConfirmYesButton;
        public Button ConfirmNoButton;
    }
}
#endif
