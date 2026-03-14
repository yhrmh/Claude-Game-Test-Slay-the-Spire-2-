using UnityEngine;
using UnityEngine.EventSystems;

namespace SlayClone.UI
{
    public class RewardCardView : MonoBehaviour, IPointerClickHandler
    {
        private System.Action<CardData> _onChosen;
        private CardData _cardData;

        public void Setup(CardData data, System.Action<CardData> onChosen)
        {
            _cardData = data;
            _onChosen = onChosen;
            GetComponent<CardView>()?.Setup(new CardInstance(data));
        }

        public void OnPointerClick(PointerEventData _) => _onChosen?.Invoke(_cardData);
    }
}
