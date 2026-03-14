using SlayClone.Battle;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 能量水晶：战斗开始时永久 +1 最大能量
    public class EnergyCrystalEffect : IRelicEffect
    {
        private bool _applied;

        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.BattleStart || _applied) return;
            ctx.MaxEnergy += 1;
            _applied = true;
            Debug.Log("[能量水晶] 最大能量 +1");
        }
    }
}
