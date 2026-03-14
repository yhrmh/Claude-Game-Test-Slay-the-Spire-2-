using System.Collections.Generic;
using UnityEngine;

namespace SlayClone
{
    [CreateAssetMenu(menuName = "SlayClone/CardDatabase", fileName = "CardDatabase")]
    public class CardDatabase : ScriptableObject
    {
        public List<CardData> AllCards = new();

        private Dictionary<string, CardData> _lookup;

        public void Init()
        {
            _lookup = new Dictionary<string, CardData>(AllCards.Count);
            foreach (var card in AllCards)
            {
                if (!string.IsNullOrEmpty(card.CardId))
                    _lookup[card.CardId] = card;
            }
        }

        public CardData GetById(string id)
        {
            if (_lookup == null) Init();
            _lookup.TryGetValue(id, out var card);
            return card;
        }
    }
}
