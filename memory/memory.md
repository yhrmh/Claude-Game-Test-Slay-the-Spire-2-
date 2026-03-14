# SlayClone 项目记忆文档

> 每次开发完毕后更新此文件，记录进度和踩过的坑，防止重蹈覆辙。

---

## 项目基础信息

- **引擎**：Unity 2022.3.17f1c1
- **资源管理**：YooAsset
- **场景文件**：`Assets/slay.unity`（唯一场景，Layer 切换方式控制显示）
- **脚本路径**：`Assets/Scripts/SlayClone/`
- **资源路径**：`Assets/Resources/`（Cards/, Enemies/, Relics/, Events/, Prefabs/）

---

## 架构概览

### 核心层级切换（GamePhase）
`GameManager.TransitionTo(phase)` 控制各 Layer 的 `SetActive`：

| Phase | Layer |
|---|---|
| MainMenu | MainMenuLayer |
| Map | MapLayer |
| Battle | BattleLayer |
| Reward | RewardLayer |
| Shop | ShopLayer |
| RestSite | RestSiteLayer |
| Event | EventLayer |
| Victory | VictoryLayer |
| GameOver | GameOverLayer |

HUDLayer 在 Battle 和 Map 时同时显示。

### 关键单例
- `GameManager` — 顶层状态机，DontDestroyOnLoad
- `SaveManager` — 存档读写（`persistentDataPath/save.json`）
- `BattleInitializer` — 战斗上下文准备，`[DefaultExecutionOrder(-100)]`
- `MapManager` — 地图生成与节点路由
- `ShopManager` / `RestManager` / `EventManager` / `MainMenuManager`
- `VictoryManager` / `GameOverManager`
- `RelicManager` — 遗物管理（挂在 GameManager 上）

### 战斗初始化顺序（严格遵守，否则抽牌 Bug 复发）
1. `BattleInitializer.Start()` → 只执行 `PrepareContext()`，**不启动 FSM**
2. `BattleSceneSetup.Start()` → `Invoke(nameof(Init), 0f)`
3. `BattleSceneSetup.Init()` 内执行顺序：
   - `HandCardView.Init(_ctx.Deck)` ← **必须最先订阅事件**
   - `PlayerHUD/EnergyView/DeckStatus Setup()`
   - `SpawnEnemyViews()` / `BindGlobalHUD()`
   - `BattleInitializer.Instance.LaunchFSM()` ← **必须最后启动**

---

## 已完成功能清单

### Phase 1 - 战斗核心
- [x] 战斗 FSM（PlayerTurn / CardResolve / EnemyTurn / BattleEnd）
- [x] 手牌系统（抽牌/打牌/弃牌/洗牌）
- [x] 卡牌效果（Attack/Defend/Draw/Heal/ApplyBuff 等）
- [x] 敌人 AI（意图系统 + 行动执行）
- [x] Buff 系统：Poison / Burn / Thorns / Ritual / Vulnerable / Weak / Frail
- [x] `TakeDamageFromAttack()` 区分攻击伤害（触发 Thorns 反弹）vs Tick 伤害
- [x] 敌人意图类型：Attack / Defend / Buff / Debuff / AttackDebuff / AttackBuff

### Phase 2 - 地图与流程
- [x] 随机地图生成（节点类型：Battle/Elite/Boss/Shop/Rest/Event）
- [x] 地图 UI 渲染（ScreenSpaceOverlay + IPointerClickHandler）
- [x] Boss 节点判断 → 触发 Victory 而非 Reward

### Phase 3 - 界面系统
- [x] 主菜单（继续冒险 / 新游戏 / 手动保存 / 退出 + 确认面板）
- [x] 战斗奖励界面（金币 + 选牌）
- [x] 商店界面（出售卡牌 + 出售遗物 + 消除卡牌服务）
- [x] 休息点界面（回复 HP + 升级卡牌）
- [x] 随机事件界面（读取 EventData ScriptableObject，多选项）
- [x] 胜利界面（显示跑局统计，重新开始）
- [x] 失败界面（显示跑局统计，重新开始）

### Phase 4 - 遗物系统
- [x] RelicData ScriptableObject（RelicId / RelicName / Description / Rarity / 效果字段）
- [x] RelicManager（AddRelic / HasRelic / LoadFromIds）
- [x] 遗物 HUD（战斗中右侧显示已持有遗物）
- [x] 商店出售遗物（Common=150 / Uncommon=250 / Rare=400 / Boss=500）

---

## Editor 工具菜单（MenuItem）

| 菜单项 | 作用 |
|---|---|
| SlayClone/设置主菜单界面 | 构建 MainMenuLayer + MainMenuManager |
| SlayClone/设置商店界面 | 构建 ShopLayer + ShopManager（含遗物区+消除服务）|
| SlayClone/设置休息点界面 | 构建 RestSiteLayer + RestManager |
| SlayClone/设置随机事件界面 | 构建 EventLayer + EventManager |
| SlayClone/设置胜利与失败界面 | 构建 VictoryLayer + GameOverLayer |
| SlayClone/修复 slay 场景布局 | 修复布局问题（BattleSceneFixer）|
| SlayClone/清除存档（调试用） | 删除 save.json |

---

## 踩过的坑（必须牢记）

### 坑 1：Editor 脚本中 RectTransform 顺序问题 ⚠️
**现象**：`MissingComponentException: There is no 'RectTransform' attached to "xxx"`

**原因**：在 Editor 脚本中 `new GameObject()` 不会自动挂 RectTransform。必须**先 AddComponent 再 SetParent**。

**错误写法**：
```csharp
var go = new GameObject("Name");
go.transform.SetParent(parent.transform, false); // ← 此时没有 RectTransform！
go.AddComponent<RectTransform>();
```

**正确写法**：
```csharp
var go = new GameObject("Name");
go.AddComponent<RectTransform>();               // ← 必须先加
go.transform.SetParent(parent.transform, false);
```

**受影响的文件**：所有 Editor 设置脚本（EndScreenSetup, EventSceneSetup, ShopSceneSetup 等）

---

### 坑 2：MapNodeView 的 Canvas 干扰点击检测 ⚠️
**现象**：地图节点无法点击

**原因**：MapNodeView prefab 上挂了 Canvas（WorldSpace 模式），嵌套在 ScreenSpaceOverlay Canvas 下会破坏 Raycast。

**解决**：MapNodeView prefab 不加 Canvas 和 GraphicRaycaster，必须显式 `AddComponent<RectTransform>()`（Canvas 之前是隐式提供的）。

在 `MapView.cs` 运行时销毁残留 Canvas：
```csharp
var nodeCanvas = go.GetComponent<Canvas>();
if (nodeCanvas != null) {
    var gr = go.GetComponent<GraphicRaycaster>();
    if (gr != null) Destroy(gr);
    Destroy(nodeCanvas);
}
```

---

### 坑 3：SaveData 中 CurrentNodeId 失效导致所有节点变暗 ⚠️
**现象**：进地图所有节点都是暗的，无法点击

**原因**：旧存档的 `CurrentNodeId` 指向的节点在重新生成的地图中不存在，`IsAccessible` 对所有节点返回 false。

**解决**：`MapManager.LoadMap()` 加校验，找不到对应节点就重置为 null：
```csharp
if (!string.IsNullOrEmpty(run.CurrentNodeId) &&
    _mapData.Nodes.Find(n => n.Id == run.CurrentNodeId) != null)
    _mapData.CurrentNodeId = run.CurrentNodeId;
else
    _mapData.CurrentNodeId = null;
```

---

### 坑 4：BattleSceneSetup 在非战斗阶段误触发 ⚠️
**现象**：进游戏默认打开战斗界面

**原因**：`BattleSceneSetup.OnEnable()` 在 BattleLayer 激活时触发，但进主菜单时 BattleLayer 的 `AutoStartRun` 还是 true。

**解决**：`BattleSceneSetup.Init()` 加阶段守卫：
```csharp
if (GameManager.Instance != null && GameManager.Instance.CurrentPhase != GamePhase.Battle)
    return;
```
同时 Inspector 中 `GameManager.AutoStartRun` 改为 false。

---

### 坑 5：Thorns 不能修改 TakeDamage 签名 ⚠️
**现象**：攻击和 Tick 伤害都触发 Thorns 反弹

**解决**：增加 `TakeDamageFromAttack()` 重载，只有攻击来源才走这个方法，返回 Thorns 数值反弹给攻击者；Poison/Burn Tick 伤害继续用 `TakeDamage()`。

---

### 坑 6：CS0201 — 表达式不能作为语句使用
**错误**：`go.GetComponent<Image>() ?? go.AddComponent<Image>();`

**原因**：`??` 运算符结果不能单独作为语句。

**正确写法**：
```csharp
if (go.GetComponent<Image>() == null) go.AddComponent<Image>();
```

---

## 关键文件路径速查

```
Assets/Scripts/SlayClone/
├── GameManager.cs              # 顶层状态，TransitionTo()
├── CharacterStats.cs           # HP/Buff 管理，TakeDamageFromAttack()
├── Enums.cs                    # 所有枚举（CardType/Rarity/BuffId/EventEffectType...）
├── Battle/
│   ├── BattleInitializer.cs    # [DefaultExecutionOrder(-100)]，PrepareContext + LaunchFSM
│   ├── BattleContext.cs        # 战斗数据容器，IsBoss 字段
│   ├── EnemyStats.cs           # 敌人属性 + 意图执行
│   └── States/                 # FSM 各状态实现
├── Card/
│   ├── CardData.cs             # ScriptableObject
│   ├── CardDatabase.cs         # 所有卡牌索引
│   └── CardEffects.cs          # 卡牌效果执行（DealDamage 用 TakeDamageFromAttack）
├── Data/
│   ├── SaveManager.cs          # 存档读写
│   ├── EventData.cs            # 随机事件 ScriptableObject
│   └── MapData.cs              # 地图节点数据
├── Relic/
│   ├── RelicData.cs            # ScriptableObject
│   └── RelicManager.cs         # 遗物集合管理
└── UI/
    ├── BattleSceneSetup.cs     # 战斗场景初始化（含阶段守卫）
    ├── HandCardView.cs         # 手牌弧形布局
    ├── MapManager.cs           # 地图加载与节点路由
    ├── ShopManager.cs          # 商店（卡牌+遗物+消除服务）
    ├── RestManager.cs          # 休息点（回血+升级卡牌）
    ├── EventManager.cs         # 随机事件展示
    ├── MainMenuManager.cs      # 主菜单
    ├── VictoryManager.cs       # 胜利界面
    └── GameOverManager.cs      # 失败界面

Assets/Scripts/SlayClone/Editor/
├── BattleSceneFixer.cs         # 战斗布局修复工具
├── EndScreenSetup.cs           # 胜利/失败界面构建
├── EventSceneSetup.cs          # 随机事件界面构建
├── MainMenuSetup.cs            # 主菜单界面构建
├── MapSceneSetup.cs            # 地图界面构建
├── RestSceneSetup.cs           # 休息点界面构建
├── ShopSceneSetup.cs           # 商店界面构建（含遗物区+消除面板）
└── SlayEditorUtils.cs          # 公共工具（ApplyFont 等）

Assets/Resources/
├── Cards/                      # CardData .asset 文件
├── CardDatabase.asset          # 所有卡牌索引
├── Enemies/                    # EnemyData .asset 文件
├── Relics/                     # RelicData .asset 文件
├── Events/                     # EventData .asset 文件
└── Prefabs/
    ├── CardView.prefab
    ├── EnemyView.prefab
    └── EventChoiceButton.prefab
```

---

## 图片资源系统（2026-03-14 新增）

### 资源目录结构
- 卡牌立绘：`images/packed/card_portraits/ironclad/` — 87 个铁甲战士卡牌图
- 怪物图片：`images/monsters/` — battle_friend_v1/v2/v3, mad_crab, skulkling_colomy 等
- 角色选择：`images/packed/character_select/` — char_select_ironclad.png 等

### 卡牌 ID → 图片映射（SpriteAssignerSetup.cs）
完整映射见 `Editor/SpriteAssignerSetup.cs` 的 CardSpriteMap。
无同名图时用同类型 fallback（如 cleave→thunderclap, flex→limit_break）。

### 敌人 Portrait 字段
- `EnemyData.cs`：新增 `public Sprite Portrait`
- `EnemyStats.cs`：新增 `public Sprite Portrait`，CreateInstance() 时传递
- `EnemyView.Setup()`：收到 stats 后 `_bodyImg.sprite = stats.Portrait`
- 分配工具：`SlayClone/分配图片资源`

### 铁甲战士立绘
- `PlayerCharacterView.Setup()` 自动 `Resources.Load<Sprite>("images/packed/character_select/char_select_ironclad")`

### 操作流程（首次配置）
1. Unity 菜单 `SlayClone/批量设置图片为 Sprite 类型`（把所有 PNG 改为 Sprite 导入模式）
2. Unity 菜单 `SlayClone/分配图片资源`（把 Sprite 赋给 CardData.Artwork 和 EnemyData.Portrait）
3. 之后每次创建新卡/敌人，在 Inspector 手动拖拽或再次运行步骤2

### 坑记录
- `.png.import` 是 Godot 的导入文件，混入 Unity 工程需要删除（已清理 3172 个）
- Unity 图片必须先改成 Sprite TextureType 才能被 AssetDatabase.LoadAssetAtPath 当 Sprite 加载
- Resources.Load<Sprite>("path") 的路径无扩展名，从 Assets/Resources/ 起算

## 待开发内容（优先级参考）

- [ ] 卡牌升级版本数据创建（UpgradedVersion 字段有了，升级 CardData asset 没建）
- [ ] 更多遗物效果触发逻辑（RelicManager 事件钩子）
- [ ] 角色选择界面（目前写死 ironclad）
- [ ] 音效 / 动画打磨
- [ ] 关卡数据平衡调整
