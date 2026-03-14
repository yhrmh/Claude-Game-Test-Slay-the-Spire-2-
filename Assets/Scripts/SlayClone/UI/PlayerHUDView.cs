using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Battle;

namespace SlayClone.UI
{
    // 挂在 PlayerPanel，自订阅战斗事件，自刷新
    public class PlayerHUDView : MonoBehaviour
    {
        [Header("HP")]
        public Slider HpBar;
        public TextMeshProUGUI HpText;

        [Header("格挡")]
        public GameObject BlockGroup;   // 有格挡时显示，无则隐藏
        public TextMeshProUGUI BlockText;

        [Header("Buff 区")]
        public Transform BuffContainer;
        public GameObject BuffIconPrefab;

        private CharacterStats _player;
        private BattleContext _ctx;
        private readonly Dictionary<BuffId, BuffIconView> _buffIcons = new();
        private int _lastHP;
        private Image _bgImg;

        public void Setup(BattleContext ctx)
        {
            _ctx    = ctx;
            _player = ctx.Player;
            _lastHP = ctx.Player.CurrentHP;
            _bgImg  = transform.Find("Background")?.GetComponent<Image>();
            ctx.OnBattleEvent += OnBattleEvent;
            Refresh();
        }

        private void OnBattleEvent(BattleEventType type, object _)
        {
            if (type == BattleEventType.DamageDealt)
            {
                int dmg = _lastHP - _player.CurrentHP;
                if (dmg > 0) { SpawnDamageNumber(dmg); StartCoroutine(FlashHit()); }
            }

            if (type is BattleEventType.DamageDealt
                     or BattleEventType.BlockGained
                     or BattleEventType.BuffApplied
                     or BattleEventType.TurnStart
                     or BattleEventType.TurnEnd
                     or BattleEventType.CardPlayed)
                Refresh();
        }

        private void Refresh()
        {
            if (_player == null) return;

            float ratio = _player.MaxHP > 0 ? (float)_player.CurrentHP / _player.MaxHP : 0f;
            if (HpBar)  HpBar.value = ratio;
            if (HpText) HpText.text = $"{_player.CurrentHP} / {_player.MaxHP}";

            bool hasBlock = _player.Block > 0;
            if (BlockGroup) BlockGroup.SetActive(hasBlock);
            if (BlockText)  BlockText.text = _player.Block.ToString();

            _lastHP = _player.CurrentHP;

            RefreshBuffs();
        }

        private void SpawnDamageNumber(int amount)
        {
            var prefab = Resources.Load<GameObject>("Prefabs/DamageNumber");
            if (prefab == null) return;
            var go = Instantiate(prefab, transform);
            go.GetComponent<RectTransform>().anchoredPosition = Vector2.up * 80f;
            go.GetComponent<DamageNumber>().Play(amount, new Color(1f, 0.3f, 0.2f));
        }

        private IEnumerator FlashHit()
        {
            var original = _bgImg ? _bgImg.color : Color.black;
            if (_bgImg) _bgImg.color = new Color(0.6f, 0.1f, 0.1f, 0.9f);
            yield return new WaitForSeconds(0.12f);
            if (_bgImg) _bgImg.color = original;
        }

        private void RefreshBuffs()
        {
            if (BuffContainer == null) return;
            if (BuffIconPrefab == null)
                BuffIconPrefab = Resources.Load<GameObject>("Prefabs/BuffIconView");
            if (BuffIconPrefab == null) return;

            foreach (BuffId id in System.Enum.GetValues(typeof(BuffId)))
            {
                _player.Buffs.TryGetValue(id, out int stacks);

                if (stacks > 0)
                {
                    if (!_buffIcons.TryGetValue(id, out var icon))
                    {
                        var go = Instantiate(BuffIconPrefab, BuffContainer);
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

        private void OnDestroy()
        {
            if (_ctx != null) _ctx.OnBattleEvent -= OnBattleEvent;
        }
    }
}
