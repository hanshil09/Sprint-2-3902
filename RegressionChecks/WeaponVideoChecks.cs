using System.Reflection;
using ArmadilloGame.Core;
using ArmadilloGame.Factories;
using ArmadilloGame.Sprites;
using ArmadilloGame.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

internal sealed class WeaponVideoChecks : Game
{
    private SpriteBatch batch;
    private WeaponUnlockPopup popup;
    private RenderTarget2D target;
    private bool finished;

    public WeaponVideoChecks()
    {
        _ = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 960,
            PreferredBackBufferHeight = 540
        };
        Content.RootDirectory = Path.Combine(AppContext.BaseDirectory, "Content");
    }
    protected override void LoadContent()
    {
        batch = new SpriteBatch(GraphicsDevice);
        target = new RenderTarget2D(GraphicsDevice, 960, 540);
        SpriteAtlas.LoadAllTextures(Content);
        ProjectileSpriteFactory.Instance.LoadAllTextures(Content);
        ItemSpriteFactory.Instance.LoadAllTextures(Content);
        popup = new WeaponUnlockPopup(GraphicsDevice, Content.Load<SpriteFont>("Fonts/Controls-Large"), Content);
    }
    protected override void Draw(GameTime time)
    {
        if (finished)
        {
            return;
        }
        foreach (WeaponKind kind in new[] { WeaponKind.Pistol, WeaponKind.Shotgun, WeaponKind.Molotov })
        {
            popup.Reset();
            popup.Show(kind);
            var frames = (Texture2D[])typeof(WeaponUnlockPopup).GetField("animationFrames",
                BindingFlags.NonPublic | BindingFlags.Instance).GetValue(popup);
            if (frames.Length < 50)
            {
                throw new InvalidOperationException("Missing video frames: " + kind);
            }
            GraphicsDevice.SetRenderTarget(target);
            GraphicsDevice.Clear(Color.CornflowerBlue);
            batch.Begin();
            popup.Draw(batch, new Rectangle(0, 0, 960, 540));
            batch.End();
            GraphicsDevice.SetRenderTarget(null);
            string path = Path.Combine(Path.GetTempPath(), "weapon-unlock-" + kind + ".png");
            using var stream = File.Create(path);
            target.SaveAsPng(stream, 960, 540);
            Console.WriteLine($"PASS: {kind} video loads and renders {frames.Length} compiled frames");
        }
        popup.Reset();
        finished = true;
        Console.WriteLine("Weapon video rendering checks passed.");
        Exit();
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            popup?.Dispose();
            target?.Dispose();
            batch?.Dispose();
        }
        base.Dispose(disposing);
    }
}
