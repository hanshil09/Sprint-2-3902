using System;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.Rendering;

// Renders the live room for gameplay, selfies, and cutscenes.
internal sealed class RoomSceneRenderer : IDisposable
{
    private readonly SpriteBatch batch;
    private readonly Rectangle screenBounds;
    private readonly BackgroundRenderer background;
    private readonly CloudRenderer clouds;
    private readonly ShadowRenderer shadows;
    private readonly MazeFogRenderer fog;
    private readonly FilmGrainRenderer grain;

    public RoomSceneRenderer(SpriteBatch batch, Point screenSize, Texture2D backgroundTexture, SpriteFont font)
    {
        this.batch = batch;
        GraphicsDevice graphics = batch.GraphicsDevice;
        screenBounds = new Rectangle(Point.Zero, screenSize);
        background = new BackgroundRenderer(backgroundTexture);
        clouds = new CloudRenderer(graphics);
        shadows = new ShadowRenderer(graphics, batch, screenSize.X, screenSize.Y) { Opacity = 0.02f };
        fog = new MazeFogRenderer(graphics, font);
        grain = new FilmGrainRenderer(graphics) { Intensity = 0.02f };
    }

    public void Update(GameTime time)
    {
        clouds.Update(time);
        fog.Update(time);
    }

    public void UpdateGameplayEffects(GameTime time) => grain.Update(time);

    public void Draw(Room room, int roomIndex, IPlayer player, Camera2D camera, Color clearColor,
        Action<SpriteBatch> drawActors, Action<SpriteBatch> drawActorShadows,
        Action<SpriteBatch> drawEnemies, bool showArenaHud)
    {
        Matrix view = camera.GetViewMatrix();
        Rectangle viewBounds = camera.ViewBounds;
        CaptureShadows(room, view, drawEnemies ?? room.DrawEnemies, drawActorShadows);
        batch.GraphicsDevice.Clear(clearColor);

        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: view);
        background.Draw(batch, viewBounds, roomIndex);
        batch.End();
        clouds.Draw(batch, viewBounds, view, roomIndex);
        shadows.Draw();

        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: view);
        room.Draw(batch, drawEnemies, showArenaHud);
        drawActors(batch);
        batch.End();

        fog.Draw(batch, room, player, viewBounds, view);
        grain.Draw(batch, screenBounds);
    }

    private void CaptureShadows(Room room, Matrix view, Action<SpriteBatch> drawEnemies,
        Action<SpriteBatch> drawActors)
    {
        shadows.Capture(batch =>
        {
            foreach (IBlock block in room.Level.Blocks)
            {
                block.Draw(batch);
            }
            foreach (IItem item in room.Level.Items)
            {
                item.Draw(batch);
            }
            drawEnemies(batch);
            drawActors(batch);
        }, view);
    }

    public void Dispose()
    {
        grain.Dispose();
        fog.Dispose();
        shadows.Dispose();
        clouds.Dispose();
    }
}
