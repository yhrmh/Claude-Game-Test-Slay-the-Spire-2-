using System.Collections.Generic;
using UnityEngine;
using SlayClone.Battle;
using SlayClone.Data;
using SlayClone.Relic.Effects;

namespace SlayClone.Relic
{
    public class RelicManager
    {
        private readonly List<RelicInstance> _relics = new();
        private BattleContext _ctx;

        public IReadOnlyList<RelicInstance> Relics => _relics;

        public event System.Action OnRelicsChanged;

        public void AddRelic(RelicData data)
        {
            if (data == null) return;
            if (HasRelic(data.RelicId)) return;

            var instance = new RelicInstance
            {
                Data   = data,
                Effect = CreateEffect(data.RelicId)
            };
            _relics.Add(instance);

            var run = SaveManager.Instance?.Current?.ActiveRun;
            if (run != null && !run.RelicIds.Contains(data.RelicId))
            {
                run.RelicIds.Add(data.RelicId);
                SaveManager.Instance.Save();
            }

            OnRelicsChanged?.Invoke();
            Debug.Log($"[RelicManager] 获得遗物: {data.RelicName}");
        }

        public bool HasRelic(string relicId)
        {
            foreach (var r in _relics)
                if (r.Data.RelicId == relicId) return true;
            return false;
        }

        public void RegisterBattle(BattleContext ctx)
        {
            _ctx = ctx;
            ctx.OnBattleEvent += Dispatch;
            Debug.Log("[RelicManager] 注册战斗事件");
        }

        public void UnregisterBattle()
        {
            if (_ctx == null) return;
            _ctx.OnBattleEvent -= Dispatch;
            _ctx = null;
            Debug.Log("[RelicManager] 注销战斗事件");
        }

        public void LoadFromIds(List<string> ids)
        {
            _relics.Clear();
            if (ids == null) return;

            var allRelics = Resources.LoadAll<RelicData>("Relics");
            var lookup = new Dictionary<string, RelicData>();
            foreach (var r in allRelics)
                if (r != null && !string.IsNullOrEmpty(r.RelicId))
                    lookup[r.RelicId] = r;

            foreach (var id in ids)
            {
                if (lookup.TryGetValue(id, out var data))
                {
                    _relics.Add(new RelicInstance
                    {
                        Data   = data,
                        Effect = CreateEffect(id)
                    });
                }
                else
                {
                    Debug.LogWarning($"[RelicManager] 找不到遗物: {id}");
                }
            }
        }

        private void Dispatch(BattleEventType type, object data)
        {
            foreach (var relic in _relics)
                relic.Effect?.OnBattleEvent(_ctx, type, data);
        }

        private static IRelicEffect CreateEffect(string relicId) => relicId switch
        {
            "burning_sword"   => new BurningSwordEffect(),
            "stone_skin"      => new StoneSkinEffect(),
            "vampiric_fang"   => new VampiricFangEffect(),
            "lucky_coin"      => new LuckyCoinEffect(),
            "ancient_coin"    => new AncientCoinEffect(),
            "energy_crystal"  => new EnergyCrystalEffect(),
            "golden_shield"   => new GoldenShieldEffect(),
            "war_drum"        => new WarDrumEffect(),
            "poison_vial"     => new PoisonVialEffect(),
            "ritual_dagger"   => new RitualDaggerEffect(),
            _                 => null
        };
    }
}
