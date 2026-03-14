using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlayClone.UI
{
    // 显示抽牌堆和弃牌堆数量，可点击（后续扩展为查看牌堆）
    public class DeckStatusView : MonoBehaviour
    {
        [Header("抽牌堆")]
        public TextMeshProUGUI DrawText;
        public Button DrawButton;   // 点击后可查看牌堆（留空也可以）

        [Header("弃牌堆")]
        public TextMeshProUGUI DiscardText;
        public Button DiscardButton;

        private DeckManager _deck;

        public void Setup(DeckManager deck)
        {
            _deck = deck;
            deck.OnCardDrawn     += _ => Refresh();
            deck.OnCardDiscarded += _ => Refresh();
            deck.OnCardExhausted += _ => Refresh();
            deck.OnDeckShuffled  += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            if (_deck == null) return;
            if (DrawText)    DrawText.text    = _deck.DrawPileCount.ToString();
            if (DiscardText) DiscardText.text = _deck.DiscardPileCount.ToString();
        }
    }
}
