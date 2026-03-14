using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Data;

namespace SlayClone.UI
{
    public class EventManager : MonoBehaviour
    {
        public static EventManager Instance { get; private set; }

        [Header("UI 引用")]
        public TextMeshProUGUI TitleText;
        public TextMeshProUGUI DescriptionText;
        public Transform ChoiceContainer;
        public GameObject ChoiceButtonPrefab;

        private MapNode _currentNode;
        private MapData _currentMapData;

        private void Awake() => Instance = this;

        public void ShowRandomEvent(MapNode node, MapData mapData)
        {
            _currentNode    = node;
            _currentMapData = mapData;

            var allEvents = Resources.LoadAll<EventData>("Events");
            if (allEvents == null || allEvents.Length == 0)
            {
                Debug.LogWarning("[EventManager] 没有找到任何 EventData，直接返回地图");
                FinishEvent();
                return;
            }

            var ev = allEvents[Random.Range(0, allEvents.Length)];
            ShowEvent(ev);
        }

        private void ShowEvent(EventData ev)
        {
            if (TitleText)       TitleText.text       = ev.Title;
            if (DescriptionText) DescriptionText.text = ev.Description;

            if (ChoiceContainer == null) return;
            foreach (Transform t in ChoiceContainer) Destroy(t.gameObject);

            if (ChoiceButtonPrefab == null)
                ChoiceButtonPrefab = Resources.Load<GameObject>("Prefabs/EventChoiceButton");

            foreach (var choice in ev.Choices)
            {
                var go  = Instantiate(ChoiceButtonPrefab, ChoiceContainer);
                var btn = go.GetComponent<Button>();
                var lbl = go.GetComponentInChildren<TextMeshProUGUI>();

                string preview = BuildPreviewText(choice);
                if (lbl) lbl.text = $"{choice.Text}{preview}";

                var captured = choice;
                if (btn)
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() => ApplyChoice(captured));
                }
            }
        }

        private static string BuildPreviewText(EventChoice choice) => choice.Effect switch
        {
            EventEffectType.GainHP       => $" (+{choice.Value} HP)",
            EventEffectType.LoseHP       => $" (-{choice.Value} HP)",
            EventEffectType.GainGold     => $" (+{choice.Value} 金币)",
            EventEffectType.LoseGold     => $" (-{choice.Value} 金币)",
            EventEffectType.AddRandomCard => " (获得随机卡牌)",
            _                            => ""
        };

        private void ApplyChoice(EventChoice choice)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null) { FinishEvent(); return; }

            switch (choice.Effect)
            {
                case EventEffectType.GainHP:
                    run.CurrentHP = Mathf.Min(run.CurrentHP + choice.Value, run.MaxHP);
                    break;

                case EventEffectType.LoseHP:
                    run.CurrentHP = Mathf.Max(1, run.CurrentHP - choice.Value);
                    break;

                case EventEffectType.GainGold:
                    run.Gold += choice.Value;
                    break;

                case EventEffectType.LoseGold:
                    run.Gold = Mathf.Max(0, run.Gold - choice.Value);
                    break;

                case EventEffectType.AddRandomCard:
                    AddRandomCardToRun(run);
                    break;

                case EventEffectType.Nothing:
                default:
                    break;
            }

            SaveManager.Instance.Save();
            FinishEvent();
        }

        private static void AddRandomCardToRun(RunData run)
        {
            var db = Resources.Load<CardDatabase>("CardDatabase");
            if (db == null) return;
            db.Init();

            var pool = db.AllCards
                .Where(c => c != null
                         && c.Type != CardType.Status
                         && c.Type != CardType.Curse)
                .ToList();

            if (pool.Count == 0) return;
            var card = pool[Random.Range(0, pool.Count)];
            run.Deck.Add(new CardSaveEntry { CardId = card.CardId });
        }

        private void FinishEvent()
        {
            MapManager.Instance?.MarkCompleted(_currentNode);
            GameManager.Instance?.TransitionTo(GamePhase.Map);
        }
    }
}
