namespace MiniEngine;

/// <summary>
/// 固定步长主循环（核心模块骨架）。
/// 负责将外部窗口回调传入的变长帧间隔 rawDeltaTime 转换为稳定频率的固定步长更新。
/// </summary>
public sealed class FixedTimestepLoop
{
    /// <summary>
    /// 目标固定逻辑步长（秒），默认 60 Hz（1 / 60 秒）。
    /// </summary>
    public const double FixedDeltaTime = 1.0 / 60.0;

    /// <summary>
    /// 单帧允许消费的最大 deltaTime 上限（秒），用于防止卡顿或断点调试恢复后触发“死亡螺旋”。
    /// </summary>
    public const double MaxFrameDeltaTime = 0.25;
    
    /// <summary>
    /// 当前尚未被固定步长消费的累积时间（秒）。
    /// </summary>
    public double Accumulator { get; private set; }

    /// <summary>
    /// 固定步长更新回调，参数为固定步长 FixedDeltaTime（秒）。
    /// </summary>
    public Action<double>? OnFixedUpdate { get; set; }

    /// <summary>
    /// 变长帧更新回调，每渲染帧调用一次，参数为限幅后的帧间隔（秒）。
    /// </summary>
    public Action<double>? OnUpdate { get; set; }

    /// <summary>
    /// 由窗口每帧更新事件驱动的主循环推进入口。
    /// </summary>
    /// <param name="rawDeltaTime">窗口框架上报的上一帧耗时（秒）。</param>
    public void Tick(double rawDeltaTime)
    {
        //  [M1-1] 处理异常帧间隔：
        //   思考：如果窗口被拖动、系统休眠或你在 IDE 中打断点停了 10 秒，rawDeltaTime 会变成多大？
        //   如果 rawDeltaTime 出现负数、0 或超过 MaxFrameDeltaTime，应该如何做安全限幅（Clamp）？
        rawDeltaTime = double.IsNaN(rawDeltaTime)? 0 : rawDeltaTime;
        double deltaTime = Math.Clamp(rawDeltaTime, 0, MaxFrameDeltaTime);
        
        //  [M1-2] 时间累积：
        //   将限幅后的帧间隔累加到 Accumulator 中。
        Accumulator += deltaTime;

        //  [M1-3] 消费固定步长：
        //   当 Accumulator 满足一个完整 FixedDeltaTime 时，循环扣除步长并触发 OnFixedUpdate?.Invoke(FixedDeltaTime)。
        //   思考：这里为什么要用 while 而不是 if？每帧可能执行 0 次、1 次还是多次？
        while (Accumulator >= FixedDeltaTime)
        {
            Accumulator -= FixedDeltaTime;
            OnFixedUpdate?.Invoke(FixedDeltaTime);
        }

        //  [M1-4] 每帧常规更新：
        //   触发 OnUpdate?.Invoke(...)，思考这里应该传 rawDeltaTime 还是限幅后的 deltaTime？
        //   进阶思考：循环结束后 Accumulator 里剩下的“零头时间”代表什么？它和渲染插值（Interpolation）有什么关系？
        OnUpdate?.Invoke(deltaTime);
    }
}
