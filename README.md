# CozyCafe — 三层咖啡馆小组项目

使用 **Unity 6000.3.1f1（Unity 6.3 LTS）与 URP** 制作的三层咖啡馆。此分支在三楼服务版本上加入了二楼用餐区。各层使用独立 Prefab，通过主场景整合。

![三层建筑外观](Preview/ThreeFloor_Exterior.png)

## 打开项目

1. 在 GitHub Desktop 克隆本仓库，切换至 `codex/floor2-dining-service` 并拉取最新提交。
2. 在 Unity Hub 选择 **Add → Add project from disk**，选中包含 `Assets`、`Packages` 和 `ProjectSettings` 的项目根目录。
3. 使用 **Unity 6000.3.1f1** 打开，等待依赖和资源导入完成。
4. 在 Project 面板双击 **`Assets/Scenes/MainScene.unity`** 查看整栋建筑。新建的 `Untitled` 场景不包含模型。

## 二楼用餐区试玩

![二楼卡座、四人桌和取餐柜台的 Unity 剖视图](Preview/Floor2_Dining.png)

打开 `Assets/ThreeFloorCafe/Floor2/Floor2_Work.unity` 并点击 Play 可直接从二楼开始。在主场景中，玩家从三楼出发，沿共用楼梯下到二楼。桌椅、卡座和吊灯来自 [Cafe Loft 二楼工程](https://github.com/wsh20050127-hue/cafe-loft-second-floor)。

### 三关限时服务

| 关卡 | 时间 | 任务 |
| --- | --- | --- |
| 1 · Morning service | 60 秒 | 服务 201 桌，熟悉从接单到收台的流程 |
| 2 · Lunch for two | 80 秒 | 服务 201、202 桌，练习一次取两杯并切换订单 |
| 3 · Afternoon rush | 90 秒 | 先服务 201、202 桌。送达第一杯时，203 桌会追加订单 |

用 WASD 移动，按住鼠标右键转动视角。每关从**接到首单**开始倒计时，离开二楼会暂停计时和顾客用餐进度。顶部显示剩余时间和已清理桌数，最后 10 秒变红。

1. 走到举手的顾客旁按 **E** 接单，到右侧 PICK UP 柜台按 **E** 领取所有已点饮品。
2. 按 **F** 切换托盘上的饮品，在对应桌旁按 **E** 送达。把一杯饮料送给托盘上另一单的顾客会扣 5 秒，饮品保留。
3. 顾客用餐 6 秒后，空出托盘，在桌边按 **E** 收杯。每次收一桌，回到柜台按 **E** 归还才计入进度。
4. 全部归还后按 **E** 进入下一关。超时后按 **E** 重试本关，前面关卡的星数保留。第三关结束后按 **E** 开启新一轮，星数清零。

每关完成获得 1 星，全程没有送错再加 1 星。没有送错且至少剩余三分之一时间可拿满 3 星，三关共 9 星。成绩仅在本轮保留。

启用 XR 时，二楼服务操作对应手柄扳机和握把键。整栋楼的头显移动和设备打包仍需要小组配置并实测。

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
- 二楼用餐区和三楼服务区共用楼梯。下方建筑预览展示的是装修前的结构。

## 预览与验证

- [外观预览](Preview/ThreeFloor_Exterior.png)
- [剖视预览](Preview/ThreeFloor_Cutaway.png)：预览时隐藏前墙、左墙及屋顶；实际模型保留这些构件。
- [结构检查结果](Preview/validation.txt)：Unity 建模时通过 353 项检查，涵盖 Prefab 引用、门洞、踏步高度及楼梯净空。未进行玩家或 VR 行走测试。
- [详细中文协作说明](THREE_FLOOR_GUIDE.md)

## 提交与作业证据

`.meta` 文件必须随资产提交；在 Unity 内移动或重命名资产。不提交 `Library`、`Temp`、`Logs`、大型录屏或账号凭据。

每位成员在自己建模时保留作业要求的过程录屏。Git 提交记录不能代替录屏。

仓库所有者可通过 GitHub **Settings → Collaborators** 邀请组员；组员接受邀请后克隆仓库。
