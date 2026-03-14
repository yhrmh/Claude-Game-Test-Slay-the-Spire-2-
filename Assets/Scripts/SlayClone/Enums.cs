namespace SlayClone
{
    public enum CardType { Attack, Skill, Power, Status, Curse }
    public enum CardRarity { Starter, Common, Uncommon, Rare, Special }
    public enum CardEffectType { Damage, Block, ApplyBuff, DrawCards, GainEnergy, DiscardCard, ExhaustCard }
    public enum BattleStateType { PlayerTurn, CardResolve, EnemyTurn, BattleEnd }
    public enum BattleResult { None, Victory, Defeat }
    public enum BattleEventType { TurnStart, TurnEnd, CardPlayed, DamageDealt, BlockGained, BuffApplied, EnemyDied, PlayerDied, BattleWon, BattleStart }

    public enum RelicRarity { Common, Uncommon, Rare, Boss, Special }

    public enum BuffId
    {
        Strength, Dexterity,        // 正面
        Vulnerable, Weak, Frail,    // 负面叠层
        Poison, Burn,               // 持续伤害
        Thorns,                     // 反伤
        Ritual                      // 特殊
    }

    public enum EnemyIntent { Attack, Block, Buff, Debuff, AttackBuff, AttackDebuff, Unknown }

    public enum EnemyTier { Normal, Elite, Boss }

    public enum EventEffectType { Nothing, GainHP, LoseHP, GainGold, LoseGold, AddRandomCard }
}
