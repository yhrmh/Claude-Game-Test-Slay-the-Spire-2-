using SlayClone;

namespace SlayClone.Battle
{
    // 卡牌结算状态：执行卡牌效果，完成后自动返回玩家回合
    public class CardResolveState : IBattleState
    {
        private bool _resolved;

        public void Enter(BattleContext ctx)
        {
            _resolved = false;
            var card = ctx.PendingCard;

            if (card == null || ctx.Energy < card.Data.Cost)
            {
                _resolved = true;
                return;
            }

            ctx.Energy -= card.Data.Cost;

            foreach (var effectData in card.Data.Effects)
            {
                var effect = CardEffectFactory.Create(effectData);
                effect?.Execute(ctx, card.Data.TargetType);
            }

            ctx.DispatchEvent(BattleEventType.CardPlayed, card);

            if (card.Data.IsExhaust)
                ctx.Deck.ExhaustCard(card);
            else
                ctx.Deck.DiscardCard(card);

            ctx.PendingCard = null;
            _resolved = true;
        }

        public void Exit(BattleContext ctx) { }

        public BattleStateType? Tick(BattleContext ctx)
        {
            if (!_resolved) return null;

            if (!ctx.Player.IsAlive)       return BattleStateType.BattleEnd;
            if (ctx.AllEnemiesDead())      return BattleStateType.BattleEnd;
            return BattleStateType.PlayerTurn;
        }
    }
}
