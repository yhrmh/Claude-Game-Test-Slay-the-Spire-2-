using SlayClone.Battle;
using UnityEngine;

namespace SlayClone
{
    public interface ICardEffect
    {
        void Execute(BattleContext ctx, CardTargetType targetType);
    }

    public class DamageEffect : ICardEffect
    {
        private readonly int _damage;
        private readonly int _times;

        public DamageEffect(int damage, int times = 1) { _damage = damage; _times = times; }

        public void Execute(BattleContext ctx, CardTargetType targetType)
        {
            int dmg = _damage;
            if (ctx.Player.Buffs.TryGetValue(BuffId.Strength, out int str)) dmg += str;
            if (ctx.Player.Buffs.TryGetValue(BuffId.Weak, out int weak) && weak > 0)
                dmg = Mathf.RoundToInt(dmg * 0.75f);

            for (int t = 0; t < _times; t++)
            {
                if (targetType == CardTargetType.AllEnemies)
                {
                    foreach (var e in ctx.Enemies)
                        if (e.IsAlive) DealDamage(ctx, e, dmg);
                }
                else if (ctx.TargetEnemy != null && ctx.TargetEnemy.IsAlive)
                    DealDamage(ctx, ctx.TargetEnemy, dmg);
            }
        }

        private void DealDamage(BattleContext ctx, Battle.EnemyStats enemy, int dmg)
        {
            int thorns = enemy.TakeDamageFromAttack(dmg);
            ctx.DispatchEvent(BattleEventType.DamageDealt, (enemy, dmg));
            if (!enemy.IsAlive)
                ctx.DispatchEvent(BattleEventType.EnemyDied, enemy);

            // Thorns：敌人身上有荆棘，反弹伤害给玩家（TakeDamage 不再触发 Thorns）
            if (thorns > 0)
            {
                ctx.Player.TakeDamage(thorns);
                ctx.DispatchEvent(BattleEventType.DamageDealt, (ctx.Player, thorns));
            }
        }
    }

    public class BlockEffect : ICardEffect
    {
        private readonly int _block;

        public BlockEffect(int block) => _block = block;

        public void Execute(BattleContext ctx, CardTargetType targetType)
        {
            ctx.Player.GainBlock(_block);
            ctx.DispatchEvent(BattleEventType.BlockGained, (ctx.Player, _block));
        }
    }

    public class ApplyBuffEffect : ICardEffect
    {
        private readonly BuffId _buffId;
        private readonly int _stacks;

        public ApplyBuffEffect(BuffId buffId, int stacks) { _buffId = buffId; _stacks = stacks; }

        public void Execute(BattleContext ctx, CardTargetType targetType)
        {
            if (targetType == CardTargetType.Self || targetType == CardTargetType.None)
            {
                ctx.Player.ApplyBuff(_buffId, _stacks);
                ctx.DispatchEvent(BattleEventType.BuffApplied, (ctx.Player, _buffId));
            }
            else if (targetType == CardTargetType.Enemy && ctx.TargetEnemy != null)
            {
                ctx.TargetEnemy.ApplyBuff(_buffId, _stacks);
                ctx.DispatchEvent(BattleEventType.BuffApplied, (ctx.TargetEnemy, _buffId));
            }
            else if (targetType == CardTargetType.AllEnemies)
            {
                foreach (var e in ctx.Enemies)
                    if (e.IsAlive) e.ApplyBuff(_buffId, _stacks);
            }
        }
    }

    public class DrawCardsEffect : ICardEffect
    {
        private readonly int _count;

        public DrawCardsEffect(int count) => _count = count;

        public void Execute(BattleContext ctx, CardTargetType targetType)
            => ctx.Deck.DrawCards(_count);
    }

    public class GainEnergyEffect : ICardEffect
    {
        private readonly int _amount;

        public GainEnergyEffect(int amount) => _amount = amount;

        public void Execute(BattleContext ctx, CardTargetType targetType)
            => ctx.Energy += _amount;
    }

    // 根据 CardEffectData 创建对应的 ICardEffect
    public static class CardEffectFactory
    {
        public static ICardEffect Create(CardEffectData data) => data.EffectType switch
        {
            CardEffectType.Damage     => new DamageEffect(data.Value, data.Times),
            CardEffectType.Block      => new BlockEffect(data.Value),
            CardEffectType.ApplyBuff  => new ApplyBuffEffect(data.BuffId, data.BuffStacks),
            CardEffectType.DrawCards  => new DrawCardsEffect(data.Value),
            CardEffectType.GainEnergy => new GainEnergyEffect(data.Value),
            _                         => null
        };
    }
}
