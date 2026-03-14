using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using SlayClone.Battle;

namespace SlayClone.UI
{
    public class EnemyView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI 引用")]
        public TextMeshProUGUI NameText;
        public TextMeshProUGUI HpText;
        public Slider HpBar;
        public Image BlockIcon;
        public TextMeshProUGUI BlockText;
        public Image IntentIcon;
        public TextMeshProUGUI IntentText;
        public Transform BuffContainer;
        public Image Highlight;

        public EnemyStats Stats { get; private set; }

        private readonly Dictionary<BuffId, BuffIconView> _buffIcons = new();
        private Image _bodyImg;
        private int _lastHP;

        public void Setup(EnemyStats stats)
        {
            Stats   = stats;
            _lastHP = stats.CurrentHP;
            _bodyImg = transform.Find("Body")?.GetComponent<Image>();

            // 设置怪物图像
            if (_bodyImg != null && stats.Portrait != null)
                _bodyImg.sprite = stats.Portrait;

            Refresh();
            BattleInitializer.Instance.Context.OnBattleEvent += OnBattleEvent;
        }

        private void OnBattleEvent(BattleEventType type, object data)
        {
            switch (type)
            {
                case BattleEventType.DamageDealt:
                    int dmg = _lastHP - Stats.CurrentHP;
                    if (dmg > 0) { SpawnDamageNumber(dmg); StartCoroutine(FlashHit()); }
                    Refresh();
                    break;
                case BattleEventType.BlockGained:
                case BattleEventType.BuffApplied:
                case BattleEventType.TurnStart:
                case BattleEventType.TurnEnd:
                    Refresh();
                    break;
                case BattleEventType.EnemyDied:
                    if (data is EnemyStats dead && dead == Stats)
                        gameObject.SetActive(false);
                    break;
            }
        }

        private void Refresh()
        {
            if (Stats == null) return;

            if (NameText) NameText.text = Stats.Name;
            if (HpText)   HpText.text   = $"{Stats.CurrentHP} / {Stats.MaxHP}";
            if (HpBar)    HpBar.value   = Stats.MaxHP > 0 ? (float)Stats.CurrentHP / Stats.MaxHP : 0f;

            bool hasBlock = Stats.Block > 0;
            if (BlockIcon) BlockIcon.gameObject.SetActive(hasBlock);
            if (BlockText) { BlockText.gameObject.SetActive(hasBlock); BlockText.text = Stats.Block.ToString(); }

            _lastHP = Stats.CurrentHP;

            RefreshIntent();
            RefreshBuffs();
        }

        private void SpawnDamageNumber(int amount)
        {
            var prefab = Resources.Load<GameObject>("Prefabs/DamageNumber");
            if (prefab == null) return;
            var go = Instantiate(prefab, transform);
            go.GetComponent<RectTransform>().anchoredPosition = Vector2.up * 60f;
            go.GetComponent<DamageNumber>().Play(amount, new Color(1f, 0.3f, 0.2f));
        }

        private IEnumerator FlashHit()
        {
            var original = _bodyImg ? _bodyImg.color : Color.white;
            if (_bodyImg) _bodyImg.color = new Color(1f, 0.2f, 0.2f);
            yield return new WaitForSeconds(0.12f);
            if (_bodyImg) _bodyImg.color = original;
        }

        // 意图类型 → Resources 路径（无扩展名）
        private static readonly Dictionary<EnemyIntent, string> IntentSpritePaths = new()
        {
            { EnemyIntent.Attack,       "images/packed/intents/attack/intent_attack_1"  },
            { EnemyIntent.Block,        "images/packed/intents/intent_defend"            },
            { EnemyIntent.Buff,         "images/packed/intents/intent_buff"              },
            { EnemyIntent.Debuff,       "images/packed/intents/intent_debuff"            },
            { EnemyIntent.AttackBuff,   "images/packed/intents/attack/intent_attack_1"   },
            { EnemyIntent.AttackDebuff, "images/packed/intents/attack/intent_attack_1"   },
        };

        private void RefreshIntent()
        {
            if (Stats.CurrentIntent == null)
            {
                if (IntentIcon) IntentIcon.gameObject.SetActive(false);
                if (IntentText) IntentText.gameObject.SetActive(false);
                return;
            }

            if (IntentIcon) IntentIcon.gameObject.SetActive(true);
            if (IntentText) IntentText.gameObject.SetActive(true);

            var intent = Stats.CurrentIntent.Intent;

            // 数值标签 + 颜色
            var (label, color) = intent switch
            {
                EnemyIntent.Attack       => ($"{Stats.CurrentIntent.Value}",    new Color(0.9f,  0.25f, 0.2f)),
                EnemyIntent.Block        => ($"{Stats.CurrentIntent.Value}",    new Color(0.25f, 0.55f, 0.95f)),
                EnemyIntent.Buff         => ("强化",                            new Color(0.9f,  0.75f, 0.1f)),
                EnemyIntent.Debuff       => ("减益",                            new Color(0.7f,  0.3f,  0.9f)),
                EnemyIntent.AttackBuff   => ($"{Stats.CurrentIntent.Value}+",   new Color(0.95f, 0.5f,  0.1f)),
                EnemyIntent.AttackDebuff => ($"{Stats.CurrentIntent.Value}↓",   new Color(0.95f, 0.3f,  0.5f)),
                _                        => ("?",                               Color.white)
            };

            if (IntentText) { IntentText.text = label; IntentText.color = color; }

            // 意图图标（优先用真实图片，找不到退化为纯色方块）
            if (IntentIcon)
            {
                IntentSpritePaths.TryGetValue(intent, out var path);
                if (string.IsNullOrEmpty(path))
                    path = "images/packed/intents/intent_unknown";

                var spr = Resources.Load<Sprite>(path);
                if (spr != null)
                {
                    IntentIcon.sprite = spr;
                    IntentIcon.color  = Color.white;
                }
                else
                {
                    IntentIcon.sprite = null;
                    IntentIcon.color  = color;
                }
            }
        }

        private void RefreshBuffs()
        {
            if (BuffContainer == null || Stats == null) return;
            var prefab = Resources.Load<GameObject>("Prefabs/BuffIconView");
            if (prefab == null) return;

            foreach (BuffId id in System.Enum.GetValues(typeof(BuffId)))
            {
                Stats.Buffs.TryGetValue(id, out int stacks);

                if (stacks > 0)
                {
                    if (!_buffIcons.TryGetValue(id, out var icon))
                    {
                        var go = Instantiate(prefab, BuffContainer);
                        icon = go.GetComponent<BuffIconView>();
                        _buffIcons[id] = icon;
                    }
                    icon.Setup(id, stacks);
                }
                else if (_buffIcons.TryGetValue(id, out var icon))
                {
                    icon.gameObject.SetActive(false);
                }
            }
        }

        public void OnPointerEnter(PointerEventData _)
        {
            if (Highlight) Highlight.gameObject.SetActive(true);
        }

        public void OnPointerExit(PointerEventData _)
        {
            if (Highlight) Highlight.gameObject.SetActive(false);
        }

        public void OnPointerClick(PointerEventData _)
        {
            HandCardView.Instance?.OnEnemyClicked(Stats);
        }

        private void OnDestroy()
        {
            if (BattleInitializer.Instance?.Context != null)
                BattleInitializer.Instance.Context.OnBattleEvent -= OnBattleEvent;
        }
    }
}
