using System;
using System.Collections.Generic;
using SlayClone;

namespace SlayClone.Battle
{
    public class BattleContext
    {
        public CharacterStats Player;
        public List<EnemyStats> Enemies = new();
        public DeckManager Deck;
        public int Energy;
        public int MaxEnergy = 3;
        public int Turn;

        public CardInstance PendingCard;
        public EnemyStats TargetEnemy;

        public BattleResult Result = BattleResult.None;

        // 标记当前是否为 Boss / Elite 战，决定胜利后走哪条流程
        public bool IsBoss;
        public bool IsElite;

        // 上一个状态类型，供 PlayerTurnState 判断是否新回合
        public BattleStateType PreviousStateType = BattleStateType.BattleEnd;

        public event Action<BattleEventType, object> OnBattleEvent;

        public void DispatchEvent(BattleEventType type, object data = null)
            => OnBattleEvent?.Invoke(type, data);

        public bool AllEnemiesDead()
        {
            foreach (var e in Enemies)
                if (e.IsAlive) return false;
            return true;
        }
    }
}
