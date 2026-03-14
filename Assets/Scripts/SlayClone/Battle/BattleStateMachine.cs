using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlayClone.Battle
{
    public class BattleStateMachine
    {
        private readonly Dictionary<BattleStateType, IBattleState> _states;
        private IBattleState _current;
        private BattleStateType _currentType;
        private readonly BattleContext _ctx;

        public BattleStateType CurrentState => _currentType;
        public event Action<BattleStateType, BattleStateType> OnStateChanged;

        public BattleStateMachine(BattleContext ctx)
        {
            _ctx = ctx;
            _states = new Dictionary<BattleStateType, IBattleState>
            {
                { BattleStateType.PlayerTurn,   new PlayerTurnState() },
                { BattleStateType.CardResolve,  new CardResolveState() },
                { BattleStateType.EnemyTurn,    new EnemyTurnState() },
                { BattleStateType.BattleEnd,    new BattleEndState() }
            };
        }

        public void Start(BattleStateType initial = BattleStateType.PlayerTurn)
        {
            TransitionTo(initial);
        }

        public void Tick()
        {
            var next = _current?.Tick(_ctx);
            if (next.HasValue)
                TransitionTo(next.Value);
        }

        public void TransitionTo(BattleStateType next)
        {
            if (!_states.TryGetValue(next, out var nextState))
            {
                Debug.LogError($"[BattleStateMachine] 未找到状态: {next}");
                return;
            }

            var prev = _currentType;
            _current?.Exit(_ctx);
            _ctx.PreviousStateType = prev;  // 记录前置状态，供目标状态判断
            _currentType = next;
            _current = nextState;
            _current.Enter(_ctx);

            OnStateChanged?.Invoke(prev, next);
        }

        // 外部触发（如玩家点击结束回合、打出卡牌等）
        public void PlayCard(CardInstance card, EnemyStats target)
        {
            if (_currentType != BattleStateType.PlayerTurn) return;
            _ctx.PendingCard = card;
            _ctx.TargetEnemy = target;
            TransitionTo(BattleStateType.CardResolve);
        }

        public void EndPlayerTurn()
        {
            if (_currentType != BattleStateType.PlayerTurn) return;
            TransitionTo(BattleStateType.EnemyTurn);
        }
    }
}
