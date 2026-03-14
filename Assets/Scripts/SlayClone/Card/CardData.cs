using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlayClone
{
    public enum CardTargetType { Enemy, AllEnemies, Self, None }

    [Serializable]
    public class CardEffectData
    {
        public CardEffectType EffectType;
        public int Value;
        public BuffId BuffId;
        public int BuffStacks;
        public int Times = 1; // 效果重复次数（如连击）
    }

    [CreateAssetMenu(menuName = "SlayClone/CardData", fileName = "New Card")]
    public class CardData : ScriptableObject
    {
        public string CardId;
        public string CardName;
        [TextArea] public string Description;
        public int Cost;
        public CardType Type;
        public CardRarity Rarity;
        public CardTargetType TargetType;
        public Sprite Artwork;

        public List<CardEffectData> Effects = new();

        public bool IsExhaust;
        public bool IsEthereal; // 回合结束时消耗而非弃牌
        public bool IsInnate;   // 每局开始必在初始手牌中

        public CardData UpgradedVersion; // 升级后的版本

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(CardId))
                CardId = name;
        }
    }
}
