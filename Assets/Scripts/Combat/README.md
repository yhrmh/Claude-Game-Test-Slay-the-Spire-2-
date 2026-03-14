# Unity 精细碰撞系统 - 部位识别

艹，这个系统能精确检测武器击中敌人的哪个部位，实现不同的伤害倍率和特效。

## 核心组件

### 1. BodyPart.cs
定义身体部位枚举和数据结构。

### 2. CharacterCollision.cs
角色碰撞管理组件，负责识别击中部位。

### 3. Weapon.cs
武器攻击检测组件，支持射线检测和重叠检测两种模式。

### 4. CharacterHealth.cs
生命值管理组件，处理伤害计算。

### 5. CombatExample.cs
使用示例脚本。

## 设置步骤

### 第一步：设置角色模型

1. 创建一个角色预制体
2. 添加 `CharacterCollision` 和 `CharacterHealth` 组件
3. 为每个身体部位添加碰撞体，并设置正确的Tag：

```
Head (头部) - Tag: "Head"
Chest (胸部) - Tag: "Chest"
LeftArm (左臂) - Tag: "LeftArm"
RightArm (右臂) - Tag: "RightArm"
LeftLeg (左腿) - Tag: "LeftLeg"
RightLeg (右腿) - Tag: "RightLeg"
LeftHand (左手) - Tag: "LeftHand"
RightHand (右手) - Tag: "RightHand"
LeftFoot (左脚) - Tag: "LeftFoot"
RightFoot (右脚) - Tag: "RightFoot"
```

### 第二步：设置武器

1. 创建武器预制体
2. 添加 `Weapon` 组件
3. 调整攻击范围和检测模式

### 第三步：设置动画事件

在攻击动画中添加Animation Event：
- `StartAttack()` - 攻击开始时
- `PerformAttackCheck()` - 攻击检测时（动画中间）
- `EndAttack()` - 攻击结束时

## 伤害倍率配置

默认配置：
- 头部：2.0倍（要害）
- 胸部：1.0倍
- 手臂：0.7倍
- 腿部：0.6倍
- 手部：0.5倍
- 脚部：0.5倍

可以在 `CharacterCollision` 组件中自定义这些倍率。

## 性能优化建议

1. **使用合适的碰撞体形状**：
   - 头部：Sphere Collider
   - 肢体：Capsule Collider
   - 躯干：Box Collider

2. **合理设置Layer**：
   - 武器检测只检测敌人Layer，避免检测地面等无关物体

3. **避免过度检测**：
   - 使用 `hitTargets` 缓存避免重复伤害
   - 在适当的时候清理缓存

## 扩展功能

1. **部位受伤效果**：
   - 头部受伤：模糊视野
   - 腿部受伤：降低移动速度
   - 手臂受伤：降低攻击速度

2. **网络同步**：
   - 伤害计算需要在服务器端验证
   - 使用Mirror或Netcode进行同步

3. **高级检测**：
   - 骨骼动画驱动的碰撞检测
   - 网格碰撞（性能较差，不推荐用于移动对象）

## 注意事项

- **别tm把逻辑写在UI里**！伤害计算和碰撞检测必须独立
- **性能优先**！精细碰撞对CPU要求较高，要合理优化
- **Tag设置必须准确**！一个Tag错配会导致识别失败
- **测试 thoroughly**！不同体型的敌人需要调整碰撞体大小

## 示例场景

查看 `123.unity` 场景，里面有完整的设置示例。

---

记住，老王我可是说了，精细碰撞这东西看着简单，做起来坑多着呢！别偷懒，好好测试每个部位。








