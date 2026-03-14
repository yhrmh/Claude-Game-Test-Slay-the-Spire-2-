using System.Collections.Generic;
using UnityEngine;
using SlayClone.Battle;

namespace SlayClone
{
    [CreateAssetMenu(menuName = "SlayClone/EnemyData", fileName = "New Enemy")]
    public class EnemyData : ScriptableObject
    {
        public string EnemyId;
        public string EnemyName;
        public int MaxHP;
        public EnemyTier Tier = EnemyTier.Normal;
        public Sprite Portrait;
        public List<EnemyMove> MovePattern = new();

        public EnemyStats CreateInstance()
        {
            var stats = new EnemyStats
            {
                Name    = EnemyName,
                MaxHP   = MaxHP,
                CurrentHP = MaxHP,
                Portrait  = Portrait,
            };
            stats.MovePattern.AddRange(MovePattern);
            stats.Init();
            return stats;
        }
    }
}
