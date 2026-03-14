using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;

namespace SlayClone.UI
{
    public class RestManager : MonoBehaviour
    {
        public static RestManager Instance { get; private set; }

        [Header("主界面")]
        public TextMeshProUGUI HpText;
        public Button HealButton;
        public Button UpgradeButton;
        public Button ContinueButton;

        [Header("升级面板")]
        public GameObject UpgradePanel;
        public Transform CardListContent;   // ScrollRect > Viewport > Content
        public Button ClosePanelButton;

        [Header("数据")]
        public CardDatabase CardDatabase;

        private bool _hasUpgraded;

        private void Awake() => Instance = this;

        public void Show()
        {
            _hasUpgraded = false;

            if (UpgradePanel) UpgradePanel.SetActive(false);

            if (HealButton)
            {
                HealButton.onClick.RemoveAllListeners();
                HealButton.onClick.AddListener(Heal);
            }
            if (UpgradeButton)
            {
                UpgradeButton.onClick.RemoveAllListeners();
                UpgradeButton.onClick.AddListener(OpenUpgradePanel);
            }
            if (ContinueButton)
            {
                ContinueButton.onClick.RemoveAllListeners();
                ContinueButton.onClick.AddListener(OnContinue);
            }
            if (ClosePanelButton)
            {
                ClosePanelButton.onClick.RemoveAllListeners();
                ClosePanelButton.onClick.AddListener(CloseUpgradePanel);
            }

            RefreshMainButtons();
        }

        // ── 主界面 ────────────────────────────────────────────────────────────

        private void RefreshMainButtons()
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null) return;

            if (HpText) HpText.text = $"HP：{run.CurrentHP} / {run.MaxHP}";
            if (HealButton)    HealButton.interactable    = run.CurrentHP < run.MaxHP;
            if (UpgradeButton) UpgradeButton.interactable = !_hasUpgraded && HasUpgradableCard(run);
        }

        private void Heal()
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null) return;
            int amount = Mathf.RoundToInt(run.MaxHP * 0.3f);
            run.CurrentHP = Mathf.Min(run.MaxHP, run.CurrentHP + amount);
            SaveManager.Instance.Save();
            RefreshMainButtons();
        }

        private void OnContinue() => MapManager.Instance?.ReturnToMap();

        // ── 升级面板 ──────────────────────────────────────────────────────────

        private void OpenUpgradePanel()
        {
            if (UpgradePanel == null) return;
            UpgradePanel.SetActive(true);
            BuildCardList();
        }

        private void CloseUpgradePanel()
        {
            if (UpgradePanel) UpgradePanel.SetActive(false);
        }

        private void BuildCardList()
        {
            if (CardListContent == null) return;
            foreach (Transform t in CardListContent) Destroy(t.gameObject);

            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null) return;

            if (CardDatabase == null)
                CardDatabase = Resources.Load<CardDatabase>("CardDatabase");
            if (CardDatabase == null) return;
            CardDatabase.Init();

            for (int i = 0; i < run.Deck.Count; i++)
            {
                var entry  = run.Deck[i];
                var data   = CardDatabase.GetById(entry.CardId);
                if (data == null) continue;

                bool canUpgrade = !entry.IsUpgraded
                    && (data.UpgradedVersion != null || CardDatabase.GetById(entry.CardId + "_plus") != null);
                CreateCardItem(data.CardName, canUpgrade, entry.IsUpgraded, i);
            }
        }

        private void CreateCardItem(string cardName, bool canUpgrade, bool alreadyUpgraded, int deckIndex)
        {
            var go = new GameObject("CardItem");
            go.AddComponent<RectTransform>();
            go.transform.SetParent(CardListContent, false);

            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 48f;
            le.flexibleWidth   = 1f;

            var img = go.AddComponent<Image>();
            img.color = canUpgrade
                ? new Color(0.15f, 0.25f, 0.4f, 1f)
                : new Color(0.12f, 0.12f, 0.12f, 0.8f);

            // 卡牌名
            var nameGo = new GameObject("Name");
            nameGo.AddComponent<RectTransform>();
            nameGo.transform.SetParent(go.transform, false);
            var nameRt = nameGo.GetComponent<RectTransform>();
            nameRt.anchorMin = Vector2.zero;
            nameRt.anchorMax = new Vector2(0.7f, 1f);
            nameRt.offsetMin = new Vector2(10f, 0f);
            nameRt.offsetMax = Vector2.zero;
            var nameTmp = nameGo.AddComponent<TextMeshProUGUI>();
            nameTmp.text      = cardName;
            nameTmp.fontSize  = 20;
            nameTmp.alignment = TextAlignmentOptions.MidlineLeft;
            nameTmp.color     = canUpgrade ? Color.white : new Color(0.6f, 0.6f, 0.6f);

            // 状态标签 / 升级按钮
            var statusGo = new GameObject("Status");
            statusGo.AddComponent<RectTransform>();
            statusGo.transform.SetParent(go.transform, false);
            var statusRt = statusGo.GetComponent<RectTransform>();
            statusRt.anchorMin = new Vector2(0.72f, 0.1f);
            statusRt.anchorMax = new Vector2(0.98f, 0.9f);
            statusRt.offsetMin = statusRt.offsetMax = Vector2.zero;

            if (canUpgrade)
            {
                var btnImg = statusGo.AddComponent<Image>();
                btnImg.color = new Color(0.2f, 0.5f, 0.8f, 1f);
                var btn = statusGo.AddComponent<Button>();
                var captured = deckIndex;
                btn.onClick.AddListener(() => UpgradeCard(captured));

                var btnLabel = new GameObject("Label");
                btnLabel.AddComponent<RectTransform>();
                btnLabel.transform.SetParent(statusGo.transform, false);
                var lRt = btnLabel.GetComponent<RectTransform>();
                lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one;
                lRt.offsetMin = lRt.offsetMax = Vector2.zero;
                var lTmp = btnLabel.AddComponent<TextMeshProUGUI>();
                lTmp.text      = "升级";
                lTmp.fontSize  = 18;
                lTmp.alignment = TextAlignmentOptions.Center;
                lTmp.color     = Color.white;
            }
            else
            {
                var statusTmp = statusGo.AddComponent<TextMeshProUGUI>();
                statusTmp.text      = alreadyUpgraded ? "已升级" : "无升级版";
                statusTmp.fontSize  = 16;
                statusTmp.alignment = TextAlignmentOptions.MidlineRight;
                statusTmp.color     = new Color(0.5f, 0.5f, 0.5f);
            }
        }

        private void UpgradeCard(int deckIndex)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null || deckIndex < 0 || deckIndex >= run.Deck.Count) return;

            run.Deck[deckIndex].IsUpgraded = true;
            SaveManager.Instance.Save();

            _hasUpgraded = true;
            CloseUpgradePanel();
            RefreshMainButtons();
        }

        private bool HasUpgradableCard(RunData run)
        {
            if (CardDatabase == null)
                CardDatabase = Resources.Load<CardDatabase>("CardDatabase");
            if (CardDatabase == null) return false;
            CardDatabase.Init();

            foreach (var entry in run.Deck)
            {
                if (entry.IsUpgraded) continue;
                var data = CardDatabase.GetById(entry.CardId);
                if (data == null) continue;
                // UpgradedVersion 直接链接，或者检查 _plus 后缀版本
                if (data.UpgradedVersion != null) return true;
                if (CardDatabase.GetById(entry.CardId + "_plus") != null) return true;
            }
            return false;
        }
    }
}
