using System.Collections.Generic;

namespace SlayClone.Battle
{
    public class EnemyTurnState : IBattleState
    {
        private bool _done;

        public void Enter(BattleContext ctx)
        {
            // 玩家回合真正结束：弃掉剩余手牌并触发 TurnEnd
            ctx.Deck.DiscardHand();
            ctx.DispatchEvent(BattleEventType.TurnEnd, ctx.Turn);

            _done = false;
            ExecuteEnemyActions(ctx);
            _done = true;
        }

        public void Exit(BattleContext ctx)
        {
            // 为所有存活敌人选择下一个意图
            foreach (var enemy in ctx.Enemies)
                if (enemy.IsAlive)
                    enemy.SelectNextIntent();
        }

        public BattleStateType? Tick(BattleContext ctx)
        {
            if (!_done) return null;

            if (!ctx.Player.IsAlive) return BattleStateType.BattleEnd;
            if (ctx.AllEnemiesDead()) return BattleStateType.BattleEnd;
            return BattleStateType.PlayerTurn;
        }

        private void ExecuteEnemyActions(BattleContext ctx)
        {
            // 玩家身上的 Poison/Burn 在敌人回合开始时 tick
            ctx.Player.TickBuffs(dmg =>
                ctx.DispatchEvent(BattleEventType.DamageDealt, (ctx.Player, dmg)));

            if (!ctx.Player.IsAlive) return;

            foreach (var enemy in ctx.Enemies)
            {
                if (!enemy.IsAlive) continue;

                enemy.TickBuffs(dmg =>
                    ctx.DispatchEvent(BattleEventType.DamageDealt, (enemy, dmg)));

                if (!enemy.IsAlive)
                {
                    ctx.DispatchEvent(BattleEventType.EnemyDied, enemy);
                    continue;
                }

                enemy.ExecuteIntent(ctx);
            }
        }
    }
}
