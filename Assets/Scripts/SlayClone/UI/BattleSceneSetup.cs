using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Battle;

namespace SlayClone.UI
{
    public class BattleSceneSetup : MonoBehaviour
    {
        [Header("战场区域")]
        public HandCardView HandCardView;
        public Transform EnemyContainer;
        public PlayerCharacterView PlayerCharacterView;

        [Header("HUD 组件")]
        public PlayerHUDView PlayerHUD;
        public EnergyView EnergyView;
        public DeckStatusView DeckStatus;

        [Header("全局 HUD")]
        public TextMeshProUGUI TurnText;
        public Button EndTurnButton;
        public TextMeshProUGUI EndTurnBtnText;

        [Header("预制体")]
        public GameObject EnemyViewPrefab;

        [Header("遗物 HUD")]
        public RelicHUDView RelicHUD;

        private BattleContext _ctx;

        private void Start()   => Invoke(nameof(Init), 0f);
        private void OnEnable() => Invoke(nameof(Init), 0f);

        private void Init()
        {
            // 守卫：只在 Battle 阶段才初始化，防止场景启动时 BattleLayer 处于激活状态导致误触发
            if (GameManager.Instance != null && GameManager.Instance.CurrentPhase != GamePhase.Battle)
                return;

            var bi = BattleInitializer.Instance;
            if (bi == null || bi.Context == null)
            {
                Debug.LogError("[BattleSceneSetup] BattleInitializer 未就绪");
                return;
            }

            // 防止 Start 和 OnEnable 在同一帧双重调用
            CancelInvoke(nameof(Init));

            _ctx = bi.Context;

            // 清理上一场残留的敌人
            foreach (Transform t in EnemyContainer) Destroy(t.gameObject);

            if (HandCardView != null)
                HandCardView.Init(_ctx.Deck);
            else
                Debug.LogError("[BattleSceneSetup] HandCardView 未赋值");

            PlayerCharacterView?.Setup(_ctx);
            PlayerHUD?.Setup(_ctx);
            EnergyView?.Setup(_ctx);
            DeckStatus?.Setup(_ctx.Deck);

            SpawnEnemyViews();
            BindGlobalHUD();

            // 初始化遗物 HUD
            var rm = GameManager.Instance?.RelicManager;
            if (RelicHUD != null && rm != null)
                RelicHUD.Setup(rm);

            bi.LaunchFSM();
        }

        private void SpawnEnemyViews()
        {
            if (EnemyViewPrefab == null)
            {
                Debug.LogError("[BattleSceneSetup] EnemyViewPrefab 未赋值");
                return;
            }
            foreach (var enemy in _ctx.Enemies)
            {
                var go   = Instantiate(EnemyViewPrefab, EnemyContainer);
                var view = go.GetComponent<EnemyView>();
                view.Setup(enemy);
            }
        }

        private void BindGlobalHUD()
        {
            _ctx.OnBattleEvent += OnBattleEvent;

            // Inspector 没有赋值时自动创建结束回合按钮
            if (EndTurnButton == null)
                AutoCreateEndTurnButton();

            RefreshGlobalHUD();

            if (EndTurnButton)
                EndTurnButton.onClick.AddListener(OnEndTurnClicked);

            // 订阅状态切换：出牌后从 CardResolve 返回 PlayerTurn 时不会触发任何 BattleEvent
            // 必须监听 OnStateChanged 才能及时恢复 EndTurnButton 可交互状态
            var fsm = BattleInitializer.Instance?.StateMachine;
            if (fsm != null)
                fsm.OnStateChanged += OnFsmStateChanged;
        }

        private void AutoCreateEndTurnButton()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null) canvas = FindObjectOfType<Canvas>();
            if (canvas == null) return;

            // 容器
            var go = new GameObject("EndTurnButton", typeof(RectTransform));
            go.transform.SetParent(canvas.transform, false);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-20f, 20f);
            rt.sizeDelta        = new Vector2(160f, 52f);

            // 背景色
            var img = go.AddComponent<Image>();
            img.color = new Color(0.18f, 0.55f, 0.25f);

            EndTurnButton = go.AddComponent<Button>();
            var colors = EndTurnButton.colors;
            colors.normalColor      = new Color(0.18f, 0.55f, 0.25f);
            colors.highlightedColor = new Color(0.25f, 0.72f, 0.35f);
            colors.pressedColor     = new Color(0.12f, 0.38f, 0.18f);
            colors.disabledColor    = new Color(0.3f,  0.3f,  0.3f,  0.6f);
            EndTurnButton.colors = colors;

            // 文字
            var textGo = new GameObject("Text", typeof(RectTransform));
            textGo.transform.SetParent(go.transform, false);

            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.sizeDelta = Vector2.zero;

            EndTurnBtnText       = textGo.AddComponent<TextMeshProUGUI>();
            EndTurnBtnText.text  = "结束回合";
            EndTurnBtnText.fontSize = 20;
            EndTurnBtnText.alignment = TextAlignmentOptions.Center;
            EndTurnBtnText.color = Color.white;
        }

        private void OnFsmStateChanged(BattleStateType from, BattleStateType to)
        {
            RefreshGlobalHUD();
        }

        private void OnEndTurnClicked()
        {
            var fsm = BattleInitializer.Instance?.StateMachine;
            if (fsm?.CurrentState == BattleStateType.PlayerTurn)
                fsm.EndPlayerTurn();
        }

        private void OnBattleEvent(BattleEventType type, object _)
        {
            if (type is BattleEventType.TurnStart
                     or BattleEventType.TurnEnd
                     or BattleEventType.CardPlayed
                     or BattleEventType.BattleWon
                     or BattleEventType.PlayerDied)
                RefreshGlobalHUD();
        }

        private void RefreshGlobalHUD()
        {
            if (TurnText) TurnText.text = $"第 {_ctx.Turn} 回合";

            bool isPlayerTurn = BattleInitializer.Instance?.StateMachine.CurrentState
                                == BattleStateType.PlayerTurn;
            if (EndTurnButton)  EndTurnButton.interactable = isPlayerTurn;
            if (EndTurnBtnText) EndTurnBtnText.color = isPlayerTurn
                ? Color.white
                : new Color(0.5f, 0.5f, 0.5f);
        }

        private void OnDestroy()
        {
            if (_ctx != null) _ctx.OnBattleEvent -= OnBattleEvent;

            var fsm = BattleInitializer.Instance?.StateMachine;
            if (fsm != null)
                fsm.OnStateChanged -= OnFsmStateChanged;
        }
    }
}
