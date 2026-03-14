using SlayClone.Battle;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 幸运硬币：回合结束额外抽 1 张牌
    public class LuckyCoinEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.TurnEnd) return;

            ctx.Deck.DrawCards(1);
            Debug.Log("[幸运硬币] 额外抽 1 张牌");
        }
    }
}
