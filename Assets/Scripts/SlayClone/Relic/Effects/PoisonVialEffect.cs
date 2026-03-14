using SlayClone.Battle;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 毒液瓶：每回合开始对所有敌人施加 1 层中毒
    public class PoisonVialEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.TurnStart) return;

            foreach (var enemy in ctx.Enemies)
            {
                if (!enemy.IsAlive) continue;
                enemy.ApplyBuff(BuffId.Poison, 1);
                ctx.DispatchEvent(BattleEventType.BuffApplied, (enemy, BuffId.Poison));
            }
            Debug.Log("[毒液瓶] 对所有敌人施加 1 层中毒");
        }
    }
}
