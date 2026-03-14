using SlayClone.Battle;
using SlayClone;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 战鼓：每次打出攻击牌，获得 1 层力量
    public class WarDrumEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.CardPlayed) return;
            if (data is not CardInstance ci) return;
            if (ci.Data.Type != CardType.Attack) return;

            ctx.Player.ApplyBuff(BuffId.Strength, 1);
            ctx.DispatchEvent(BattleEventType.BuffApplied, (ctx.Player, BuffId.Strength));
            Debug.Log("[战鼓] 打出攻击牌，获得 1 层力量");
        }
    }
}
