using System.Collections.Generic;
using UnityEngine;
using SlayClone.Battle;

namespace SlayClone.UI
{
    public class HandCardView : MonoBehaviour
    {
        public static HandCardView Instance { get; private set; }

        [Header("配置")]
        public GameObject CardPrefab;
        [Tooltip("扇形总角度（度）")]
        public float SpreadAngle = 40f;
        [Tooltip("弧线半径（UI 单位）")]
        public float ArcRadius = 700f;
        [Tooltip("卡牌在 HandCardContainer 内的 Y 坐标基准，负值向下")]
        public float ArcCenterOffsetY = -200f;

        private readonly List<CardView> _views = new();
        private CardView _selected;

        private DeckManager _deck;

        private void Awake() => Instance = this;

        public void Init(DeckManager deck)
        {
            if (CardPrefab == null)
            {
                Debug.LogError("[HandCardView] CardPrefab 未赋值，请在 Inspector 中拖入 CardView.prefab");
                return;
            }

            // 取消旧订阅，清理旧手牌
            if (_deck != null)
            {
                _deck.OnCardDrawn     -= OnCardDrawn;
                _deck.OnCardDiscarded -= OnCardDiscarded;
                _deck.OnCardExhausted -= OnCardDiscarded;
            }
            foreach (var v in _views) if (v != null) Destroy(v.gameObject);
            _views.Clear();
            _selected = null;
            // 清理残留的 CardView（PlayOutAnimation 移出 _views 后还未销毁的）
            foreach (Transform child in transform) Destroy(child.gameObject);

            _deck = deck;
            deck.OnCardDrawn     += OnCardDrawn;
            deck.OnCardDiscarded += OnCardDiscarded;
            deck.OnCardExhausted += OnCardDiscarded;
            Debug.Log("[HandCardView] 初始化完成，已订阅 DeckManager 事件");
        }

        private void OnCardDiscarded(CardInstance card) => RemoveView(card);

        // ── 事件处理 ─────────────────────────────────────────────────

        private void OnCardDrawn(CardInstance card)
        {
            if (CardPrefab == null) return;
            Debug.Log($"[HandCardView] 抽牌: {card.Data.CardName}，当前手牌数: {_views.Count + 1}");
            var go   = Instantiate(CardPrefab, transform);
            var view = go.GetComponent<CardView>();
            view.Setup(card);
            _views.Add(view);
            Arrange();
        }

        private void RemoveView(CardInstance card)
        {
            var view = _views.Find(v => v.CardInstance == card);
            if (view == null) return;
            if (_selected == view) _selected = null;
            _views.Remove(view);
            view.PlayOutAnimation();
            Arrange();
        }

        // ── 扇形布局 ─────────────────────────────────────────────────

        private void Arrange()
        {
            int n = _views.Count;
            for (int i = 0; i < n; i++)
            {
                float t        = n > 1 ? (float)i / (n - 1) : 0.5f;
                float angleDeg = Mathf.Lerp(-SpreadAngle * 0.5f, SpreadAngle * 0.5f, t);
                float angleRad = angleDeg * Mathf.Deg2Rad;

                float x = Mathf.Sin(angleRad) * ArcRadius;
                float y = ArcCenterOffsetY + ArcRadius * (1f - Mathf.Cos(angleRad));

                // 旋转角度略小于弧度角，视觉更自然
                _views[i].SetBasePose(new Vector3(x, y, 0f), -angleDeg * 0.55f);
            }
        }

        // ── 交互 ─────────────────────────────────────────────────────

        public void OnCardClicked(CardView view)
        {
            var fsm = BattleInitializer.Instance?.StateMachine;
            if (fsm == null || fsm.CurrentState != BattleStateType.PlayerTurn) return;

            var ctx = BattleInitializer.Instance.Context;
            if (ctx.Energy < view.CardInstance.ActualCost) return;

            // 再次点击已选中的牌 → 取消
            if (_selected == view) { Deselect(); return; }

            Deselect();
            _selected = view;
            view.SetSelected(true);

            var target = view.CardInstance.Data.TargetType;
            if (target is CardTargetType.Self or CardTargetType.None or CardTargetType.AllEnemies)
                PlaySelected(null);
            // CardTargetType.Enemy → 等待 EnemyView.OnPointerClick 回调
        }

        // 由 EnemyView 调用
        public void OnEnemyClicked(EnemyStats enemy)
        {
            if (_selected == null) return;
            if (_selected.CardInstance.Data.TargetType != CardTargetType.Enemy) return;
            PlaySelected(enemy);
        }

        private void PlaySelected(EnemyStats target)
        {
            if (_selected == null) return;
            var card = _selected.CardInstance;
            Deselect();
            BattleInitializer.Instance.StateMachine.PlayCard(card, target);
        }

        private void Deselect()
        {
            _selected?.SetSelected(false);
            _selected = null;
        }
    }
}
