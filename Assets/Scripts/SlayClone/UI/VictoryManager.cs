using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;

namespace SlayClone.UI
{
    public class VictoryManager : MonoBehaviour
    {
        public static VictoryManager Instance { get; private set; }

        [Header("UI 引用")]
        public TextMeshProUGUI TitleText;
        public TextMeshProUGUI StatsText;
        public Button RestartButton;

        private void Awake() => Instance = this;

        public void Show()
        {
            var run = SaveManager.Instance.Current.ActiveRun;

            if (TitleText) TitleText.text = "征服了！";

            if (StatsText && run != null)
                StatsText.text = $"层数：{run.Floor + 1}\n" +
                                 $"金币：{run.Gold}\n" +
                                 $"卡牌数：{run.Deck.Count}\n" +
                                 $"遗物数：{run.RelicIds.Count}";

            if (RestartButton)
            {
                RestartButton.onClick.RemoveAllListeners();
                RestartButton.onClick.AddListener(() => GameManager.Instance?.RestartRun());
            }
        }
    }
}
