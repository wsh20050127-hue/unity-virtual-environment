# CozyCafe — 三层咖啡馆小组项目

使用 **Unity 6000.3.1f1（Unity 6.3 LTS）与 URP** 制作的三层空房。三位成员各负责一层，使用独立 Prefab 制作家具、吧台及装饰，再通过主场景整合。

![三层建筑外观](Preview/ThreeFloor_Exterior.png)

## 打开项目

1. 在 GitHub Desktop 克隆本仓库，切换至 `main` 并拉取最新提交。
2. 在 Unity Hub 选择 **Add → Add project from disk**，选中包含 `Assets`、`Packages` 和 `ProjectSettings` 的项目根目录。
3. 使用 **Unity 6000.3.1f1** 打开，等待依赖和资源导入完成。
4. 在 Project 面板双击 **`Assets/Scenes/MainScene.unity`** 查看整栋建筑。新建的 `Untitled` 场景不包含模型。

## 三人分工

| 成员 | 楼层 | 工作场景 | 楼层 Prefab |
| --- | --- | --- | --- |
| A | 一楼 | `Assets/ThreeFloorCafe/Floor1/Floor1_Work.unity` | `Assets/ThreeFloorCafe/Floor1/Floor1.prefab` |
| B | 二楼 | `Assets/ThreeFloorCafe/Floor2/Floor2_Work.unity` | `Assets/ThreeFloorCafe/Floor2/Floor2.prefab` |
| C | 三楼 | `Assets/ThreeFloorCafe/Floor3/Floor3_Work.unity` | `Assets/ThreeFloorCafe/Floor3/Floor3.prefab` |

共用楼梯、护栏、屋顶和基础材质位于 `Assets/ThreeFloorCafe/Shared`，由一名整合负责人维护。旧的 `Building_Work`、`Seating_Work`、`Counter_Work` 场景和 `Assets/Team` 为初始协作结构；本项目按上表分工。

## 制作与整合

1. 每次开工前拉取最新修改，从最新 `main` 建立自己的工作分支。
2. 打开自己的工作场景；双击对应楼层 Prefab 进入 **Prefab Mode**。
3. 在 **`Decorate_This_Floor`** 下添加本层内容，然后保存 Prefab。新增模型、贴图和材质放在自己楼层的文件夹中。
4. 如果直接在工作场景中修改 Prefab 实例，需要通过 **Overrides → Apply** 应用到自己的楼层 Prefab；仅保存工作场景不会同步到整合场景。
5. 打开 `MainScene` 检查效果。主场景引用三个独立楼层 Prefab，保存 Prefab 后会自动体现修改。
6. 提交本层文件及对应 `.meta`，推送分支后通过 Pull Request 合并。共用资产与主场景由整合负责人修改，避免多人同时编辑。

**不要再次运行 `CozyCafe → Build Three Floor Empty Rooms`。** 这是初次建模命令，会覆盖楼层 Prefab、工作场景及整合场景，包括已完成的装修。

## 建筑规格

- 每层楼板为 **8×6 米**，净高 **3 米**，层间距 **3.2 米**，墙厚 **0.2 米**。
- 三层地面世界坐标分别为 **Y=0、3.2、6.4 米**。楼层 Prefab 内部地面局部坐标均为 Y=0；不要移动或缩放楼层根对象。
- 右侧共用双跑楼梯每层 20 级，踏步宽 1.2 米、深 0.36 米、高 0.16 米。
- 一楼正门位于前方，每层右前方通往楼梯；装修时保持通道畅通。
- 当前房间内部为空，包含墙面、窗户、地板、屋顶及共用楼梯，尚未配置玩家移动或 VR 控制器。

## 预览与验证

- [外观预览](Preview/ThreeFloor_Exterior.png)
- [剖视预览](Preview/ThreeFloor_Cutaway.png)：预览时隐藏前墙、左墙及屋顶；实际模型保留这些构件。
- [结构检查结果](Preview/validation.txt)：Unity 建模时通过 353 项检查，涵盖 Prefab 引用、门洞、踏步高度及楼梯净空。未进行玩家或 VR 行走测试。
- [详细中文协作说明](THREE_FLOOR_GUIDE.md)

## 提交与作业证据

`.meta` 文件必须随资产提交；在 Unity 内移动或重命名资产。不提交 `Library`、`Temp`、`Logs`、大型录屏或账号凭据。

每位成员在自己建模时保留作业要求的过程录屏。Git 提交记录不能代替录屏。

仓库所有者可通过 GitHub **Settings → Collaborators** 邀请组员；组员接受邀请后克隆仓库。
