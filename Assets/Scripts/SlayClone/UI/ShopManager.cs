using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;
using SlayClone.Relic;

namespace SlayClone.UI
{
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager Instance { get; private set; }

        [Header("顶部")]
        public TextMeshProUGUI GoldText;

        [Header("卡牌区")]
        public Transform CardContainer;

        [Header("遗物区")]
        public Transform RelicContainer;

        [Header("服务区 - 消除卡牌")]
        public Button     RemoveCardButton;
        public TextMeshProUGUI RemoveCardPriceText;
        public GameObject RemoveCardPanel;
        public Transform  RemoveCardListContent;
        public Button     CloseRemovePanelButton;

        [Header("底部")]
        public Button ContinueButton;

        [Header("数据")]
        public CardDatabase CardDatabase;

        private const int RemoveCardCost = 75;
        private bool _hasRemovedCard;

        private void Awake() => Instance = this;

        public void Show()
        {
            _hasRemovedCard = false;
            if (RemoveCardPanel) RemoveCardPanel.SetActive(false);

            RefreshGold();
            SpawnCards();
            SpawnRelics();

            if (RemoveCardButton)
            {
                RemoveCardButton.onClick.RemoveAllListeners();
                RemoveCardButton.onClick.AddListener(OpenRemovePanel);
            }
            if (CloseRemovePanelButton)
            {
                CloseRemovePanelButton.onClick.RemoveAllListeners();
                CloseRemovePanelButton.onClick.AddListener(CloseRemovePanel);
            }
            if (ContinueButton)
            {
                ContinueButton.onClick.RemoveAllListeners();
                ContinueButton.onClick.AddListener(OnContinue);
            }

            RefreshRemoveButton();
        }

        // ── 金币 ──────────────────────────────────────────────────────────────

        private void RefreshGold()
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run != null && GoldText) GoldText.text = $"金币：{run.Gold}";
        }

        // ── 卡牌区 ────────────────────────────────────────────────────────────

        private void SpawnCards()
        {
            if (CardContainer == null) return;
            foreach (Transform t in CardContainer) Destroy(t.gameObject);

            if (CardDatabase == null) CardDatabase = Resources.Load<CardDatabase>("CardDatabase");
            if (CardDatabase == null) return;
            CardDatabase.Init();

            var pool = CardDatabase.AllCards
                .Where(c => c != null && c.Type != CardType.Status && c.Type != CardType.Curse)
                .ToList();

            var picks = PickRandom(pool, 4, c => c.CardId);
            var prefab = Resources.Load<GameObject>("Prefabs/CardView");
            if (prefab == null) return;

            int n = picks.Count;
            float step = 180f;
            float startX = -(n - 1) * step * 0.5f;

            for (int i = 0; i < n; i++)
            {
                var card  = picks[i];
                int price = CardPrice(card.Rarity);

                var go = Instantiate(prefab, CardContainer);
                go.GetComponent<CardView>()?.SetBasePose(new Vector3(startX + i * step, 30f, 0f), 0f);

                // 价格标签
                var priceGo  = new GameObject("Price");
                priceGo.AddComponent<RectTransform>();
                priceGo.transform.SetParent(go.transform, false);
                var priceRt  = priceGo.GetComponent<RectTransform>();
                priceRt.anchoredPosition = new Vector2(0f, -90f);
                priceRt.sizeDelta        = new Vector2(100f, 28f);
                var priceTmp = priceGo.AddComponent<TextMeshProUGUI>();
                priceTmp.text      = $"{price} 金";
                priceTmp.fontSize  = 16;
                priceTmp.alignment = TextAlignmentOptions.Center;
                priceTmp.color     = new Color(1f, 0.85f, 0.2f);

                var sc = go.AddComponent<ShopCardView>();
                sc.Setup(card, price, OnBuyCard);
            }
        }

        private void OnBuyCard(CardData card, int price)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null || run.Gold < price) return;

            run.Gold -= price;
            run.Deck.Add(new CardSaveEntry { CardId = card.CardId });
            SaveManager.Instance.Save();
            RefreshGold();
            RefreshRemoveButton();
            SpawnCards();
        }

        private static int CardPrice(CardRarity r) => r switch
        {
            CardRarity.Common   => 50,
            CardRarity.Uncommon => 75,
            CardRarity.Rare     => 150,
            _                   => 50
        };

        // ── 遗物区 ────────────────────────────────────────────────────────────

        private void SpawnRelics()
        {
            if (RelicContainer == null) return;
            foreach (Transform t in RelicContainer) Destroy(t.gameObject);

            var allRelics = Resources.LoadAll<RelicData>("Relics");
            if (allRelics == null || allRelics.Length == 0) return;

            var rm = GameManager.Instance?.RelicManager;
            var pool = allRelics
                .Where(r => r != null && (rm == null || !rm.HasRelic(r.RelicId)))
                .ToList();

            var picks = PickRandom(pool, 3, r => r.RelicId);

            foreach (var relic in picks)
            {
                int price = RelicPrice(relic.Rarity);
                CreateRelicItem(relic, price);
            }
        }

        private void CreateRelicItem(RelicData relic, int price)
        {
            var item = new GameObject("RelicItem");
            item.AddComponent<RectTransform>();
            item.transform.SetParent(RelicContainer, false);

            var le = item.AddComponent<LayoutElement>();
            le.preferredHeight = 62f;
            le.flexibleWidth   = 1f;

            item.AddComponent<Image>().color = new Color(0.14f, 0.1f, 0.06f, 1f);

            // 遗物名
            var nameGo = new GameObject("Name");
            nameGo.AddComponent<RectTransform>();
            nameGo.transform.SetParent(item.transform, false);
            var nameRt = nameGo.GetComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0f, 0.55f);
            nameRt.anchorMax = new Vector2(0.68f, 1f);
            nameRt.offsetMin = new Vector2(10f, 0f);
            nameRt.offsetMax = Vector2.zero;
            var nameTmp = nameGo.AddComponent<TextMeshProUGUI>();
            nameTmp.text      = relic.RelicName;
            nameTmp.fontSize  = 18;
            nameTmp.alignment = TextAlignmentOptions.MidlineLeft;
            nameTmp.color     = new Color(1f, 0.85f, 0.5f);
            nameTmp.fontStyle = FontStyles.Bold;

            // 描述
            var descGo = new GameObject("Desc");
            descGo.AddComponent<RectTransform>();
            descGo.transform.SetParent(item.transform, false);
            var descRt = descGo.GetComponent<RectTransform>();
            descRt.anchorMin = new Vector2(0f, 0.05f);
            descRt.anchorMax = new Vector2(0.68f, 0.55f);
            descRt.offsetMin = new Vector2(10f, 0f);
            descRt.offsetMax = Vector2.zero;
            var descTmp = descGo.AddComponent<TextMeshProUGUI>();
            descTmp.text      = relic.Description;
            descTmp.fontSize  = 14;
            descTmp.alignment = TextAlignmentOptions.MidlineLeft;
            descTmp.color     = new Color(0.75f, 0.75f, 0.75f);

            // 购买按钮
            var btnGo = new GameObject("BuyButton");
            btnGo.AddComponent<RectTransform>();
            btnGo.transform.SetParent(item.transform, false);
            var btnRt = btnGo.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0.7f, 0.1f);
            btnRt.anchorMax = new Vector2(0.98f, 0.9f);
            btnRt.offsetMin = btnRt.offsetMax = Vector2.zero;
            btnGo.AddComponent<Image>().color = new Color(0.25f, 0.45f, 0.2f);
            var btn = btnGo.AddComponent<Button>();

            var btnLabel = new GameObject("Label");
            btnLabel.AddComponent<RectTransform>();
            btnLabel.transform.SetParent(btnGo.transform, false);
            var lRt = btnLabel.GetComponent<RectTransform>();
            lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one;
            lRt.offsetMin = lRt.offsetMax = Vector2.zero;
            var lTmp = btnLabel.AddComponent<TextMeshProUGUI>();
            lTmp.text      = $"购买\n{price} 金";
            lTmp.fontSize  = 15;
            lTmp.alignment = TextAlignmentOptions.Center;
            lTmp.color     = Color.white;

            // 金币不足时置灰
            var run = SaveManager.Instance.Current.ActiveRun;
            btn.interactable = run != null && run.Gold >= price;

            var captured = relic;
            var capturedPrice = price;
            btn.onClick.AddListener(() => OnBuyRelic(captured, capturedPrice, item));
        }

        private void OnBuyRelic(RelicData relic, int price, GameObject item)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null || run.Gold < price) return;

            run.Gold -= price;
            SaveManager.Instance.Save();
            GameManager.Instance?.RelicManager?.AddRelic(relic);
            Destroy(item);
            RefreshGold();
            RefreshRemoveButton();
        }

        private static int RelicPrice(RelicRarity r) => r switch
        {
            RelicRarity.Common   => 150,
            RelicRarity.Uncommon => 250,
            RelicRarity.Rare     => 400,
            RelicRarity.Boss     => 500,
            _                    => 150
        };

        // ── 消除卡牌服务 ──────────────────────────────────────────────────────

        private void RefreshRemoveButton()
        {
            if (RemoveCardButton == null) return;
            var run = SaveManager.Instance.Current.ActiveRun;
            bool canRemove = !_hasRemovedCard
                          && run != null
                          && run.Gold >= RemoveCardCost
                          && run.Deck.Count > 0;
            RemoveCardButton.interactable = canRemove;

            if (RemoveCardPriceText)
                RemoveCardPriceText.text = $"消除一张卡牌（{RemoveCardCost} 金）";
        }

        private void OpenRemovePanel()
        {
            if (RemoveCardPanel == null) return;
            RemoveCardPanel.SetActive(true);
            BuildRemoveList();
        }

        private void CloseRemovePanel()
        {
            if (RemoveCardPanel) RemoveCardPanel.SetActive(false);
        }

        private void BuildRemoveList()
        {
            if (RemoveCardListContent == null) return;
            foreach (Transform t in RemoveCardListContent) Destroy(t.gameObject);

            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null) return;

            if (CardDatabase == null) CardDatabase = Resources.Load<CardDatabase>("CardDatabase");
            if (CardDatabase == null) return;
            CardDatabase.Init();

            for (int i = 0; i < run.Deck.Count; i++)
            {
                var entry = run.Deck[i];
                var data  = CardDatabase.GetById(entry.CardId);
                if (data == null) continue;
                CreateRemoveItem(data.CardName, entry.IsUpgraded, i);
            }
        }

        private void CreateRemoveItem(string cardName, bool isUpgraded, int deckIndex)
        {
            var go = new GameObject("RemoveItem");
            go.AddComponent<RectTransform>();
            go.transform.SetParent(RemoveCardListContent, false);

            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 48f;
            le.flexibleWidth   = 1f;

            go.AddComponent<Image>().color = new Color(0.15f, 0.08f, 0.08f, 1f);

            var nameGo = new GameObject("Name");
            nameGo.AddComponent<RectTransform>();
            nameGo.transform.SetParent(go.transform, false);
            var nameRt = nameGo.GetComponent<RectTransform>();
            nameRt.anchorMin = Vector2.zero;
            nameRt.anchorMax = new Vector2(0.7f, 1f);
            nameRt.offsetMin = new Vector2(10f, 0f);
            nameRt.offsetMax = Vector2.zero;
            var nameTmp = nameGo.AddComponent<TextMeshProUGUI>();
            nameTmp.text      = isUpgraded ? $"{cardName}+" : cardName;
            nameTmp.fontSize  = 20;
            nameTmp.alignment = TextAlignmentOptions.MidlineLeft;
            nameTmp.color     = Color.white;

            var btnGo = new GameObject("RemoveBtn");
            btnGo.AddComponent<RectTransform>();
            btnGo.transform.SetParent(go.transform, false);
            var btnRt = btnGo.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0.72f, 0.1f);
            btnRt.anchorMax = new Vector2(0.98f, 0.9f);
            btnRt.offsetMin = btnRt.offsetMax = Vector2.zero;
            btnGo.AddComponent<Image>().color = new Color(0.55f, 0.1f, 0.1f);
            var btn = btnGo.AddComponent<Button>();

            var lGo = new GameObject("Label");
            lGo.AddComponent<RectTransform>();
            lGo.transform.SetParent(btnGo.transform, false);
            var lRt = lGo.GetComponent<RectTransform>();
            lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one;
            lRt.offsetMin = lRt.offsetMax = Vector2.zero;
            var lTmp = lGo.AddComponent<TextMeshProUGUI>();
            lTmp.text = "消除"; lTmp.fontSize = 18;
            lTmp.alignment = TextAlignmentOptions.Center;
            lTmp.color = Color.white;

            var captured = deckIndex;
            btn.onClick.AddListener(() => OnRemoveCard(captured));
        }

        private void OnRemoveCard(int deckIndex)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null || run.Gold < RemoveCardCost) return;
            if (deckIndex < 0 || deckIndex >= run.Deck.Count) return;

            run.Gold -= RemoveCardCost;
            run.Deck.RemoveAt(deckIndex);
            SaveManager.Instance.Save();

            _hasRemovedCard = true;
            CloseRemovePanel();
            RefreshGold();
            RefreshRemoveButton();
        }

        private void OnContinue() => MapManager.Instance?.ReturnToMap();

        // ── 工具方法 ──────────────────────────────────────────────────────────

        private static List<T> PickRandom<T>(List<T> pool, int count, System.Func<T, string> keySelector)
        {
            var result = new List<T>();
            var used   = new HashSet<string>();
            var rng    = new System.Random();
            for (int i = 0; i < count; i++)
            {
                var avail = pool.Where(x => !used.Contains(keySelector(x))).ToList();
                if (avail.Count == 0) break;
                var pick = avail[rng.Next(avail.Count)];
                result.Add(pick);
                used.Add(keySelector(pick));
            }
            return result;
        }
    }
}
