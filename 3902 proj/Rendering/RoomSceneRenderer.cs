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
    private readonly Color clearColor;
    private readonly Camera2D bossIntroCamera;
    private readonly BackgroundRenderer background;
    private readonly CloudRenderer clouds;
    private readonly ShadowRenderer shadows;
    private readonly MazeFogRenderer fog;
    private readonly FilmGrainRenderer grain;

    public RoomSceneRenderer(SpriteBatch batch, Point screenSize, Texture2D backgroundTexture, SpriteFont font,
        Color clearColor)
    {
        this.batch = batch;
        this.clearColor = clearColor;
        GraphicsDevice graphics = batch.GraphicsDevice;
        screenBounds = new Rectangle(Point.Zero, screenSize);
        bossIntroCamera = new Camera2D(screenSize.X, screenSize.Y);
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

    public void Draw(Room room, int roomIndex, IPlayer player, Camera2D camera,
        Action<SpriteBatch> drawRoomProps, Action<SpriteBatch> drawActors, Action<SpriteBatch> drawActorShadows,
        Action<SpriteBatch> drawEnemies, bool showArenaHud = true)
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
        drawRoomProps(batch);
        drawActors(batch);
        batch.End();

        fog.Draw(batch, room, player, viewBounds, view);
        grain.Draw(batch, screenBounds);
    }

    public void DrawBossIntro(Room room, int roomIndex, IPlayer player, Point target,
        Action<SpriteBatch> drawRoomProps, Action<SpriteBatch> drawIntroProps)
    {
        bossIntroCamera.SnapTo(new Rectangle(target.X, target.Y, 0, 0), room.Level.WorldBounds);
        DrawCutscene(room, roomIndex, player, bossIntroCamera, drawRoomProps, player.Draw);
        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: bossIntroCamera.GetViewMatrix());
        drawIntroProps(batch);
        batch.End();
    }

    public void DrawCutscene(Room room, int roomIndex, IPlayer player, Camera2D camera,
        Action<SpriteBatch> drawRoomProps, Action<SpriteBatch> drawActors) =>
        Draw(room, roomIndex, player, camera, drawRoomProps, drawActors, drawActors,
            spriteBatch => room.DrawEnemies(spriteBatch, showBossHealth: false), showArenaHud: false);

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
