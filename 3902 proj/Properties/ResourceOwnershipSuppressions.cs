using System.Diagnostics.CodeAnalysis;

// Game1 calls base.Dispose(disposing). MonoGame owns and releases these resources.
[assembly: SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
    Scope = "member", Target = "~F:ArmadilloGame.Game1.backgroundTexture",
    Justification = "Loaded by Content.Load; MonoGame Game.Dispose disposes ContentManager, which disposes its loaded textures.")]
[assembly: SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
    Scope = "member", Target = "~F:ArmadilloGame.Game1.titleTexture",
    Justification = "Loaded by Content.Load; MonoGame Game.Dispose disposes ContentManager, which disposes its loaded textures.")]
[assembly: SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
    Scope = "member", Target = "~F:ArmadilloGame.Game1.graphics",
    Justification = "GraphicsDeviceManager registers with Game; base.Dispose(disposing) already disposes that registered manager.")]
