using SlayClone.Battle;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 护甲基石：回合开始获得 4 点格挡
    public class StoneSkinEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.TurnStart) return;

            ctx.Player.GainBlock(4);
            ctx.DispatchEvent(BattleEventType.BlockGained, (ctx.Player, 4));
            Debug.Log("[护甲基石] 获得 4 点格挡");
        }
    }
}
