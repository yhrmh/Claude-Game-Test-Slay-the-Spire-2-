using SlayClone.Battle;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 仪式匕首：战斗开始时获得 1 层力量
    public class RitualDaggerEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.BattleStart) return;
            ctx.Player.ApplyBuff(BuffId.Strength, 1);
            ctx.DispatchEvent(BattleEventType.BuffApplied, (ctx.Player, BuffId.Strength));
            Debug.Log("[仪式匕首] 战斗开始获得 1 层力量");
        }
    }
}
