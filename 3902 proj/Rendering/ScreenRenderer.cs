using System;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.Rendering;

internal sealed class ScreenRenderer : IDisposable
{
    private readonly SpriteBatch batch;
    private readonly RenderTarget2D scene;
    private readonly Rectangle windowBounds;

    public ScreenRenderer(SpriteBatch batch, Point sceneSize, Point windowSize)
    {
        this.batch = batch;
        scene = new RenderTarget2D(batch.GraphicsDevice, sceneSize.X, sceneSize.Y);
        windowBounds = new Rectangle(Point.Zero, windowSize);
    }

    public void Draw(IGameState screen, bool useVirtualResolution)
    {
        GraphicsDevice graphics = batch.GraphicsDevice;
        if (useVirtualResolution)
        {
            graphics.SetRenderTarget(scene);
            screen.Draw(batch);
            graphics.SetRenderTarget(null);
            graphics.Clear(Color.Black);
            batch.Begin(samplerState: SamplerState.PointClamp);
            batch.Draw(scene, windowBounds, Color.White);
            batch.End();
            return;
        }

        graphics.SetRenderTarget(null);
        graphics.Clear(Color.Black);
        screen.Draw(batch);
    }

    public void Dispose() => scene.Dispose();
}
