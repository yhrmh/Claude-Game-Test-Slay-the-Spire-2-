using UnityEngine;
using UnityEngine.EventSystems;
using SlayClone.Data;

namespace SlayClone.UI
{
    public class ShopCardView : MonoBehaviour, IPointerClickHandler
    {
        private CardData _card;
        private int _price;
        private System.Action<CardData, int> _onBuy;

        public void Setup(CardData card, int price, System.Action<CardData, int> onBuy)
        {
            _card  = card;
            _price = price;
            _onBuy = onBuy;
            GetComponent<CardView>()?.Setup(new CardInstance(card));
        }

        public void OnPointerClick(PointerEventData _)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null || run.Gold < _price) return;
            _onBuy?.Invoke(_card, _price);
        }
    }
}
