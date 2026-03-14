using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Battle;

namespace SlayClone.UI
{
    // 主角角色视图，显示在战场左侧
    public class PlayerCharacterView : MonoBehaviour
    {
        [Header("角色外观")]
        public Image Body;

        [Header("HP")]
        public Slider HpBar;
        public TextMeshProUGUI HpText;

        [Header("格挡")]
        public GameObject BlockGroup;
        public TextMeshProUGUI BlockText;

        [Header("Buff 区")]
        public Transform BuffContainer;

        private BattleContext _ctx;
        private CharacterStats _player;
        private readonly Dictionary<BuffId, BuffIconView> _buffIcons = new();
        private int _lastHP;

        public void Setup(BattleContext ctx)
        {
            _ctx    = ctx;
            _player = ctx.Player;
            _lastHP = ctx.Player.CurrentHP;
            ctx.OnBattleEvent += OnBattleEvent;

            // 加载铁甲战士立绘
            if (Body != null && Body.sprite == null)
            {
                var spr = Resources.Load<Sprite>("images/packed/character_select/char_select_ironclad");
                if (spr != null) Body.sprite = spr;
            }

            Refresh();
        }

        private void OnBattleEvent(BattleEventType type, object data)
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
            var original = Body ? Body.color : Color.white;
            if (Body) Body.color = new Color(1f, 0.2f, 0.2f);
            yield return new WaitForSeconds(0.15f);
            if (Body) Body.color = original;
        }

        private void RefreshBuffs()
        {
            if (BuffContainer == null || _player == null) return;
            var prefab = Resources.Load<GameObject>("Prefabs/BuffIconView");
            if (prefab == null) return;

            foreach (BuffId id in System.Enum.GetValues(typeof(BuffId)))
            {
                _player.Buffs.TryGetValue(id, out int stacks);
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

        private void OnDestroy()
        {
            if (_ctx != null) _ctx.OnBattleEvent -= OnBattleEvent;
        }
    }
}
