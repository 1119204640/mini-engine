# 踩坑与排错笔记

## M1：固定步长主循环（FixedTimestepLoop）

### 1. `Math.Clamp` 拦不住 `double.NaN`
- **现象 / 隐患**：直接写 `Math.Clamp(rawDeltaTime, 0, MaxFrameDeltaTime)` 时，如果异常传入 `double.NaN`，由于 IEEE 754 中 `NaN` 参与 `<`、`>` 比较结果恒为 `false`，`Math.Clamp` 会原样返回 `NaN`。
- **后果**：`Accumulator += NaN` 会把累积器永久毒化成 `NaN`，此后 `Accumulator >= FixedDeltaTime` 永远为 `false`，`OnFixedUpdate` 静默永久停摆且不抛异常。
- **解法**：进入 `Math.Clamp` 之前显式过滤 `double.IsNaN(rawDeltaTime)`（归零处理）。

### 2. `OnFixedUpdate` 回调参数严禁传 `deltaTime` 或 `Accumulator`
- **坑点**：在 `while (Accumulator >= FixedDeltaTime)` 中，如果把限幅后的变长 `deltaTime` 传给 `OnFixedUpdate`，卡顿帧会导致物理倍速暴走、高刷屏会导致物理降速；如果把扣除后的 `Accumulator` 传进去，传的其实是零头余量而非步长。
- **原则**：每次扣除一个固定时间片，回调必须严格传入常量 `FixedDeltaTime`（对应 Unity `Time.fixedDeltaTime`）；循环结束后的 `Accumulator` 余量必须保留，不能清零。
