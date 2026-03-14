using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SlayClone.Battle;
using SlayClone.Data;
using SlayClone.UI;

namespace SlayClone
{
    /// <summary>
    /// 挂载在 slay 场景 BattleSystem 节点上。
    /// 负责从 RunData（或测试配置）构建 BattleContext，启动 BattleStateMachine，
    /// 并在 Update 中驱动 FSM Tick。
    /// </summary>
    [DefaultExecutionOrder(-100)]   // 保证早于 HandCardView / BattleSceneSetup 执行
    public class BattleInitializer : MonoBehaviour
    {
        [Header("数据引用")]
        public CardDatabase CardDatabase;
        public List<EnemyData> TestEnemies;  // 仅测试用

        [Header("测试模式")]
        public bool UseTestSetup = true;
        [Tooltip("测试用卡牌，不填则使用默认初始牌组")]
        public List<CardData> TestDeck;
        public int TestPlayerHP = 80;

        public BattleContext Context { get; private set; }
        public BattleStateMachine StateMachine { get; private set; }

        public static BattleInitializer Instance { get; private set; }

        private MapNodeType _nodeType = MapNodeType.Combat;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            // 只建立数据层，不启动 FSM
            // FSM 由 BattleSceneSetup.Init() 在 UI 全部就绪后调用 LaunchFSM()
            PrepareContext();
        }

        private void Update()
        {
            StateMachine?.Tick();
        }

        public void StartBattle(MapNodeType nodeType = MapNodeType.Combat)
        {
            _nodeType      = nodeType;
            PrepareContext();
            Context.IsBoss  = nodeType == MapNodeType.Boss;
            Context.IsElite = nodeType == MapNodeType.Elite;
            // LaunchFSM 由 BattleSceneSetup.Init() 在 UI 就绪后调用
        }

        // 建立 Context，不启动 FSM（供 Start() 调用）
        private void PrepareContext()
        {
            var deck = BuildDeck();
            var player = BuildPlayer();
            var enemies = BuildEnemies();

            var deckManager = new DeckManager();
            deckManager.InitDeck(deck);

            Context = new BattleContext
            {
                Player = player,
                Enemies = enemies,
                Deck = deckManager,
                MaxEnergy = 3
            };

            StateMachine = new BattleStateMachine(Context);
            StateMachine.OnStateChanged += OnStateChanged;
            Context.OnBattleEvent += OnBattleEvent;

            // 遗物系统注册当前战斗上下文
            GameManager.Instance?.RelicManager?.RegisterBattle(Context);
        }

        // public：由 BattleSceneSetup.Init() 在 UI 就绪后调用
        public void LaunchFSM()
        {
            // 确保 BattleLayer 可见（GameManager 默认把所有 Layer 关闭）
            if (GameManager.Instance != null)
                GameManager.Instance.TransitionTo(GamePhase.Battle);

            StateMachine.Start(BattleStateType.PlayerTurn);

            // 分发 BattleStart 事件，触发古老金币等遗物效果
            Context.DispatchEvent(BattleEventType.BattleStart);

            Debug.Log($"[BattleInitializer] 战斗开始 | 玩家HP:{Context.Player.CurrentHP} | 敌人:{Context.Enemies.Count}个");
        }

        private List<CardData> BuildDeck()
        {
            if (UseTestSetup && TestDeck is { Count: > 0 })
                return new List<CardData>(TestDeck);

            // 从存档构建
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run != null && CardDatabase != null)
            {
                CardDatabase.Init();
                var cards = new List<CardData>();
                foreach (var entry in run.Deck)
                {
                    var data = CardDatabase.GetById(entry.CardId);
                    if (data != null)
                    {
                        // 升级版本：优先 UpgradedVersion 字段，兜底找 {id}_plus
                        var upgraded = data.UpgradedVersion ?? CardDatabase.GetById(entry.CardId + "_plus");
                        cards.Add(entry.IsUpgraded && upgraded != null ? upgraded : data);
                    }
                    else
                    {
                        Debug.LogWarning($"[BattleInitializer] 找不到卡牌: {entry.CardId}");
                    }
                }
                return cards;
            }

            Debug.LogWarning("[BattleInitializer] 无存档且无测试牌组，使用空牌组");
            return new List<CardData>();
        }

        private CharacterStats BuildPlayer()
        {
            var run = UseTestSetup ? null : SaveManager.Instance.Current.ActiveRun;
            return new CharacterStats
            {
                Name = "铁甲战士",
                MaxHP = run?.MaxHP ?? TestPlayerHP,
                CurrentHP = run?.CurrentHP ?? TestPlayerHP,
            };
        }

        private List<EnemyStats> BuildEnemies()
        {
            // 测试模式优先
            if (TestEnemies is { Count: > 0 })
            {
                var list = new List<EnemyStats>();
                foreach (var data in TestEnemies)
                    list.Add(data.CreateInstance());
                return list;
            }

            // 按节点类型加载对应级别的敌人
            var allEnemies = Resources.LoadAll<EnemyData>("Enemies");
            var tier = _nodeType switch
            {
                MapNodeType.Elite => EnemyTier.Elite,
                MapNodeType.Boss  => EnemyTier.Boss,
                _                 => EnemyTier.Normal,
            };

            var pool = allEnemies.Where(e => e.Tier == tier).ToList();

            if (pool.Count > 0)
            {
                var result = new List<EnemyStats>();
                if (tier == EnemyTier.Normal)
                {
                    // 普通战：随机 1-2 个敌人
                    int count = Random.Range(1, 3);
                    foreach (var e in pool.OrderBy(_ => Random.value).Take(count))
                        result.Add(e.CreateInstance());
                }
                else
                {
                    // 精英/Boss：随机选一个
                    result.Add(pool[Random.Range(0, pool.Count)].CreateInstance());
                }
                return result;
            }

            // 兜底：无配置时用默认邪教信徒
            Debug.LogWarning($"[BattleInitializer] 找不到 {tier} 级敌人，使用默认邪教信徒");
            var dummy = new EnemyStats
            {
                Name      = "邪教信徒",
                MaxHP     = 48,
                CurrentHP = 48,
            };
            dummy.MovePattern.Add(new EnemyMove { Intent = EnemyIntent.Attack, Value = 8 });
            dummy.MovePattern.Add(new EnemyMove { Intent = EnemyIntent.Block,  Value = 5 });
            dummy.Init();
            return new List<EnemyStats> { dummy };
        }

        private void OnStateChanged(BattleStateType from, BattleStateType to)
        {
            Debug.Log($"[Battle] {from} → {to}");

            if (to == BattleStateType.BattleEnd)
                HandleBattleEnd();
        }

        private void OnBattleEvent(BattleEventType type, object data)
        {
            // 此处可转发给 UI，暂时只打日志
            Debug.Log($"[BattleEvent] {type}");
        }

        private void HandleBattleEnd()
        {
            bool victory = Context.Result == BattleResult.Victory;
            Debug.Log($"[Battle] 结果: {(victory ? "胜利" : "失败")} IsBoss={Context.IsBoss}");

            GameManager.Instance?.RelicManager?.UnregisterBattle();

            var run = SaveManager.Instance.Current.ActiveRun;
            if (run != null)
            {
                run.CurrentHP = Context.Player.CurrentHP;
                SaveManager.Instance.Save();
            }

            if (GameManager.Instance == null) return;

            if (!victory)
            {
                GameManager.Instance.TransitionTo(GamePhase.GameOver);
                return;
            }

            if (Context.IsBoss)
            {
                // Boss 胜利 → 进入胜利界面，结束本局
                GameManager.Instance.TransitionTo(GamePhase.Victory);
                VictoryManager.Instance?.Show();
            }
            else if (Context.IsElite)
            {
                // 精英胜利 → 奖励更丰厚（金币 25-50 + 遗物概率）
                GameManager.Instance.TransitionTo(GamePhase.Reward);
                int gold = 25 + Random.Range(0, 26);
                RewardManager.Instance?.ShowReward(gold, isElite: true);
            }
            else
            {
                // 普通战斗胜利 → 奖励界面
                GameManager.Instance.TransitionTo(GamePhase.Reward);
                int gold = 10 + Random.Range(0, 26);
                RewardManager.Instance?.ShowReward(gold);
            }
        }
    }
}
