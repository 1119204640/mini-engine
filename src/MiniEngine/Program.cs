using System.Diagnostics;
using MiniEngine;

var loop = new FixedTimestepLoop();

// M1 心跳验证日志（纯调试胶水：使用真实墙钟 Stopwatch 按每秒统计一次）
var wallClock = Stopwatch.StartNew();
int fixedCountInSecond = 0;
int updateCountInSecond = 0;
int fixedCountThisFrame = 0;
int maxFixedPerFrame = 0;
double lastFixedDt = 0;

loop.OnFixedUpdate = fixedDt =>
{
    fixedCountInSecond++;
    fixedCountThisFrame++;
    lastFixedDt = fixedDt;
};

loop.OnUpdate = _ =>
{
    updateCountInSecond++;

    if (fixedCountThisFrame > maxFixedPerFrame)
    {
        maxFixedPerFrame = fixedCountThisFrame;
    }

    fixedCountThisFrame = 0;

    if (wallClock.Elapsed.TotalSeconds >= 1.0)
    {
        Console.WriteLine(
            $"[Heartbeat] FixedUpdate: {fixedCountInSecond,2}/s | " +
            $"Update(FPS): {updateCountInSecond,4}/s | " +
            $"MaxFixed/Frame: {maxFixedPerFrame,2} | " +
            $"FixedDt: {lastFixedDt:F5}s");

        fixedCountInSecond = 0;
        updateCountInSecond = 0;
        maxFixedPerFrame = 0;
        wallClock.Restart();
    }
};

using var window = new EngineWindow(loop);
window.Run();
