Unity 虚拟环境小组作业

当前状态
CozyCafe 咖啡店项目，使用 Unity 6000.3.1f1 和 URP。
已添加三层咖啡馆空房、共用楼梯及独立楼层 Prefab。新的三人分工和操作方法见 THREE_FLOOR_GUIDE.md；以下为最初的分工记录，新方案以该文档为准。

三人分工
A：Assets/Scenes/Building_Work.unity；资产放 Assets/Team/A_Building。
B：Assets/Scenes/Seating_Work.unity；资产放 Assets/Team/B_Seating。
C：Assets/Scenes/Counter_Work.unity；资产放 Assets/Team/C_Counter。
Assets/Scenes/MainScene.unity 由指定成员负责整合。
每人完成模型后保存为 Prefab，供整合场景引用。
场景单位按 1 Unity unit = 1 米，建筑目标尺寸为宽 8 米、深 6 米、高 3 米。

创建项目
1. 全组安装 Unity 6000.3.1f1。
2. 克隆仓库，在 Unity Hub 选择 Add / Add project from disk，选择仓库根目录。
3. 首次打开时等待包下载和资源导入。
4. 打开自己负责的工作场景开始制作，开始前先录屏。

日常协作
1. 开始前先获取并拉取最新修改。
2. 每人制作自己负责的模型、Prefab 或测试场景。
3. 保存后检查改动，提交并上传；提交信息写清楚完成的内容。
4. 由指定成员负责整合主场景，避免多人同时修改同一场景或 Prefab。
5. .meta 文件必须随资产一起提交；在 Unity 内移动或重命名资产。
6. 不提交 Library、Temp 等生成目录。
7. 不提交密码、令牌等敏感信息。

作业证据
每位成员在建模时保留录屏。版本记录不能替代老师要求的制作过程视频。
大型录屏和构建文件另行保存，不直接提交到本仓库。

添加组员
仓库所有者在 GitHub 仓库 Settings > Collaborators 中邀请组员。
组员接受邀请后，使用 GitHub Desktop 克隆仓库。
