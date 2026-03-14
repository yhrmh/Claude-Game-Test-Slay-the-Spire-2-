using UnityEngine;

namespace SlayClone.Battle
{
    public class BattleEndState : IBattleState
    {
        public void Enter(BattleContext ctx)
        {
            ctx.Result = ctx.Player.IsAlive ? BattleResult.Victory : BattleResult.Defeat;
            ctx.DispatchEvent(ctx.Result == BattleResult.Victory
                ? BattleEventType.BattleWon
                : BattleEventType.PlayerDied, ctx.Result);

            Debug.Log($"[Battle] 战斗结束：{ctx.Result}");
        }

        public void Exit(BattleContext ctx) { }

        public BattleStateType? Tick(BattleContext ctx) => null;
    }
}
