using System;
using System.Collections.Generic;
using UnityEngine;
using SlayClone;

namespace SlayClone.Battle
{
    [Serializable]
    public class EnemyMove
    {
        public EnemyIntent Intent;
        public int Value;
        public BuffId BuffId;
        public int BuffStacks;
    }

    public class EnemyStats : CharacterStats
    {
        public Sprite Portrait;
        public List<EnemyMove> MovePattern = new();
        public EnemyMove CurrentIntent { get; private set; }
        private int _moveIndex;

        public void Init()
        {
            if (MovePattern.Count > 0)
                CurrentIntent = MovePattern[0];
        }

        public void SelectNextIntent()
        {
            if (MovePattern.Count == 0) return;
            _moveIndex = (_moveIndex + 1) % MovePattern.Count;
            CurrentIntent = MovePattern[_moveIndex];
        }

        public void ExecuteIntent(BattleContext ctx)
        {
            if (CurrentIntent == null) return;

            switch (CurrentIntent.Intent)
            {
                case EnemyIntent.Attack:
                {
                    int dmg = CurrentIntent.Value;
                    if (Buffs.TryGetValue(BuffId.Strength, out int str)) dmg += str;
                    int thorns = ctx.Player.TakeDamageFromAttack(dmg);
                    ctx.DispatchEvent(BattleEventType.DamageDealt, (this, dmg));
                    if (thorns > 0)
                    {
                        TakeDamage(thorns);
                        ctx.DispatchEvent(BattleEventType.DamageDealt, (this, thorns));
                    }
                    break;
                }

                case EnemyIntent.Block:
                    GainBlock(CurrentIntent.Value);
                    ctx.DispatchEvent(BattleEventType.BlockGained, (this, CurrentIntent.Value));
                    break;

                case EnemyIntent.Buff:
                    ApplyBuff(CurrentIntent.BuffId, CurrentIntent.BuffStacks);
                    ctx.DispatchEvent(BattleEventType.BuffApplied, (this, CurrentIntent.BuffId));
                    break;

                case EnemyIntent.Debuff:
                    ctx.Player.ApplyBuff(CurrentIntent.BuffId, CurrentIntent.BuffStacks);
                    ctx.DispatchEvent(BattleEventType.BuffApplied, (ctx.Player, CurrentIntent.BuffId));
                    break;

                case EnemyIntent.AttackBuff:
                {
                    int dmg = CurrentIntent.Value;
                    if (Buffs.TryGetValue(BuffId.Strength, out int str)) dmg += str;
                    int thorns = ctx.Player.TakeDamageFromAttack(dmg);
                    ctx.DispatchEvent(BattleEventType.DamageDealt, (this, dmg));
                    ApplyBuff(CurrentIntent.BuffId, CurrentIntent.BuffStacks);
                    ctx.DispatchEvent(BattleEventType.BuffApplied, (this, CurrentIntent.BuffId));
                    if (thorns > 0)
                    {
                        TakeDamage(thorns);
                        ctx.DispatchEvent(BattleEventType.DamageDealt, (this, thorns));
                    }
                    break;
                }

                case EnemyIntent.AttackDebuff:
                {
                    int dmg = CurrentIntent.Value;
                    if (Buffs.TryGetValue(BuffId.Strength, out int str)) dmg += str;
                    int thorns = ctx.Player.TakeDamageFromAttack(dmg);
                    ctx.DispatchEvent(BattleEventType.DamageDealt, (this, dmg));
                    ctx.Player.ApplyBuff(CurrentIntent.BuffId, CurrentIntent.BuffStacks);
                    ctx.DispatchEvent(BattleEventType.BuffApplied, (ctx.Player, CurrentIntent.BuffId));
                    if (thorns > 0)
                    {
                        TakeDamage(thorns);
                        ctx.DispatchEvent(BattleEventType.DamageDealt, (this, thorns));
                    }
                    break;
                }
            }

            if (!IsAlive)
                ctx.DispatchEvent(BattleEventType.EnemyDied, this);
        }
    }
}
