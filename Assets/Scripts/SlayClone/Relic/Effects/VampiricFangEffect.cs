using SlayClone.Battle;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 吸血牙：造成伤害时回复 1 点生命
    public class VampiricFangEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.DamageDealt) return;

            // DamageDealt 的 data 格式：(EnemyStats enemy, int dmg)
            // 只在 dmg > 0 时触发，避免 0 伤害无效回血
            if (data is (Battle.EnemyStats _, int dmg) && dmg > 0)
            {
                int healed = Mathf.Min(1, ctx.Player.MaxHP - ctx.Player.CurrentHP);
                if (healed <= 0) return;
                ctx.Player.CurrentHP += healed;
                Debug.Log("[吸血牙] 回复 1 点生命");
            }
        }
    }
}
