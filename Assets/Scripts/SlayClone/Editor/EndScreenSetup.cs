#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class EndScreenSetup
    {
        [MenuItem("SlayClone/设置胜利与失败界面")]
        public static void Setup()
        {
            const string scenePath = "Assets/slay.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("未找到 Canvas"); return; }

            EnsureVictoryLayer(canvas);
            EnsureGameOverLayer(canvas);

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 胜利/失败界面设置完成");
        }

        // ── Victory ───────────────────────────────────────────────────────────

        private static void EnsureVictoryLayer(Canvas canvas)
        {
            var layer = GetOrCreateLayer(canvas, "VictoryLayer", new Color(0.05f, 0.1f, 0.05f, 1f));

            var vm = layer.GetComponent<VictoryManager>();
            if (vm == null) vm = layer.AddComponent<VictoryManager>();

            vm.TitleText = EnsureText(layer.transform, "TitleText",
                "征服了！", 60, new Vector2(0f, 0.7f), new Vector2(1f, 0.9f), Color.yellow);

            vm.StatsText = EnsureText(layer.transform, "StatsText",
                "", 28, new Vector2(0.2f, 0.3f), new Vector2(0.8f, 0.65f), Color.white);

            vm.RestartButton = EnsureButton(layer.transform, "RestartButton",
                "新的征程", new Vector2(0.3f, 0.08f), new Vector2(0.7f, 0.22f));

            var gm = Object.FindObjectOfType<GameManager>();
            if (gm != null) gm.VictoryLayer = layer;

            layer.SetActive(false);
            Debug.Log("[EndScreenSetup] VictoryLayer 创建完成");
        }

        // ── GameOver ──────────────────────────────────────────────────────────

        private static void EnsureGameOverLayer(Canvas canvas)
        {
            var layer = GetOrCreateLayer(canvas, "GameOverLayer", new Color(0.08f, 0.0f, 0.0f, 1f));

            var gom = layer.GetComponent<GameOverManager>();
            if (gom == null) gom = layer.AddComponent<GameOverManager>();

            gom.TitleText = EnsureText(layer.transform, "TitleText",
                "你已阵亡", 60, new Vector2(0f, 0.7f), new Vector2(1f, 0.9f), new Color(0.9f, 0.2f, 0.2f));

            gom.StatsText = EnsureText(layer.transform, "StatsText",
                "", 28, new Vector2(0.2f, 0.4f), new Vector2(0.8f, 0.65f), Color.white);

            gom.RestartButton = EnsureButton(layer.transform, "RestartButton",
                "重来一局", new Vector2(0.3f, 0.08f), new Vector2(0.7f, 0.22f));

            var gm = Object.FindObjectOfType<GameManager>();
            if (gm != null) gm.GameOverLayer = layer;

            layer.SetActive(false);
            Debug.Log("[EndScreenSetup] GameOverLayer 创建完成");
        }

        // ── 通用辅助 ──────────────────────────────────────────────────────────

        private static GameObject GetOrCreateLayer(Canvas canvas, string name, Color bgColor)
        {
            var t = canvas.transform.Find(name);
            if (t != null) return t.gameObject;

            var layer = new GameObject(name);
            layer.AddComponent<RectTransform>();
            layer.transform.SetParent(canvas.transform, false);
            var rt = layer.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            var bg = new GameObject("Background");
            bg.AddComponent<RectTransform>();
            bg.transform.SetParent(layer.transform, false);
            var bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = bgRt.offsetMax = Vector2.zero;
            bg.AddComponent<Image>().color = bgColor;

            return layer;
        }

        private static TextMeshProUGUI EnsureText(Transform parent, string name,
            string text, float size, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var found = parent.Find(name);
            GameObject go;
            if (found != null)
            {
                go = found.gameObject;
            }
            else
            {
                go = new GameObject(name);
                go.AddComponent<RectTransform>();   // 先加 RectTransform，再 SetParent
                go.transform.SetParent(parent, false);
            }

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            var tmp = go.GetComponent<TextMeshProUGUI>() ?? go.AddComponent<TextMeshProUGUI>();
            tmp.text      = text;
            tmp.fontSize  = size;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color     = color;
            SlayEditorUtils.ApplyFont(tmp);

            return tmp;
        }

        private static Button EnsureButton(Transform parent, string name,
            string label, Vector2 anchorMin, Vector2 anchorMax)
        {
            var found = parent.Find(name);
            GameObject go;
            if (found != null)
            {
                go = found.gameObject;
            }
            else
            {
                go = new GameObject(name);
                go.AddComponent<RectTransform>();   // 先加 RectTransform，再 SetParent
                go.transform.SetParent(parent, false);
            }

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            if (go.GetComponent<Image>() == null) go.AddComponent<Image>();
            var btn = go.GetComponent<Button>() ?? go.AddComponent<Button>();

            var labelFound = go.transform.Find("Label");
            GameObject labelGo;
            if (labelFound != null)
            {
                labelGo = labelFound.gameObject;
            }
            else
            {
                labelGo = new GameObject("Label");
                labelGo.AddComponent<RectTransform>(); // 先加 RectTransform，再 SetParent
                labelGo.transform.SetParent(go.transform, false);
            }

            var lRt = labelGo.GetComponent<RectTransform>();
            lRt.anchorMin = Vector2.zero;
            lRt.anchorMax = Vector2.one;
            lRt.offsetMin = lRt.offsetMax = Vector2.zero;

            var lTmp = labelGo.GetComponent<TextMeshProUGUI>() ?? labelGo.AddComponent<TextMeshProUGUI>();
            lTmp.text      = label;
            lTmp.fontSize  = 26;
            lTmp.alignment = TextAlignmentOptions.Center;
            lTmp.color     = Color.white;
            SlayEditorUtils.ApplyFont(lTmp);

            return btn;
        }
    }
}
#endif
