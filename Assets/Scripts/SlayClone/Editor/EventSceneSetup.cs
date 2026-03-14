#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlayClone.Data;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class EventSceneSetup
    {
        [MenuItem("SlayClone/设置随机事件界面")]
        public static void Setup()
        {
            const string scenePath = "Assets/slay.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("未找到 Canvas"); return; }

            EnsureEventLayer(canvas);
            EnsureEventChoiceButtonPrefab();
            EnsureSampleEvents();

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] 随机事件界面设置完成");
        }

        // ── Event Layer ───────────────────────────────────────────────────────

        private static void EnsureEventLayer(Canvas canvas)
        {
            var t = canvas.transform.Find("EventLayer");
            GameObject layer;

            if (t != null)
            {
                layer = t.gameObject;
            }
            else
            {
                layer = new GameObject("EventLayer");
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
                bg.AddComponent<Image>().color = new Color(0.06f, 0.06f, 0.15f, 1f);
            }

            var em = layer.GetComponent<EventManager>() ?? layer.AddComponent<EventManager>();

            em.TitleText = EnsureText(layer.transform, "TitleText",
                "???", 40, new Vector2(0.1f, 0.78f), new Vector2(0.9f, 0.92f), Color.yellow);

            em.DescriptionText = EnsureText(layer.transform, "DescriptionText",
                "", 22, new Vector2(0.1f, 0.45f), new Vector2(0.9f, 0.76f), Color.white);

            var choiceContainer = EnsureContainer(layer.transform, "ChoiceContainer",
                new Vector2(0.2f, 0.05f), new Vector2(0.8f, 0.43f));
            em.ChoiceContainer = choiceContainer;

            var gm = Object.FindObjectOfType<GameManager>();
            if (gm != null) gm.EventLayer = layer;

            layer.SetActive(false);
            Debug.Log("[EventSceneSetup] EventLayer 创建完成");
        }

        // ── EventChoiceButton Prefab ──────────────────────────────────────────

        private static void EnsureEventChoiceButtonPrefab()
        {
            const string path = "Assets/Resources/Prefabs/EventChoiceButton.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            {
                Debug.Log("[EventSceneSetup] EventChoiceButton.prefab 已存在，跳过");
                return;
            }

            var root = new GameObject("EventChoiceButton");
            root.AddComponent<RectTransform>();
            root.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.3f, 1f);
            root.AddComponent<Button>();

            var label = new GameObject("Label");
            label.transform.SetParent(root.transform, false);
            var lRt = label.AddComponent<RectTransform>();
            lRt.anchorMin = new Vector2(0.05f, 0f);
            lRt.anchorMax = new Vector2(0.95f, 1f);
            lRt.offsetMin = lRt.offsetMax = Vector2.zero;
            var tmp = label.AddComponent<TextMeshProUGUI>();
            tmp.text      = "选项";
            tmp.fontSize  = 20;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.color     = Color.white;
            SlayEditorUtils.ApplyFont(tmp);

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            Debug.Log("[EventSceneSetup] EventChoiceButton.prefab 创建完成");
        }

        // ── 示例事件 ──────────────────────────────────────────────────────────

        private static void EnsureSampleEvents()
        {
            Directory.CreateDirectory("Assets/Resources/Events");

            MakeEvent("神秘祭坛",
                "角落里有一座古老的祭坛，散发着不祥的气息。\n一道声音在你耳边低语：「献祭，或是离开。」",
                ("献上鲜血（失去 6 HP，获得 20 金币）", EventEffectType.LoseHP,  6,  "献上鲜血"),
                ("获得力量（失去 10 HP，获得 1 张随机牌）", EventEffectType.LoseHP, 10, "献祭之力"),
                ("转身离开", EventEffectType.Nothing, 0, "离开"));

            MakeEvent("受伤旅行者",
                "路边倒着一名浑身是伤的旅行者。\n他气若游丝地看着你……",
                ("帮助他（花费 30 金币，恢复 25 HP）", EventEffectType.LoseGold, 30, "帮助旅行者"),
                ("给他一点食物（恢复 10 HP）",             EventEffectType.GainHP,   10, "给予食物"),
                ("继续前行",                              EventEffectType.Nothing,   0, "继续前行"));

            MakeEvent("古老的图书馆",
                "这里尘封了数百年，书架上的书似乎记载着失落的战技。",
                ("研读战技（获得 1 张随机卡牌）", EventEffectType.AddRandomCard, 0, "研读战技"),
                ("搜寻金币（获得 15 金币）",       EventEffectType.GainGold,      15, "搜寻金币"),
                ("离开",                         EventEffectType.Nothing,        0, "离开"));

            MakeEvent("被诅咒的圣坛",
                "圣坛上燃烧着诡异的蓝色火焰，散发着魔力。\n靠近它……感觉有什么东西在涌入身体。",
                ("接受祝福（失去 15 HP，获得 2 张随机牌）", EventEffectType.AddRandomCard, 0, "接受祝福"),
                ("汲取金币（获得 25 金币，失去 8 HP）",      EventEffectType.GainGold,     25, "汲取财富"),
                ("远离它",                                EventEffectType.Nothing,       0, "远离"));
        }

        private static void MakeEvent(string title, string desc,
            params (string choiceText, EventEffectType effect, int value, string unused)[] choices)
        {
            string assetName = title.Replace(" ", "_");
            string path = $"Assets/Resources/Events/{assetName}.asset";
            if (AssetDatabase.LoadAssetAtPath<EventData>(path) != null) return;

            var ev = ScriptableObject.CreateInstance<EventData>();
            ev.Title       = title;
            ev.Description = desc;
            foreach (var (ct, ef, v, _) in choices)
                ev.Choices.Add(new EventChoice { Text = ct, Effect = ef, Value = v });

            AssetDatabase.CreateAsset(ev, path);
            Debug.Log($"[EventSceneSetup] 创建事件: {title}");
        }

        // ── 辅助方法 ──────────────────────────────────────────────────────────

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
                go.AddComponent<RectTransform>();   // 先加，再 SetParent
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

        private static Transform EnsureContainer(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var t = parent.Find(name);
            if (t != null) return t;

            var go = new GameObject(name);
            go.AddComponent<RectTransform>();       // 先加，再 SetParent
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            // 垂直排列选项按钮
            var vlg = go.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing            = 10f;
            vlg.childForceExpandWidth  = true;
            vlg.childForceExpandHeight = false;
            vlg.childControlHeight     = true;

            var csf = go.AddComponent<UnityEngine.UI.ContentSizeFitter>();
            csf.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            return go.transform;
        }
    }
}
#endif
