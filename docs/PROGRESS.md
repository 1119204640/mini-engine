# MiniEngine 开发进度与路线图

## 当前状态快照

- **当前里程碑**：M1 —— 黑窗与心跳
- **技术栈与 SDK**：C# + `.NET 8.0`（`net8.0`）+ Silk.NET（`Silk.NET.Windowing`、`Silk.NET.OpenGL`、`Silk.NET.Input`）+ OpenGL 3.3 Core Profile
- **目标平台**：Windows 与 macOS（含 Apple Silicon）双端 Git 接力开发
- **运行状态**：`FixedTimestepLoop.cs` 核心逻辑已手写完成并通过架构复盘，[Program.cs](src/MiniEngine/Program.cs) 已接入每秒心跳统计日志，`dotnet build src/MiniEngine` 编译通过（0 Error / 0 Warning）；待运行实测验证
- **未解决卡点**：无
- **下次上机第一步**：在 macOS 上 `git pull` 后运行 `dotnet run --project src/MiniEngine`，验证 OpenGL 3.3 Core 窗口与 Retina 视口正常，完成 VSync 开关变频与断点熔断（`MaxFixed/Frame` 锁在 15~16）两组心跳实测，确认通过后正式结项 M1 并开启 M2

---

## 里程碑路线图（M1–M5）

- [ ] **M1：黑窗与心跳**
  - [x] 跨平台仓库配置与 `.NET 8.0` 控制台工程搭建
  - [x] OpenGL 3.3 Core + ForwardCompatible 窗口与输入胶水代码（含 `FramebufferSize` 视口适配）
  - [ ] 手写固定步长主循环（Fixed Timestep / Accumulator）与 `deltaTime` 限幅（代码已完成并复盘通过，待运行实测验收）
- [ ] **M2：第一个可控图形**
  - [ ] VBO / VAO / EBO 顶点数据上传与绘制
  - [ ] 最简 Shader 编译与错误日志系统
  - [ ] Uniform 位移绑定与键盘实时控制
- [ ] **M3：空间与光影**
  - [ ] MVP 矩阵变换管线
  - [ ] 自由相机（Free Camera）控制
  - [ ] 3D 立方体与 Blinn-Phong 基础光照
- [ ] **M4：极简组件化**
  - [ ] Scene / Entity / Component 核心抽象
  - [ ] Transform 父子层级矩阵级联
  - [ ] 组件生命周期调度（Start / FixedUpdate / Update / Render）
- [ ] **M5：最小可玩闭环**
  - [ ] AABB 碰撞检测
  - [ ] 打砖块或躲避方块可玩原型
