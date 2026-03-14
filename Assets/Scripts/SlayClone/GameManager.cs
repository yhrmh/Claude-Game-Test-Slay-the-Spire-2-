using UnityEngine;
using SlayClone.Relic;

namespace SlayClone
{
    // 游戏顶层状态，决定当前显示哪个 Layer
    public enum GamePhase
    {
        MainMenu,
        Map,        // 地图选路
        Battle,     // 战斗
        Reward,     // 战斗奖励（选牌/金币）
        Shop,       // 商店
        RestSite,   // 休息点
        Event,      // 随机事件
        GameOver,
        Victory
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Layer References")]
        public GameObject MainMenuLayer;
        public GameObject MapLayer;
        public GameObject BattleLayer;
        public GameObject RewardLayer;
        public GameObject ShopLayer;
        public GameObject RestSiteLayer;
        public GameObject EventLayer;
        public GameObject HUDLayer;
        public GameObject VictoryLayer;
        public GameObject GameOverLayer;

        [Header("测试模式（关闭后从主菜单启动）")]
        public bool AutoStartRun = false;

        public GamePhase CurrentPhase { get; private set; } = GamePhase.MainMenu;
        public RelicManager RelicManager { get; private set; }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            RelicManager = new RelicManager();
        }

        private void Start()
        {
            var save = Data.SaveManager.Instance;

            // 测试模式：直接跳地图，跳过主菜单
            if (AutoStartRun)
            {
                if (save.Current.HasActiveRun)
                {
                    RelicManager.LoadFromIds(save.Current.ActiveRun.RelicIds);
                    TransitionTo(GamePhase.Map);
                    UI.MapManager.Instance?.LoadMap(save.Current.ActiveRun);
                }
                else
                {
                    save.StartNewRun("ironclad", 80, UnityEngine.Random.Range(1, 99999));
                    TransitionTo(GamePhase.Map);
                    UI.MapManager.Instance?.LoadMap(save.Current.ActiveRun);
                }
                return;
            }

            // 正式流程：始终先进主菜单
            TransitionTo(GamePhase.MainMenu);
        }

        public void TransitionTo(GamePhase phase)
        {
            CurrentPhase = phase;
            SetLayerVisible(MainMenuLayer,  phase == GamePhase.MainMenu);
            SetLayerVisible(MapLayer,       phase == GamePhase.Map);
            SetLayerVisible(BattleLayer,    phase == GamePhase.Battle);
            SetLayerVisible(RewardLayer,    phase == GamePhase.Reward);
            SetLayerVisible(ShopLayer,      phase == GamePhase.Shop);
            SetLayerVisible(RestSiteLayer,  phase == GamePhase.RestSite);
            SetLayerVisible(EventLayer,     phase == GamePhase.Event);
            SetLayerVisible(VictoryLayer,   phase == GamePhase.Victory);
            SetLayerVisible(GameOverLayer,  phase == GamePhase.GameOver);
            SetLayerVisible(HUDLayer,       phase is GamePhase.Battle or GamePhase.Map);
        }

        private static void SetLayerVisible(GameObject layer, bool visible)
        {
            if (layer != null) layer.SetActive(visible);
        }

        // 结束当前局并开启新局（胜利/失败界面的"重新开始"按钮调用）
        public void RestartRun()
        {
            var save = Data.SaveManager.Instance;
            save.EndRun(false);
            save.StartNewRun("ironclad", 80, UnityEngine.Random.Range(1, 99999));
            RelicManager = new Relic.RelicManager();
            RelicManager.LoadFromIds(save.Current.ActiveRun.RelicIds);
            TransitionTo(GamePhase.Map);
            UI.MapManager.Instance?.LoadMap(save.Current.ActiveRun);
        }
    }
}
