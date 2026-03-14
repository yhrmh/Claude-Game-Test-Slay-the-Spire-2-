#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SlayClone.Editor
{
    public static class SceneCreator
    {
        [MenuItem("SlayClone/创建 slay 场景")]
        public static void CreateSlayScene()
        {
            // 1. 新建场景
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 2. Main Camera
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.06f, 0.12f);
            cam.orthographic = false;
            cam.fieldOfView = 60f;
            camGo.AddComponent<AudioListener>();
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0, 0, -10);

            // 3. Directional Light
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);

            // 4. EventSystem（UGUI 需要）
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // 5. GameManager
            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();

            // 6. Canvas（根画布）
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // 7. UI Layers
            gm.MapLayer    = CreateLayer(canvasGo, "MapLayer",    false);
            gm.BattleLayer = CreateLayer(canvasGo, "BattleLayer", false);
            gm.RewardLayer = CreateLayer(canvasGo, "RewardLayer", false);
            gm.ShopLayer   = CreateLayer(canvasGo, "ShopLayer",   false);
            gm.EventLayer  = CreateLayer(canvasGo, "EventLayer",  false);
            gm.HUDLayer    = CreateLayer(canvasGo, "HUDLayer",    false);

            // 每个 Layer 内添加占位子节点
            CreatePlaceholder(gm.BattleLayer, "HandCardContainer");
            CreatePlaceholder(gm.BattleLayer, "EnemyContainer");
            CreatePlaceholder(gm.BattleLayer, "PlayerPanel");
            CreatePlaceholder(gm.BattleLayer, "EndTurnButton");
            CreatePlaceholder(gm.BattleLayer, "EnergyDisplay");

            CreatePlaceholder(gm.MapLayer, "MapNodeContainer");
            CreatePlaceholder(gm.MapLayer, "PathLineContainer");

            CreatePlaceholder(gm.RewardLayer, "CardRewardPanel");
            CreatePlaceholder(gm.RewardLayer, "GoldRewardPanel");

            CreatePlaceholder(gm.ShopLayer, "ShopPanel");
            CreatePlaceholder(gm.EventLayer, "EventPanel");
            CreatePlaceholder(gm.HUDLayer, "GoldDisplay");
            CreatePlaceholder(gm.HUDLayer, "FloorDisplay");

            // 8. Systems 节点（非 UI 逻辑系统）
            var systemsGo = new GameObject("Systems");
            CreateChild(systemsGo, "BattleSystem");
            CreateChild(systemsGo, "MapSystem");
            CreateChild(systemsGo, "AudioSystem");
            CreateChild(systemsGo, "CardDatabase");

            // 9. 保存场景
            const string scenePath = "Assets/slay.unity";
            EditorSceneManager.SaveScene(scene, scenePath);

            // 10. 加入 Build Settings
            AddSceneToBuildSettings(scenePath);

            AssetDatabase.Refresh();
            Debug.Log($"[SlayClone] slay 场景已创建：{scenePath}");
        }

        private static GameObject CreateLayer(GameObject parent, string name, bool active)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.SetActive(active);
            return go;
        }

        private static void CreatePlaceholder(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void CreateChild(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var s in scenes)
                if (s.path == scenePath) return;

            var newScenes = new EditorBuildSettingsScene[scenes.Length + 1];
            scenes.CopyTo(newScenes, 0);
            newScenes[scenes.Length] = new EditorBuildSettingsScene(scenePath, true);
            EditorBuildSettings.scenes = newScenes;
        }
    }
}
#endif
