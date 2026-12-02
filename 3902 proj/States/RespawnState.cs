using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.States;

internal sealed class RespawnState : IGameState, IDisposable
{
    private const double FadeSeconds = 0.4;
    private readonly Action draw;
    private readonly Action restore;
    private readonly Action finish;
    private readonly Texture2D pixel;
    private readonly GraphicsDevice graphics;
    private double elapsed;
    private bool restored;

    public RespawnState(GraphicsDevice graphics, Action draw, Action restore, Action finish)
    {
        this.graphics = graphics;
        this.draw = draw;
        this.restore = restore;
        this.finish = finish;
        pixel = new Texture2D(graphics, 1, 1);
        pixel.SetData(new[] { Color.White });
    }

    public void Open()
    {
        elapsed = 0;
        restored = false;
    }

    public void Update(GameTime gameTime)
    {
        elapsed += gameTime.ElapsedGameTime.TotalSeconds;
        if (!restored && elapsed >= FadeSeconds)
        {
            restore();
            restored = true;
        }
        if (elapsed >= FadeSeconds * 2) finish();
    }

    public void Draw(SpriteBatch batch)
    {
        draw();
        float opacity = (float)Math.Clamp(restored ? 2 - elapsed / FadeSeconds : elapsed / FadeSeconds, 0, 1);
        batch.Begin();
        batch.Draw(pixel, graphics.Viewport.Bounds, Color.Black * opacity);
        batch.End();
    }

    public void Dispose() => pixel.Dispose();
}
