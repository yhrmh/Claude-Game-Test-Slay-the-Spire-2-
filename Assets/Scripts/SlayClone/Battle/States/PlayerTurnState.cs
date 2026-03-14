using UnityEngine;

namespace SlayClone.Battle
{
    public class PlayerTurnState : IBattleState
    {
        public void Enter(BattleContext ctx)
        {
            // 只有从 EnemyTurn 进入才算新回合；从 CardResolve 返回是同一回合继续
            if (ctx.PreviousStateType == BattleStateType.CardResolve) return;

            ctx.Turn++;
            ctx.Energy = ctx.MaxEnergy;
            ctx.Player.ClearBlock();

            ctx.Deck.DrawCards(5);
            ctx.DispatchEvent(BattleEventType.TurnStart, ctx.Turn);
        }

        // 弃牌和 TurnEnd 事件由 EnemyTurnState.Enter 负责，这里不做任何事
        // 原因：Exit 同时在"打牌→CardResolve"和"结束回合→EnemyTurn"时触发
        // 只有真正进入敌人回合才应该弃牌，不能在出牌时把全手牌清了
        public void Exit(BattleContext ctx) { }

        // PlayerTurn 是等待玩家输入的状态，不主动推进
        public BattleStateType? Tick(BattleContext ctx)
        {
            if (!ctx.Player.IsAlive)
                return BattleStateType.BattleEnd;
            return null;
        }
    }
}
