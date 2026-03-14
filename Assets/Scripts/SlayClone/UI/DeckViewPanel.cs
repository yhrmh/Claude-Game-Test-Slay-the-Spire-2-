using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;

namespace SlayClone.UI
{
    // 地图界面：查看当前卡组
    public class DeckViewPanel : MonoBehaviour
    {
        public GameObject Panel;
        public Transform  CardListContent;
        public Button     CloseButton;
        public TextMeshProUGUI TitleText;

        private CardDatabase _db;

        private void Start()
        {
            if (Panel) Panel.SetActive(false);
            if (CloseButton) CloseButton.onClick.AddListener(Hide);
        }

        public void Show()
        {
            if (Panel) Panel.SetActive(true);
            BuildList();
        }

        public void Hide()
        {
            if (Panel) Panel.SetActive(false);
        }

        private void BuildList()
        {
            if (CardListContent == null) return;
            foreach (Transform t in CardListContent) Destroy(t.gameObject);

            var run = SaveManager.Instance?.Current?.ActiveRun;
            if (run == null) return;

            if (_db == null) _db = Resources.Load<CardDatabase>("CardDatabase");
            if (_db == null) return;
            _db.Init();

            var cards = new List<(string name, CardRarity rarity, bool upgraded)>();
            foreach (var entry in run.Deck)
            {
                var data = _db.GetById(entry.CardId);
                if (data == null) continue;
                cards.Add((data.CardName, data.Rarity, entry.IsUpgraded));
            }
            cards.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.Ordinal));

            if (TitleText) TitleText.text = $"当前卡组（{cards.Count} 张）";

            foreach (var (name, rarity, upgraded) in cards)
                CreateItem(name, rarity, upgraded);
        }

        private void CreateItem(string cardName, CardRarity rarity, bool upgraded)
        {
            var go = new GameObject("DeckItem");
            go.AddComponent<RectTransform>();
            go.transform.SetParent(CardListContent, false);

            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 44f;
            le.flexibleWidth   = 1f;

            go.AddComponent<Image>().color = new Color(0.1f, 0.08f, 0.14f, 1f);

            var nameGo = new GameObject("Name");
            nameGo.transform.SetParent(go.transform, false);
            var nameRt = nameGo.AddComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0f, 0f);
            nameRt.anchorMax = new Vector2(0.78f, 1f);
            nameRt.offsetMin = new Vector2(12f, 0f);
            nameRt.offsetMax = Vector2.zero;
            var nameTmp = nameGo.AddComponent<TextMeshProUGUI>();
            nameTmp.text      = upgraded ? $"{cardName}+" : cardName;
            nameTmp.fontSize  = 20;
            nameTmp.alignment = TextAlignmentOptions.MidlineLeft;
            nameTmp.color     = RarityColor(rarity);

            var rarityGo = new GameObject("Rarity");
            rarityGo.transform.SetParent(go.transform, false);
            var rarityRt = rarityGo.AddComponent<RectTransform>();
            rarityRt.anchorMin = new Vector2(0.78f, 0f);
            rarityRt.anchorMax = Vector2.one;
            rarityRt.offsetMin = rarityRt.offsetMax = Vector2.zero;
            var rarityTmp = rarityGo.AddComponent<TextMeshProUGUI>();
            rarityTmp.text      = RarityLabel(rarity);
            rarityTmp.fontSize  = 14;
            rarityTmp.alignment = TextAlignmentOptions.Midline;
            rarityTmp.color     = new Color(0.6f, 0.6f, 0.6f);
        }

        private static Color RarityColor(CardRarity r) => r switch
        {
            CardRarity.Common   => new Color(0.88f, 0.88f, 0.88f),
            CardRarity.Uncommon => new Color(0.4f, 0.9f, 0.5f),
            CardRarity.Rare     => new Color(0.5f, 0.7f, 1f),
            _                   => Color.white
        };

        private static string RarityLabel(CardRarity r) => r switch
        {
            CardRarity.Common   => "普通",
            CardRarity.Uncommon => "非普通",
            CardRarity.Rare     => "稀有",
            _                   => ""
        };
    }
}
