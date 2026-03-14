# SlayClone —— 纯 AI 复刻杀戮尖塔 2

> 基于 **YooAsset** 框架 · Unity 2022.3 · 零人工代码

## 项目简介

这是一个用于验证 **AI 编程能力边界** 的实验性项目。

目标是完整复刻《杀戮尖塔 2》的核心玩法，并坚守以下铁律：

- **所有代码由 AI 生成**，开发者没有手写过任何一行代码
- **所有 Unity 组件操作由 AI 完成**，包括场景搭建、组件挂载、Inspector 参数配置，开发者不在 Unity Editor 中进行任何手动操作
- 开发者只负责提需求、看结果、提反馈

## 技术栈

| 模块 | 技术方案 |
|------|----------|
| 引擎 | Unity 2022.3.17f1c1 |
| 资源管理 | [YooAsset](https://www.yooasset.com/) |
| 游戏逻辑 | C# · FSM 状态机 · ScriptableObject 数据驱动 |
| AI 驱动 | Claude (Anthropic) · claude-sonnet-4-6 |

## 当前进度

- [x] Phase 1 · 战斗核心系统（抽牌、出牌、回合、能量、敌人 AI）
- [ ] Phase 2 · 卡牌效果扩展 & 遗物系统
- [ ] Phase 3 · 地图 & 事件系统
- [ ] Phase 4 · 完整 roguelike 循环

## 关于 YooAsset

本项目使用 [YooAsset](https://www.yooasset.com/) 作为底层资源管理框架，负责所有游戏资源的打包、加载与热更新。

