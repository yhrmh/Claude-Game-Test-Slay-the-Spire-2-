using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlayClone
{
    public class CharacterStats
    {
        public string Name;
        public int MaxHP;
        public int CurrentHP;
        public int Block;
        public Dictionary<BuffId, int> Buffs = new();

        public bool IsAlive => CurrentHP > 0;

        public void TakeDamage(int rawDamage)
        {
            int damage = rawDamage;
            if (Buffs.TryGetValue(BuffId.Vulnerable, out int vul) && vul > 0)
                damage = Mathf.RoundToInt(damage * 1.5f);

            int afterBlock = Mathf.Max(0, damage - Block);
            Block = Mathf.Max(0, Block - damage);
            CurrentHP = Mathf.Max(0, CurrentHP - afterBlock);
        }

        // 受到攻击伤害并返回 Thorns 反弹值（若有）
        // 调用方负责把反弹值施加给攻击者，tick 类伤害（毒/灼）不应调此重载
        public int TakeDamageFromAttack(int rawDamage)
        {
            TakeDamage(rawDamage);
            return Buffs.TryGetValue(BuffId.Thorns, out int thorns) && thorns > 0 ? thorns : 0;
        }

        public void GainBlock(int amount)
        {
            int bonus = Buffs.TryGetValue(BuffId.Dexterity, out int dex) ? dex : 0;
            if (Buffs.TryGetValue(BuffId.Frail, out int frail) && frail > 0)
                Block += Mathf.RoundToInt((amount + bonus) * 0.75f);
            else
                Block += amount + bonus;
        }

        public void ApplyBuff(BuffId id, int stacks)
        {
            Buffs.TryGetValue(id, out int current);
            Buffs[id] = current + stacks;
        }

        public void ClearBlock() => Block = 0;

        public void TickBuffs(Action<int> onDamage)
        {
            // Poison：每层扣血，每回合减 1 层
            if (Buffs.TryGetValue(BuffId.Poison, out int poison) && poison > 0)
            {
                onDamage?.Invoke(poison);
                TakeDamage(poison);
                Buffs[BuffId.Poison] = poison - 1;
            }

            // Burn：每层扣血，每回合减 1 层
            if (Buffs.TryGetValue(BuffId.Burn, out int burn) && burn > 0)
            {
                onDamage?.Invoke(burn);
                TakeDamage(burn);
                Buffs[BuffId.Burn] = burn - 1;
            }

            // Ritual：每回合末获得等量力量，层数不减
            if (Buffs.TryGetValue(BuffId.Ritual, out int ritual) && ritual > 0)
                ApplyBuff(BuffId.Strength, ritual);

            // 负面叠层减退
            foreach (var key in new List<BuffId> { BuffId.Vulnerable, BuffId.Weak, BuffId.Frail })
            {
                if (Buffs.TryGetValue(key, out int v) && v > 0)
                    Buffs[key] = v - 1;
            }
        }
    }
}
