namespace SlayClone.Battle
{
    public interface IBattleState
    {
        void Enter(BattleContext ctx);
        void Exit(BattleContext ctx);
        // 返回 null 表示保持当前状态，返回值表示请求切换
        BattleStateType? Tick(BattleContext ctx);
    }
}
