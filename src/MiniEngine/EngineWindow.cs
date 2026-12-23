using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace MiniEngine;

/// <summary>
/// 跨平台窗口与 OpenGL 3.3 Core 上下文胶水层（Windows / macOS 双端通用）。
/// </summary>
public sealed class EngineWindow : IDisposable
{
    private readonly IWindow _window;
    private readonly FixedTimestepLoop _loop;

    private GL? _gl;
    private IInputContext? _input;
    private bool _disposed;

    public EngineWindow(FixedTimestepLoop loop)
    {
        _loop = loop;

        var options = WindowOptions.Default;
        options.Title = "MiniEngine";
        options.Size = new Vector2D<int>(800, 600);

        // 默认开启 VSync（垂直同步），减少空转功耗并防止画面撕裂。
        // 后续验证固定步长主循环在不同帧率下的表现时，可临时改为 false 观察高帧率行为。
        options.VSync = true;

        // 显式锁定 OpenGL 3.3 Core Profile + ForwardCompatible，
        // 防止 macOS 自动回退到兼容模式的 OpenGL 2.1。
        options.API = new GraphicsAPI(
            ContextAPI.OpenGL,
            ContextProfile.Core,
            ContextFlags.ForwardCompatible,
            new APIVersion(3, 3));

        _window = Window.Create(options);
        _window.Load += OnLoad;
        _window.Update += OnUpdate;
        _window.Render += OnRender;
        _window.FramebufferResize += OnFramebufferResize;
        _window.Closing += OnClosing;
    }

    public void Run()
    {
        _window.Run();
    }

    private void OnLoad()
    {
        _gl = _window.CreateOpenGL();

        string version = _gl.GetStringS(StringName.Version);
        string renderer = _gl.GetStringS(StringName.Renderer);
        Console.WriteLine($"[MiniEngine] OpenGL Version : {version}");
        Console.WriteLine($"[MiniEngine] OpenGL Renderer: {renderer}");

        // 跨平台高 DPI 约束：视口统一使用 FramebufferSize（物理像素），
        // 禁止使用逻辑窗口尺寸 Size，确保 macOS Retina 屏渲染区域完整。
        ApplyViewport(_window.FramebufferSize);

        _input = _window.CreateInput();
        foreach (IKeyboard keyboard in _input.Keyboards)
        {
            keyboard.KeyDown += OnKeyDown;
        }
    }

    private void OnUpdate(double deltaTime)
    {
        // 预留的固定步长主循环接入点（当前 Tick 为 TODO 骨架，不会阻塞窗口运行）
        _loop.Tick(deltaTime);
    }

    private void OnRender(double deltaTime)
    {
        if (_gl is null)
        {
            return;
        }

        // 使用深灰蓝色清屏，避免与渲染异常或程序卡死导致的纯黑画面混淆
        _gl.ClearColor(0.12f, 0.16f, 0.22f, 1.0f);
        _gl.Clear(ClearBufferMask.ColorBufferBit);
    }

    private void OnFramebufferResize(Vector2D<int> newFramebufferSize)
    {
        ApplyViewport(newFramebufferSize);
    }

    private void OnKeyDown(IKeyboard keyboard, Key key, int keyCode)
    {
        if (key == Key.Escape)
        {
            _window.Close();
        }
    }

    private void OnClosing()
    {
        if (_input is not null)
        {
            foreach (IKeyboard keyboard in _input.Keyboards)
            {
                keyboard.KeyDown -= OnKeyDown;
            }

            _input.Dispose();
            _input = null;
        }

        _gl?.Dispose();
        _gl = null;
    }

    private void ApplyViewport(Vector2D<int> framebufferSize)
    {
        if (_gl is null || framebufferSize.X <= 0 || framebufferSize.Y <= 0)
        {
            return;
        }

        _gl.Viewport(0, 0, (uint)framebufferSize.X, (uint)framebufferSize.Y);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _window.Load -= OnLoad;
        _window.Update -= OnUpdate;
        _window.Render -= OnRender;
        _window.FramebufferResize -= OnFramebufferResize;
        _window.Closing -= OnClosing;

        _input?.Dispose();
        _gl?.Dispose();
        _window.Dispose();
        _disposed = true;
    }
}
