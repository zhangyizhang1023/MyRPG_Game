# 烬土远征 · 3D 动作 RPG

一个基于 Unity / 团结引擎开发的 3D 动作 RPG Demo，个人求职作品集项目。

本项目实现了从角色操控、寻路、战斗判定到敌人 AI、魂环特效、音频与场景切换的完整闭环，代码注重空引用防护与状态机健壮性，可直接作为 Unity 客户端岗位的面试演示素材。

---

## 演示视频

扫描下方二维码观看完整实机演示（角色寻路、锁定攻击、魂环特效、场景切换）：

<p align="center">
  <img src="demo-video-qrcode.jpg" width="240" alt="演示视频二维码" />
</p>

---

## 核心功能

- **角色操控**：鼠标左键点击地面 + `NavMeshAgent` 自动寻路；右键点击敌人锁定目标并自动接近到攻击距离
- **战斗判定**：攻击盒子（Attack Box）触发式判定，配合 `Physics.OverlapBox` 主动检测兜底；伤害结算、血条 UI、受击/死亡动画
- **敌人 AI**：巡逻 → 被攻击转入追击 → 近身攻击的状态切换；随机巡逻点选取，避免同点卡死
- **魂环系统**：击杀敌人后主角依次展示魂环（上升 → 自转下落 → 停留 → 隐藏），基于协程实现
- **音频系统**：开场 BGM、行走音效、打击音效、死亡音效分类管理
- **场景与 UI**：开始界面与游戏场景跳转、ESC 退出、始终面向摄像机的血条

---

## 技术亮点

| 技术点 | 说明 |
| --- | --- |
| NavMesh 寻路 | `NavMeshAgent` 路径规划，关闭自动转向后用 `Quaternion.Slerp` 手动平滑转身 |
| 攻击判定兜底 | 因 `CharacterController` 与 Trigger Collider 的已知碰撞问题，额外用 `Physics.OverlapBox` 主动检测，确保伤害生效 |
| 解耦动画事件 | 将攻击盒子生成逻辑从 Animation Event 迁移到代码，规避 `AttackHerroEvent` 的 "no receiver" 报错 |
| 状态防护 | `isDeath` / `hasDealtDamage` / `isShowing` 三重状态锁，避免死亡抽搐、重复扣血与协程重入 |
| 资源加载 | 音频与预制体通过 Inspector / `Resources` 挂载，打包后正常加载 |

---

## 脚本结构

| 脚本 | 职责 |
| --- | --- |
| `HeroController.cs` | 主角移动、寻路、锁定攻击、伤害与死亡处理 |
| `EnemyController.cs` | 敌人巡逻/追击/攻击状态机、伤害、死亡与魂环触发 |
| `AttackTriggerBox.cs` | 攻击盒子碰撞判定与伤害分发 |
| `HeroAnimator.cs` / `EnemyAnimator.cs` | 动画事件驱动的攻击盒子生成 |
| `huanST.cs` | 魂环上升/下落/自转/隐藏协程 |
| `HPScript.cs` | 血条数值更新与面向摄像机 |
| `BGMController.cs` | 开场 BGM 播放 |
| `HeroCamera.cs` | 摄像机跟随主角 |
| `ExitGame.cs` | 退出游戏与场景跳转 |

---

## 操作说明

- **鼠标左键**：点击地面移动
- **鼠标右键**：点击敌人锁定并攻击
- **ESC**：退出游戏

---

## 说明

`Scripts/` 目录为项目核心源码。仓库不包含打包后的可执行文件与资源文件（体积约 188MB），如需运行完整游戏请联系作者获取构建版本。
