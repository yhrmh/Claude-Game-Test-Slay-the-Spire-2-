using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;

namespace SlayClone.UI
{
    public class GameOverManager : MonoBehaviour
    {
        public static GameOverManager Instance { get; private set; }

        [Header("UI 引用")]
        public TextMeshProUGUI TitleText;
        public TextMeshProUGUI StatsText;
        public Button RestartButton;

        private void Awake() => Instance = this;

        private void OnEnable()
        {
            var run = SaveManager.Instance.Current.ActiveRun;

            if (TitleText) TitleText.text = "你已阵亡";

            if (StatsText && run != null)
                StatsText.text = $"抵达了第 {run.Floor + 1} 层\n金币：{run.Gold}";

            if (RestartButton)
            {
                RestartButton.onClick.RemoveAllListeners();
                RestartButton.onClick.AddListener(() => GameManager.Instance?.RestartRun());
            }
        }
    }
}
