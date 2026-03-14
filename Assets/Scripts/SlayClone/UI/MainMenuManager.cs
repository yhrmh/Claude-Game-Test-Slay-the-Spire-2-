using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;

namespace SlayClone.UI
{
    public class MainMenuManager : MonoBehaviour
    {
        public static MainMenuManager Instance { get; private set; }

        [Header("UI 引用")]
        public TextMeshProUGUI TitleText;
        public TextMeshProUGUI SaveStatusText;

        public Button ContinueButton;       // 继续冒险（有存档才可用）
        public Button NewGameButton;        // 开始新游戏
        public Button SaveButton;           // 手动保存（有存档才可用）
        public Button QuitButton;           // 退出游戏

        // 确认面板：新游戏时若已有存档则弹出
        [Header("确认面板")]
        public GameObject ConfirmPanel;
        public TextMeshProUGUI ConfirmText;
        public Button ConfirmYesButton;
        public Button ConfirmNoButton;

        private void Awake() => Instance = this;

        private void OnEnable() => Refresh();

        private void Refresh()
        {
            bool hasRun = SaveManager.Instance.Current.HasActiveRun;

            if (ContinueButton) ContinueButton.interactable = hasRun;
            if (SaveButton)     SaveButton.interactable     = hasRun;

            UpdateSaveStatus(hasRun);

            if (ContinueButton)
            {
                ContinueButton.onClick.RemoveAllListeners();
                ContinueButton.onClick.AddListener(OnContinue);
            }
            if (NewGameButton)
            {
                NewGameButton.onClick.RemoveAllListeners();
                NewGameButton.onClick.AddListener(OnNewGame);
            }
            if (SaveButton)
            {
                SaveButton.onClick.RemoveAllListeners();
                SaveButton.onClick.AddListener(OnSave);
            }
            if (QuitButton)
            {
                QuitButton.onClick.RemoveAllListeners();
                QuitButton.onClick.AddListener(OnQuit);
            }
            if (ConfirmPanel) ConfirmPanel.SetActive(false);
        }

        private void UpdateSaveStatus(bool hasRun)
        {
            if (SaveStatusText == null) return;
            if (!hasRun)
            {
                SaveStatusText.text = "暂无存档";
                return;
            }
            var run = SaveManager.Instance.Current.ActiveRun;
            SaveStatusText.text = $"存档：第 {run.Floor + 1} 层 | HP {run.CurrentHP}/{run.MaxHP} | 金币 {run.Gold}";
        }

        // ── 按钮回调 ──────────────────────────────────────────────────────────

        private void OnContinue()
        {
            var save = SaveManager.Instance;
            if (!save.Current.HasActiveRun) return;

            GameManager.Instance?.RelicManager?.LoadFromIds(save.Current.ActiveRun.RelicIds);
            GameManager.Instance?.TransitionTo(GamePhase.Map);
            MapManager.Instance?.LoadMap(save.Current.ActiveRun);
        }

        private void OnNewGame()
        {
            if (SaveManager.Instance.Current.HasActiveRun)
            {
                // 已有存档，弹出确认
                ShowConfirm("已有进行中的冒险，\n开始新游戏将放弃当前存档。\n确定吗？",
                    () => { GameManager.Instance?.RestartRun(); });
            }
            else
            {
                StartFreshRun();
            }
        }

        private void OnSave()
        {
            if (!SaveManager.Instance.Current.HasActiveRun) return;
            SaveManager.Instance.Save();
            if (SaveStatusText) SaveStatusText.text = "已保存！";
            // 短暂延迟后刷新显示
            Invoke(nameof(Refresh), 1.5f);
        }

        private static void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ── 确认面板 ──────────────────────────────────────────────────────────

        private void ShowConfirm(string message, System.Action onYes)
        {
            if (ConfirmPanel == null) return;
            ConfirmPanel.SetActive(true);
            if (ConfirmText) ConfirmText.text = message;

            if (ConfirmYesButton)
            {
                ConfirmYesButton.onClick.RemoveAllListeners();
                ConfirmYesButton.onClick.AddListener(() =>
                {
                    ConfirmPanel.SetActive(false);
                    onYes?.Invoke();
                });
            }
            if (ConfirmNoButton)
            {
                ConfirmNoButton.onClick.RemoveAllListeners();
                ConfirmNoButton.onClick.AddListener(() => ConfirmPanel.SetActive(false));
            }
        }

        private static void StartFreshRun()
        {
            var save = SaveManager.Instance;
            save.StartNewRun("ironclad", 80, UnityEngine.Random.Range(1, 99999));
            GameManager.Instance?.RelicManager?.LoadFromIds(save.Current.ActiveRun.RelicIds);
            GameManager.Instance?.TransitionTo(GamePhase.Map);
            MapManager.Instance?.LoadMap(save.Current.ActiveRun);
        }
    }
}
