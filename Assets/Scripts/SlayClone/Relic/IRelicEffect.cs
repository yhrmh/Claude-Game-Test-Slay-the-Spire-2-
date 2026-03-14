using SlayClone.Battle;

namespace SlayClone.Relic
{
    public interface IRelicEffect
    {
        void OnBattleEvent(BattleContext ctx, BattleEventType type, object data);
    }
}
