using MiniEngine;

var loop = new FixedTimestepLoop();

using var window = new EngineWindow(loop);
window.Run();
