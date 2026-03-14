using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlayClone
{
    public class DeckManager
    {
        private List<CardInstance> _drawPile = new();
        private List<CardInstance> _handCards = new();
        private List<CardInstance> _discardPile = new();
        private List<CardInstance> _exhaustPile = new();

        public IReadOnlyList<CardInstance> Hand => _handCards;
        public int DrawPileCount => _drawPile.Count;
        public int DiscardPileCount => _discardPile.Count;

        public event Action<CardInstance> OnCardDrawn;
        public event Action<CardInstance> OnCardDiscarded;
        public event Action<CardInstance> OnCardExhausted;
        public event Action OnDeckShuffled;

        public void InitDeck(List<CardData> cardDatas)
        {
            _drawPile.Clear();
            _handCards.Clear();
            _discardPile.Clear();
            _exhaustPile.Clear();

            foreach (var data in cardDatas)
                _drawPile.Add(new CardInstance(data));

            Shuffle(_drawPile);
            MoveInnateCardsToFront();
        }

        public void DrawCards(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (_drawPile.Count == 0)
                {
                    if (_discardPile.Count == 0) break;
                    ReshuffleDiscard();
                }

                var card = _drawPile[0];
                _drawPile.RemoveAt(0);
                _handCards.Add(card);
                OnCardDrawn?.Invoke(card);
            }
        }

        public void DiscardCard(CardInstance card)
        {
            if (_handCards.Remove(card))
            {
                _discardPile.Add(card);
                OnCardDiscarded?.Invoke(card);
            }
        }

        public void DiscardHand()
        {
            for (int i = _handCards.Count - 1; i >= 0; i--)
            {
                var card = _handCards[i];
                if (card.Data.IsEthereal)
                    ExhaustCard(card);
                else
                {
                    _discardPile.Add(card);
                    OnCardDiscarded?.Invoke(card);
                }
            }
            _handCards.Clear();
        }

        public void ExhaustCard(CardInstance card)
        {
            _handCards.Remove(card);
            _discardPile.Remove(card);
            _exhaustPile.Add(card);
            OnCardExhausted?.Invoke(card);
        }

        private void ReshuffleDiscard()
        {
            _drawPile.AddRange(_discardPile);
            _discardPile.Clear();
            Shuffle(_drawPile);
            OnDeckShuffled?.Invoke();
        }

        private void MoveInnateCardsToFront()
        {
            for (int i = _drawPile.Count - 1; i >= 0; i--)
            {
                if (_drawPile[i].Data.IsInnate)
                {
                    var card = _drawPile[i];
                    _drawPile.RemoveAt(i);
                    _drawPile.Insert(0, card);
                }
            }
        }

        private void Shuffle(List<CardInstance> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
