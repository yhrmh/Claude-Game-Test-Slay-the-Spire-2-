using SlayClone.Battle;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 黄金盾：战斗开始时获得 10 点格挡
    public class GoldenShieldEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.BattleStart) return;
            ctx.Player.GainBlock(10);
            ctx.DispatchEvent(BattleEventType.BlockGained, (ctx.Player, 10));
            Debug.Log("[黄金盾] 战斗开始获得 10 点格挡");
        }
    }
}
