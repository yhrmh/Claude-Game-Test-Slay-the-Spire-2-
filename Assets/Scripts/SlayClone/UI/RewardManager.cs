using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;
using SlayClone.Relic;

namespace SlayClone.UI
{
    public class RewardManager : MonoBehaviour
    {
        public static RewardManager Instance { get; private set; }

        [Header("金币奖励")]
        public TextMeshProUGUI GoldText;
        public Button TakeGoldButton;

        [Header("卡牌奖励")]
        public GameObject CardRewardPanel;
        public Transform CardChoiceContainer;
        public Button SkipCardButton;

        [Header("遗物奖励")]
        public GameObject RelicRewardPanel;
        public TextMeshProUGUI RelicNameText;
        public TextMeshProUGUI RelicDescText;
        public Button TakeRelicButton;
        public Button SkipRelicButton;

        [Header("继续按钮")]
        public Button ContinueButton;

        [Header("数据")]
        public CardDatabase CardDatabase;

        private RelicData _offeredRelic;

        private void Awake() => Instance = this;

        public void ShowReward(int gold, bool isElite = false)
        {
            if (ContinueButton)
            {
                ContinueButton.onClick.RemoveAllListeners();
                ContinueButton.onClick.AddListener(OnContinue);
            }

            if (TakeGoldButton)
            {
                TakeGoldButton.onClick.RemoveAllListeners();
                TakeGoldButton.onClick.AddListener(() => TakeGold(gold));
                TakeGoldButton.interactable = true;
            }
            if (GoldText) GoldText.text = isElite ? $"+ {gold} 金币（精英）" : $"+ {gold} 金币";

            if (SkipCardButton)
            {
                SkipCardButton.onClick.RemoveAllListeners();
                SkipCardButton.onClick.AddListener(HideCardPanel);
            }
            if (CardRewardPanel) CardRewardPanel.SetActive(true);

            ShowCardChoices();
            ShowRelicOffer(forceRelic: isElite);
        }

        private void ShowCardChoices()
        {
            if (CardChoiceContainer == null) return;

            foreach (Transform child in CardChoiceContainer)
                Destroy(child.gameObject);

            var prefab = Resources.Load<GameObject>("Prefabs/CardView");
            if (prefab == null) { Debug.LogWarning("[RewardManager] 找不到 CardView.prefab"); return; }

            var offers  = PickRewardCards(3);
            int n       = offers.Count;
            float step  = 200f;
            float startX = -(n - 1) * step * 0.5f;

            for (int i = 0; i < n; i++)
            {
                var go       = Instantiate(prefab, CardChoiceContainer);
                var localPos = new Vector3(startX + i * step, 0f, 0f);
                go.GetComponent<CardView>()?.SetBasePose(localPos, 0f);
                var rv = go.AddComponent<RewardCardView>();
                rv.Setup(offers[i], OnCardChosen);
            }
        }

        private void ShowRelicOffer(bool forceRelic = false)
        {
            if (RelicRewardPanel == null) return;

            _offeredRelic = PickRewardRelic(forceRelic);
            if (_offeredRelic == null)
            {
                RelicRewardPanel.SetActive(false);
                return;
            }

            RelicRewardPanel.SetActive(true);
            if (RelicNameText) RelicNameText.text = _offeredRelic.RelicName;
            if (RelicDescText)  RelicDescText.text  = _offeredRelic.Description;

            if (TakeRelicButton)
            {
                TakeRelicButton.onClick.RemoveAllListeners();
                TakeRelicButton.onClick.AddListener(TakeRelic);
            }
            if (SkipRelicButton)
            {
                SkipRelicButton.onClick.RemoveAllListeners();
                SkipRelicButton.onClick.AddListener(HideRelicPanel);
            }
        }

        private void TakeRelic()
        {
            if (_offeredRelic == null) return;
            GameManager.Instance?.RelicManager?.AddRelic(_offeredRelic);
            _offeredRelic = null;
            HideRelicPanel();
        }

        private void HideRelicPanel()
        {
            if (RelicRewardPanel) RelicRewardPanel.SetActive(false);
        }

        private RelicData PickRewardRelic(bool forceRelic = false)
        {
            var allRelics = Resources.LoadAll<RelicData>("Relics");
            if (allRelics == null || allRelics.Length == 0) return null;

            var rm = GameManager.Instance?.RelicManager;
            var available = allRelics
                .Where(r => r != null && (rm == null || !rm.HasRelic(r.RelicId)))
                .ToList();

            if (available.Count == 0) return null;

            // 普通战：50% 概率提供遗物；精英战：100% 必定提供
            if (!forceRelic && Random.value < 0.5f) return null;

            int total = available.Sum(r => RelicRarityWeight(r.Rarity));
            int roll  = Random.Range(0, Mathf.Max(1, total));
            int cum   = 0;

            foreach (var relic in available)
            {
                cum += RelicRarityWeight(relic.Rarity);
                if (roll < cum) return relic;
            }
            return available[available.Count - 1];
        }

        private static int RelicRarityWeight(RelicRarity r) => r switch
        {
            RelicRarity.Common   => 60,
            RelicRarity.Uncommon => 30,
            RelicRarity.Rare     => 10,
            RelicRarity.Boss     => 5,
            _                    => 0
        };

        private void OnCardChosen(CardData card)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run != null)
            {
                run.Deck.Add(new CardSaveEntry { CardId = card.CardId });
                SaveManager.Instance.Save();
            }
            HideCardPanel();
        }

        private void TakeGold(int amount)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run != null) { run.Gold += amount; SaveManager.Instance.Save(); }
            if (GoldText)       GoldText.text = $"已获得 {amount} 金币";
            if (TakeGoldButton) TakeGoldButton.interactable = false;
        }

        private void HideCardPanel()
        {
            if (CardRewardPanel) CardRewardPanel.SetActive(false);
        }

        private void OnContinue()
        {
            MapManager.Instance?.ReturnToMap();
        }

        private List<CardData> PickRewardCards(int count)
        {
            if (CardDatabase == null)
                CardDatabase = Resources.Load<CardDatabase>("CardDatabase");
            if (CardDatabase == null) return new List<CardData>();

            CardDatabase.Init();
            var pool     = CardDatabase.AllCards
                .Where(c => c != null
                         && c.Type != CardType.Status
                         && c.Type != CardType.Curse)
                .ToList();

            var result  = new List<CardData>();
            var usedIds = new HashSet<string>();

            for (int i = 0; i < count; i++)
            {
                var available = pool.Where(c => !usedIds.Contains(c.CardId)).ToList();
                if (available.Count == 0) break;

                int total = available.Sum(c => RarityWeight(c.Rarity));
                int roll  = Random.Range(0, Mathf.Max(1, total));
                int cum   = 0;

                foreach (var card in available)
                {
                    cum += RarityWeight(card.Rarity);
                    if (roll < cum) { result.Add(card); usedIds.Add(card.CardId); break; }
                }
            }
            return result;
        }

        private static int RarityWeight(CardRarity r) => r switch
        {
            CardRarity.Common   => 60,
            CardRarity.Uncommon => 30,
            CardRarity.Rare     => 10,
            _                   => 0
        };
    }
}
