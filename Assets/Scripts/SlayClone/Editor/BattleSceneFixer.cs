#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.UI;

namespace SlayClone.Editor
{
    public static class BattleSceneFixer
    {
        [MenuItem("SlayClone/修复 slay 场景布局")]
        public static void FixBattleScene()
        {
            const string scenePath = "Assets/slay.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("未找到 Canvas"); return; }

            FixBattleLayer(canvas);
            FixEnemyContainer(canvas);
            FixHandCardContainer(canvas);
            FixPlayerPanel(canvas);
            FixPlayerCharacterView(canvas);
            FixEnergyView(canvas);
            FixRelicHUD(canvas);
            PrintInspectorChecklist();

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.Refresh();
            Debug.Log("[SlayClone] slay 场景布局修复完成");
        }

        private static GameObject FindInCanvas(Canvas canvas, string name)
        {
            var t = canvas.transform.Find(name);
            if (t != null) return t.gameObject;
            // 递归查找（两级深度应够用）
            foreach (Transform child in canvas.transform)
            {
                var t2 = child.Find(name);
                if (t2 != null) return t2.gameObject;
                foreach (Transform grandchild in child)
                {
                    var t3 = grandchild.Find(name);
                    if (t3 != null) return t3.gameObject;
                }
            }
            return null;
        }

        private static void FixBattleLayer(Canvas canvas)
        {
            var battleLayer = FindInCanvas(canvas, "BattleLayer");
            if (battleLayer == null) { Debug.LogWarning("未找到 BattleLayer"); return; }
            battleLayer.SetActive(true);
        }

        private static void FixEnemyContainer(Canvas canvas)
        {
            var container = FindInCanvas(canvas, "EnemyContainer");
            if (container == null) { Debug.LogWarning("未找到 EnemyContainer"); return; }

            var rt = container.GetComponent<RectTransform>();
            // 敌人区域：屏幕右侧
            rt.anchorMin = new Vector2(0.45f, 0.22f);
            rt.anchorMax = new Vector2(0.95f, 0.88f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var hlg = container.GetComponent<HorizontalLayoutGroup>();
            if (hlg == null) hlg = container.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing                = 40f;
            hlg.childAlignment         = TextAnchor.MiddleCenter;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = false;
            hlg.padding                = new RectOffset(20, 20, 0, 0);
        }

        private static void FixPlayerCharacterView(Canvas canvas)
        {
            var battleLayer = FindInCanvas(canvas, "BattleLayer");
            if (battleLayer == null) { Debug.LogWarning("未找到 BattleLayer"); return; }

            var playerGo = FindInCanvas(canvas, "PlayerCharacter");
            if (playerGo == null)
            {
                playerGo = new GameObject("PlayerCharacter");
                playerGo.transform.SetParent(battleLayer.transform, false);
            }

            var rt = playerGo.GetComponent<RectTransform>();
            if (rt == null) rt = playerGo.AddComponent<RectTransform>();
            // 与 EnemyView 同尺寸（180×280），置于左侧中央
            rt.anchorMin        = new Vector2(0.18f, 0.58f);
            rt.anchorMax        = new Vector2(0.18f, 0.58f);
            rt.pivot            = new Vector2(0.5f, 0.5f);
            rt.sizeDelta        = new Vector2(180f, 280f);
            rt.anchoredPosition = Vector2.zero;

            var view = playerGo.GetComponent<PlayerCharacterView>();
            if (view == null) view = playerGo.AddComponent<PlayerCharacterView>();

            // Body（角色占位色块）
            var bodyT = playerGo.transform.Find("Body");
            GameObject bodyGo;
            if (bodyT == null)
            {
                bodyGo = new GameObject("Body");
                bodyGo.transform.SetParent(playerGo.transform, false);
                var bodyImg = bodyGo.AddComponent<Image>();
                bodyImg.color = new Color(0.25f, 0.45f, 0.75f);
            }
            else { bodyGo = bodyT.gameObject; }
            var bodyRt = bodyGo.GetComponent<RectTransform>();
            if (bodyRt == null) bodyRt = bodyGo.AddComponent<RectTransform>();
            bodyRt.anchorMin = new Vector2(0.1f, 0.25f);
            bodyRt.anchorMax = new Vector2(0.9f, 0.95f);
            bodyRt.offsetMin = bodyRt.offsetMax = Vector2.zero;
            view.Body = bodyGo.GetComponent<Image>();

            // HpBar
            var hpBarT = playerGo.transform.Find("HpBar");
            GameObject hpBarGo;
            if (hpBarT == null)
            {
                hpBarGo = new GameObject("HpBar");
                hpBarGo.transform.SetParent(playerGo.transform, false);
                var slider = hpBarGo.AddComponent<Slider>();
                slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f;

                var bgGo = new GameObject("BG");
                bgGo.transform.SetParent(hpBarGo.transform, false);
                var bgRt = bgGo.AddComponent<RectTransform>();
                bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
                bgRt.offsetMin = bgRt.offsetMax = Vector2.zero;
                bgGo.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);

                var fillArea = new GameObject("FillArea");
                fillArea.transform.SetParent(hpBarGo.transform, false);
                var fillAreaRt = fillArea.AddComponent<RectTransform>();
                fillAreaRt.anchorMin = Vector2.zero; fillAreaRt.anchorMax = Vector2.one;
                fillAreaRt.offsetMin = fillAreaRt.offsetMax = Vector2.zero;
                var fill = new GameObject("Fill");
                fill.transform.SetParent(fillArea.transform, false);
                var fillRt = fill.AddComponent<RectTransform>();
                fillRt.anchorMin = Vector2.zero; fillRt.anchorMax = Vector2.one;
                fillRt.offsetMin = fillRt.offsetMax = Vector2.zero;
                fill.AddComponent<Image>().color = new Color(0.8f, 0.15f, 0.15f);
                slider.fillRect = fillRt;
            }
            else { hpBarGo = hpBarT.gameObject; }
            var hpBarRt2 = hpBarGo.GetComponent<RectTransform>();
            if (hpBarRt2 == null) hpBarRt2 = hpBarGo.AddComponent<RectTransform>();
            hpBarRt2.anchorMin = new Vector2(0f, 0.14f);
            hpBarRt2.anchorMax = new Vector2(1f, 0.22f);
            hpBarRt2.offsetMin = hpBarRt2.offsetMax = Vector2.zero;
            view.HpBar = hpBarGo.GetComponent<Slider>();

            // HpText
            var hpTextT = playerGo.transform.Find("HpText");
            GameObject hpTextGo;
            if (hpTextT == null)
            {
                hpTextGo = new GameObject("HpText");
                hpTextGo.transform.SetParent(playerGo.transform, false);
                var tmp = hpTextGo.AddComponent<TMPro.TextMeshProUGUI>();
                tmp.text = "80/80"; tmp.fontSize = 12;
                tmp.color = Color.white;
                tmp.alignment = TMPro.TextAlignmentOptions.Center;
                SlayEditorUtils.ApplyFont(tmp);
            }
            else { hpTextGo = hpTextT.gameObject; }
            var hpTextRt = hpTextGo.GetComponent<RectTransform>();
            if (hpTextRt == null) hpTextRt = hpTextGo.AddComponent<RectTransform>();
            hpTextRt.anchorMin = new Vector2(0f, 0.14f);
            hpTextRt.anchorMax = new Vector2(1f, 0.22f);
            hpTextRt.offsetMin = hpTextRt.offsetMax = Vector2.zero;
            view.HpText = hpTextGo.GetComponent<TMPro.TextMeshProUGUI>();

            // BlockGroup
            var blockGroupT = playerGo.transform.Find("BlockGroup");
            GameObject blockGroupGo;
            if (blockGroupT == null)
            {
                blockGroupGo = new GameObject("BlockGroup");
                blockGroupGo.transform.SetParent(playerGo.transform, false);
                blockGroupGo.AddComponent<RectTransform>();
                var blockImg = new GameObject("Icon");
                blockImg.transform.SetParent(blockGroupGo.transform, false);
                blockImg.AddComponent<Image>().color = new Color(0.25f, 0.55f, 0.95f);
                var blockText = new GameObject("BlockText");
                blockText.transform.SetParent(blockGroupGo.transform, false);
                var btRt = blockText.AddComponent<RectTransform>();
                btRt.anchorMin = Vector2.zero; btRt.anchorMax = Vector2.one;
                btRt.offsetMin = btRt.offsetMax = Vector2.zero;
                var tmp = blockText.AddComponent<TMPro.TextMeshProUGUI>();
                tmp.text = "0"; tmp.fontSize = 16;
                tmp.color = Color.white;
                tmp.alignment = TMPro.TextAlignmentOptions.Center;
                SlayEditorUtils.ApplyFont(tmp);
                view.BlockText = tmp;
            }
            else { blockGroupGo = blockGroupT.gameObject; }
            var blockGroupRt = blockGroupGo.GetComponent<RectTransform>();
            if (blockGroupRt == null) blockGroupRt = blockGroupGo.AddComponent<RectTransform>();
            blockGroupRt.anchorMin = new Vector2(0f, 0.05f);
            blockGroupRt.anchorMax = new Vector2(0.35f, 0.14f);
            blockGroupRt.offsetMin = blockGroupRt.offsetMax = Vector2.zero;
            blockGroupGo.SetActive(false);
            view.BlockGroup = blockGroupGo;

            // BuffContainer
            var buffT = playerGo.transform.Find("BuffContainer");
            GameObject buffGo;
            if (buffT == null)
            {
                buffGo = new GameObject("BuffContainer");
                buffGo.transform.SetParent(playerGo.transform, false);
                var hlg = buffGo.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 4f;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;
            }
            else { buffGo = buffT.gameObject; }
            var buffRt = buffGo.GetComponent<RectTransform>();
            if (buffRt == null) buffRt = buffGo.AddComponent<RectTransform>();
            buffRt.anchorMin = new Vector2(0f, 0f);
            buffRt.anchorMax = new Vector2(1f, 0.05f);
            buffRt.offsetMin = buffRt.offsetMax = Vector2.zero;
            view.BuffContainer = buffGo.transform;

            // 绑定到 BattleSceneSetup
            var battleSetup = Object.FindObjectOfType<BattleSceneSetup>();
            if (battleSetup != null)
            {
                battleSetup.PlayerCharacterView = view;
                EditorUtility.SetDirty(battleSetup);
                Debug.Log("[BattleSceneFixer] PlayerCharacterView 已绑定到 BattleSceneSetup");
            }
        }

        private static void FixHandCardContainer(Canvas canvas)
        {
            var container = FindInCanvas(canvas, "HandCardContainer");
            if (container == null) { Debug.LogWarning("未找到 HandCardContainer"); return; }

            var rt = container.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var hcv = container.GetComponent<HandCardView>();
            if (hcv == null) hcv = container.AddComponent<HandCardView>();
            hcv.ArcCenterOffsetY = -200f;
            hcv.ArcRadius        = 700f;
            hcv.SpreadAngle      = 40f;

            Debug.Log("[BattleSceneFixer] HandCardView 布局参数已更新");
        }

        private static void FixPlayerPanel(Canvas canvas)
        {
            var panel = FindInCanvas(canvas, "PlayerPanel");
            if (panel == null)
            {
                var battleLayer = FindInCanvas(canvas, "BattleLayer");
                if (battleLayer == null) return;
                panel = new GameObject("PlayerPanel");
                panel.transform.SetParent(battleLayer.transform, false);
                panel.AddComponent<RectTransform>();
            }

            var rt = panel.GetComponent<RectTransform>();
            // 左侧底部，主角脚下显示 HP 数字
            rt.anchorMin        = new Vector2(0f, 0f);
            rt.anchorMax        = new Vector2(0f, 0f);
            rt.pivot            = new Vector2(0f, 0f);
            rt.sizeDelta        = new Vector2(200f, 52f);
            rt.anchoredPosition = new Vector2(20f, 200f);

            var hud = panel.GetComponent<UI.PlayerHUDView>();
            if (hud == null) hud = panel.AddComponent<UI.PlayerHUDView>();

            // HpBar
            var hpBarT = panel.transform.Find("HpBar");
            if (hpBarT == null)
            {
                var hpBarGo = new GameObject("HpBar");
                hpBarGo.transform.SetParent(panel.transform, false);
                var hpBarRt = hpBarGo.AddComponent<RectTransform>();
                hpBarRt.anchorMin = new Vector2(0f, 0.5f);
                hpBarRt.anchorMax = new Vector2(1f, 1f);
                hpBarRt.offsetMin = hpBarRt.offsetMax = Vector2.zero;

                var slider = hpBarGo.AddComponent<Slider>();
                slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f;

                var bgGo = new GameObject("BG"); bgGo.transform.SetParent(hpBarGo.transform, false);
                var bgRt = bgGo.AddComponent<RectTransform>();
                bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
                bgRt.offsetMin = bgRt.offsetMax = Vector2.zero;
                bgGo.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);

                var fillArea   = new GameObject("Fill Area"); fillArea.transform.SetParent(hpBarGo.transform, false);
                var fillAreaRt = fillArea.AddComponent<RectTransform>();
                fillAreaRt.anchorMin = Vector2.zero; fillAreaRt.anchorMax = Vector2.one;
                fillAreaRt.offsetMin = fillAreaRt.offsetMax = Vector2.zero;
                var fill   = new GameObject("Fill"); fill.transform.SetParent(fillArea.transform, false);
                var fillRt = fill.AddComponent<RectTransform>();
                fillRt.anchorMin = Vector2.zero; fillRt.anchorMax = Vector2.one;
                fillRt.offsetMin = fillRt.offsetMax = Vector2.zero;
                fill.AddComponent<Image>().color = new Color(0.8f, 0.15f, 0.15f);
                slider.fillRect = fillRt;

                hud.HpBar = slider;
            }
            else { hud.HpBar = hpBarT.GetComponent<Slider>(); }

            // HpText
            var hpTextT = panel.transform.Find("HpText");
            if (hpTextT == null)
            {
                var hpTextGo = new GameObject("HpText");
                hpTextGo.transform.SetParent(panel.transform, false);
                var hpTextRt = hpTextGo.AddComponent<RectTransform>();
                hpTextRt.anchorMin = new Vector2(0f, 0f);
                hpTextRt.anchorMax = new Vector2(1f, 0.5f);
                hpTextRt.offsetMin = hpTextRt.offsetMax = Vector2.zero;
                var tmp = hpTextGo.AddComponent<TMPro.TextMeshProUGUI>();
                tmp.text = "80/80"; tmp.fontSize = 14;
                tmp.color = Color.white;
                tmp.alignment = TMPro.TextAlignmentOptions.Center;
                SlayEditorUtils.ApplyFont(tmp);
                hud.HpText = tmp;
            }
            else { hud.HpText = hpTextT.GetComponent<TMPro.TextMeshProUGUI>(); }

            // 绑定到 BattleSceneSetup
            var battleSetup = Object.FindObjectOfType<UI.BattleSceneSetup>();
            if (battleSetup != null)
            {
                battleSetup.PlayerHUD = hud;
                EditorUtility.SetDirty(battleSetup);
                Debug.Log("[BattleSceneFixer] PlayerHUD 已绑定到 BattleSceneSetup");
            }
        }

        private static void FixEnergyView(Canvas canvas)
        {
            var battleLayer = FindInCanvas(canvas, "BattleLayer");
            if (battleLayer == null) { Debug.LogWarning("未找到 BattleLayer，跳过 EnergyView"); return; }

            var energyGo = FindInCanvas(canvas, "EnergyView");
            if (energyGo == null)
            {
                energyGo = new GameObject("EnergyView");
                energyGo.transform.SetParent(battleLayer.transform, false);
            }

            var rt = energyGo.GetComponent<RectTransform>();
            if (rt == null) rt = energyGo.AddComponent<RectTransform>();
            // 底部左侧，主角脚下
            rt.anchorMin        = new Vector2(0f, 0f);
            rt.anchorMax        = new Vector2(0f, 0f);
            rt.pivot            = new Vector2(0f, 0f);
            rt.sizeDelta        = new Vector2(180f, 52f);
            rt.anchoredPosition = new Vector2(20f, 260f);

            var ev = energyGo.GetComponent<UI.EnergyView>();
            if (ev == null) ev = energyGo.AddComponent<UI.EnergyView>();

            // OrbContainer（水平排列能量球）
            var orbT = energyGo.transform.Find("OrbContainer");
            GameObject orbGo;
            if (orbT == null)
            {
                orbGo = new GameObject("OrbContainer");
                orbGo.transform.SetParent(energyGo.transform, false);
                var orbRt = orbGo.AddComponent<RectTransform>();
                orbRt.anchorMin = new Vector2(0f, 0.45f);
                orbRt.anchorMax = new Vector2(1f, 1f);
                orbRt.offsetMin = orbRt.offsetMax = Vector2.zero;
                var hlg = orbGo.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing               = 6f;
                hlg.childAlignment        = TextAnchor.MiddleLeft;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;
                hlg.padding               = new RectOffset(4, 4, 4, 4);
            }
            else { orbGo = orbT.gameObject; }
            ev.OrbContainer = orbGo.transform;
            ev.OrbSize      = 26f;
            ev.OrbSpacing   = 6f;

            // EnergyLabel（文字：当前/最大）
            var labelT = energyGo.transform.Find("EnergyLabel");
            GameObject labelGo;
            if (labelT == null)
            {
                labelGo = new GameObject("EnergyLabel");
                labelGo.transform.SetParent(energyGo.transform, false);
                var labelRt = labelGo.AddComponent<RectTransform>();
                labelRt.anchorMin = new Vector2(0f, 0f);
                labelRt.anchorMax = new Vector2(1f, 0.45f);
                labelRt.offsetMin = labelRt.offsetMax = Vector2.zero;
                var tmp = labelGo.AddComponent<TMPro.TextMeshProUGUI>();
                tmp.text      = "3/3";
                tmp.fontSize  = 15;
                tmp.color     = new Color(0.85f, 0.85f, 1f);
                tmp.alignment = TMPro.TextAlignmentOptions.Left;
                SlayEditorUtils.ApplyFont(tmp);
                ev.EnergyLabel = tmp;
            }
            else
            {
                ev.EnergyLabel = labelT.GetComponent<TMPro.TextMeshProUGUI>();
            }

            // 绑定到 BattleSceneSetup
            var battleSetup = Object.FindObjectOfType<UI.BattleSceneSetup>();
            if (battleSetup != null)
            {
                battleSetup.EnergyView = ev;
                EditorUtility.SetDirty(battleSetup);
                Debug.Log("[BattleSceneFixer] EnergyView 已绑定到 BattleSceneSetup");
            }
        }

        private static void FixRelicHUD(Canvas canvas)
        {
            // 遗物栏挂在 HUDLayer 上，位于屏幕左上角
            var hudLayer = FindInCanvas(canvas, "HUDLayer");
            if (hudLayer == null)
            {
                Debug.LogWarning("[BattleSceneFixer] 未找到 HUDLayer，跳过遗物 HUD");
                return;
            }

            var relicBar = FindInCanvas(canvas, "RelicBar");
            if (relicBar == null)
            {
                relicBar = new GameObject("RelicBar");
                relicBar.transform.SetParent(hudLayer.transform, false);
            }

            var rt = relicBar.GetComponent<RectTransform>();
            if (rt == null) rt = relicBar.AddComponent<RectTransform>();
            rt.anchorMin        = new Vector2(0f, 1f);
            rt.anchorMax        = new Vector2(0f, 1f);
            rt.pivot            = new Vector2(0f, 1f);
            rt.sizeDelta        = new Vector2(300f, 56f);
            rt.anchoredPosition = new Vector2(10f, -10f);

            var hud = relicBar.GetComponent<RelicHUDView>();
            if (hud == null) hud = relicBar.AddComponent<RelicHUDView>();

            // 创建图标容器
            var containerT = relicBar.transform.Find("Icons");
            GameObject container;
            if (containerT == null)
            {
                container = new GameObject("Icons");
                container.transform.SetParent(relicBar.transform, false);
                var containerRt = container.AddComponent<RectTransform>();
                containerRt.anchorMin = Vector2.zero;
                containerRt.anchorMax = Vector2.one;
                containerRt.offsetMin = containerRt.offsetMax = Vector2.zero;

                var hlg = container.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing                = 6f;
                hlg.childAlignment         = TextAnchor.MiddleLeft;
                hlg.childForceExpandWidth  = false;
                hlg.childForceExpandHeight = false;
                hlg.padding                = new RectOffset(4, 4, 4, 4);
            }
            else
            {
                container = containerT.gameObject;
            }

            hud.IconContainer = container.transform;

            // 同步到 BattleSceneSetup
            var battleSetup = Object.FindObjectOfType<BattleSceneSetup>();
            if (battleSetup != null)
            {
                battleSetup.RelicHUD = hud;
                EditorUtility.SetDirty(battleSetup);
                Debug.Log("[BattleSceneFixer] RelicHUD 已绑定到 BattleSceneSetup");
            }
            else
            {
                Debug.LogWarning("[BattleSceneFixer] 未找到 BattleSceneSetup，请手动拖入 RelicHUD");
            }
        }

        private static void PrintInspectorChecklist()
        {
            var hcv = Object.FindObjectsOfTypeAll(typeof(HandCardView)) as HandCardView[];
            Debug.Log("=== Inspector Checklist ===");
            if (hcv != null && hcv.Length > 0)
                Debug.Log($"HandCardView: 已找到 | CardPrefab = {(hcv[0].CardPrefab != null ? hcv[0].CardPrefab.name : "❌ 未赋值！请拖入 CardView.prefab")}");
            else
                Debug.Log("❌ HandCardView: 未找到组件");

            var bs = Object.FindObjectOfType<BattleSceneSetup>();
            Debug.Log(bs != null
                ? $"BattleSceneSetup: 已找到 | EnemyViewPrefab = {(bs.EnemyViewPrefab != null ? bs.EnemyViewPrefab.name : "❌ 未赋值")}"
                : "❌ BattleSceneSetup: 未找到");

            var bi = Object.FindObjectOfType<BattleInitializer>();
            if (bi != null)
                Debug.Log($"BattleInitializer: 已找到 | TestDeck={bi.TestDeck?.Count ?? 0} | TestEnemies={bi.TestEnemies?.Count ?? 0}");
        }
    }
}
#endif
