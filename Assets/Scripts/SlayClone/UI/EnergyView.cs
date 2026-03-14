using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlayClone.Battle;

namespace SlayClone.UI
{
    // 能量球：运行时动态生成，不需要预制体
    public class EnergyView : MonoBehaviour
    {
        [Header("容器（水平布局）")]
        public Transform OrbContainer;
        public TextMeshProUGUI EnergyLabel; // 可选：显示 "2/3" 文本

        [Tooltip("能量球尺寸（UI 单位）")]
        public float OrbSize = 28f;
        [Tooltip("能量球间距")]
        public float OrbSpacing = 6f;

        private readonly List<Image> _orbs = new();
        private BattleContext _ctx;

        private static readonly Color OrbFull  = new(0.25f, 0.55f, 1f);
        private static readonly Color OrbEmpty = new(0.15f, 0.15f, 0.25f);

        public void Setup(BattleContext ctx)
        {
            _ctx = ctx;
            BuildOrbs(ctx.MaxEnergy);
            ctx.OnBattleEvent += OnBattleEvent;
            Refresh();
        }

        private void OnBattleEvent(BattleEventType type, object _)
        {
            if (type is BattleEventType.TurnStart
                     or BattleEventType.CardPlayed
                     or BattleEventType.TurnEnd)
                Refresh();
        }

        private void BuildOrbs(int max)
        {
            foreach (var o in _orbs) Destroy(o.gameObject);
            _orbs.Clear();

            for (int i = 0; i < max; i++)
            {
                var go = new GameObject($"Orb{i}", typeof(RectTransform));
                go.transform.SetParent(OrbContainer, false);

                var rt = go.GetComponent<RectTransform>();
                rt.sizeDelta        = new Vector2(OrbSize, OrbSize);
                rt.anchoredPosition = new Vector2(i * (OrbSize + OrbSpacing), 0f);

                var img = go.AddComponent<Image>();
                img.color = OrbFull;
                _orbs.Add(img);
            }
        }

        private void Refresh()
        {
            if (_ctx == null) return;

            // 如果 MaxEnergy 改变（遗物等），重建
            if (_orbs.Count != _ctx.MaxEnergy)
                BuildOrbs(_ctx.MaxEnergy);

            for (int i = 0; i < _orbs.Count; i++)
                _orbs[i].color = i < _ctx.Energy ? OrbFull : OrbEmpty;

            if (EnergyLabel) EnergyLabel.text = $"{_ctx.Energy}/{_ctx.MaxEnergy}";
        }

        private void OnDestroy()
        {
            if (_ctx != null) _ctx.OnBattleEvent -= OnBattleEvent;
        }
    }
}
