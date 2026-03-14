using SlayClone.Battle;
using SlayClone.Data;
using UnityEngine;

namespace SlayClone.Relic.Effects
{
    // 古老金币：战斗开始获得 +15 金币
    public class AncientCoinEffect : IRelicEffect
    {
        public void OnBattleEvent(BattleContext ctx, BattleEventType type, object data)
        {
            if (type != BattleEventType.BattleStart) return;

            var run = SaveManager.Instance?.Current?.ActiveRun;
            if (run == null) return;

            run.Gold += 15;
            SaveManager.Instance.Save();
            Debug.Log("[古老金币] 战斗开始获得 +15 金币");
        }
    }
}
