using UnityEngine;
using SlayClone.Data;
using SlayClone;  // MapGenerator, GameManager, GamePhase, BattleInitializer

namespace SlayClone.UI
{
    public class MapManager : MonoBehaviour
    {
        public static MapManager Instance { get; private set; }

        public MapView        MapView;
        public DeckViewPanel  DeckPanel;
        public RelicHUDView   RelicHUD;
        public UnityEngine.UI.Button ViewDeckButton;

        private MapData _mapData;

        private void Awake() => Instance = this;

        // LoadMap 由 GameManager 主动调用，Start 只做兜底
        private void Start()
        {
            // 初始化常驻遗物栏
            if (RelicHUD != null && GameManager.Instance?.RelicManager != null)
                RelicHUD.Setup(GameManager.Instance.RelicManager);

            // 查看卡组按钮运行时绑定
            if (ViewDeckButton != null && DeckPanel != null)
                ViewDeckButton.onClick.AddListener(DeckPanel.Show);

            if (_mapData != null) return;   // 已由 GameManager 加载过
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run != null) LoadMap(run);
        }

        public void LoadMap(RunData run)
        {
            _mapData = MapGenerator.Generate(run.Seed);

            // 应用已完成节点
            foreach (var id in run.CompletedNodeIds)
            {
                var node = _mapData.Nodes.Find(n => n.Id == id);
                if (node != null) node.Completed = true;
            }

            _mapData.CurrentFloor = run.Floor;

            // 校验 CurrentNodeId：若节点在当前地图里不存在（seed/格式变更），重置为空
            // 重置后 IsAccessible 会让 Floor 0 全部可走，避免全图暗掉
            if (!string.IsNullOrEmpty(run.CurrentNodeId) &&
                _mapData.Nodes.Find(n => n.Id == run.CurrentNodeId) != null)
            {
                _mapData.CurrentNodeId = run.CurrentNodeId;
            }
            else
            {
                _mapData.CurrentNodeId = null;
            }

            if (MapView != null)
                MapView.BuildMap(_mapData, OnNodeClicked);
        }

        private void OnNodeClicked(MapNode node)
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null) return;

            run.CurrentNodeId = node.Id;
            run.Floor         = node.Floor;
            SaveManager.Instance.Save();

            _mapData.CurrentNodeId = node.Id;
            _mapData.CurrentFloor  = node.Floor;

            EnterNode(node);
        }

        private void EnterNode(MapNode node)
        {
            switch (node.Type)
            {
                case MapNodeType.Combat:
                    BattleInitializer.Instance?.StartBattle(MapNodeType.Combat);
                    GameManager.Instance?.TransitionTo(GamePhase.Battle);
                    break;

                case MapNodeType.Elite:
                    BattleInitializer.Instance?.StartBattle(MapNodeType.Elite);
                    GameManager.Instance?.TransitionTo(GamePhase.Battle);
                    break;

                case MapNodeType.Boss:
                    BattleInitializer.Instance?.StartBattle(MapNodeType.Boss);
                    GameManager.Instance?.TransitionTo(GamePhase.Battle);
                    break;

                case MapNodeType.Rest:
                    GameManager.Instance?.TransitionTo(GamePhase.RestSite);
                    RestManager.Instance?.Show();
                    break;

                case MapNodeType.Shop:
                    GameManager.Instance?.TransitionTo(GamePhase.Shop);
                    ShopManager.Instance?.Show();
                    break;

                case MapNodeType.Event:
                    GameManager.Instance?.TransitionTo(GamePhase.Event);
                    EventManager.Instance?.ShowRandomEvent(node, _mapData);
                    break;
            }
        }

        public void MarkCompleted(MapNode node)
        {
            node.Completed = true;
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run == null) return;

            if (!run.CompletedNodeIds.Contains(node.Id))
                run.CompletedNodeIds.Add(node.Id);
            SaveManager.Instance.Save();

            MapView?.RefreshAccessibility(_mapData);
        }

        public void ReturnToMap()
        {
            var run = SaveManager.Instance.Current.ActiveRun;
            if (run != null && _mapData != null)
            {
                var current = _mapData.Nodes.Find(n => n.Id == run.CurrentNodeId);
                if (current != null) MarkCompleted(current);
            }

            if (_mapData == null && run != null)
                LoadMap(run);

            GameManager.Instance?.TransitionTo(GamePhase.Map);
            MapView?.RefreshAccessibility(_mapData);
        }
    }
}
