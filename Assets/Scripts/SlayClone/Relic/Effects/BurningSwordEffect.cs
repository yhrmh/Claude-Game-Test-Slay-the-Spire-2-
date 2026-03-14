using SlayClone.Battle;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 燃烧之剑：回合开始对所有敌人造成 1 点伤害
    public class BurningSwordEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.TurnStart) return;

            foreach (var enemy in ctx.Enemies)
            {
                if (!enemy.IsAlive) continue;
                enemy.TakeDamage(1);
                ctx.DispatchEvent(BattleEventType.DamageDealt, (enemy, 1));
                if (!enemy.IsAlive)
                    ctx.DispatchEvent(BattleEventType.EnemyDied, enemy);
            }
            Debug.Log("[燃烧之剑] 对所有敌人造成 1 点伤害");
        }
    }
}
