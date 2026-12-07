using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Rendering;

// Draws maze visibility independently of movement, collisions, and the HUD.
internal sealed class MazeFogRenderer : IDisposable
{
    private const string MazeRoomName = "Crate Workshop";
    private const int Radius = 85;
    private const int WarningDistance = 240;
    private readonly MazeCloudField clouds;
    private readonly Texture2D marker;
    private readonly SpriteFont font;

    public MazeFogRenderer(GraphicsDevice device, SpriteFont font)
    {
        this.font = font;
        clouds = new MazeCloudField(device);
        marker = new Texture2D(device, 1, 1);
        marker.SetData(new[] { Color.White });
    }

    public void Update(GameTime time) => clouds.Update(time);

    public void Draw(SpriteBatch batch, Room room, IPlayer player, Rectangle view, Matrix transform)
    {
        if (room.Level.Name != MazeRoomName)
        {
            return;
        }
        var center = player.Position + new Vector2(player.Width / 2f, player.Height / 2f);
        batch.Begin(samplerState: SamplerState.LinearClamp, transformMatrix: transform);
        clouds.Draw(batch, view, center, Radius);
        foreach (IGameObject obj in room.Enemies.Objects)
        {
            if (obj is IEnemy { IsDestroyed: false } enemy)
            {
                DrawWarning(batch, enemy.Bounds.Center.ToVector2(), center);
            }
        }
        DrawExits(batch, room, view);
        batch.End();
    }

    private void DrawWarning(SpriteBatch batch, Vector2 enemy, Vector2 player)
    {
        Vector2 offset = enemy - player;
        float distance = offset.Length();
        if (distance > WarningDistance)
        {
            return;
        }
        if (distance > Radius - 16)
        {
            enemy = player + offset / distance * (Radius - 16);
        }
        // A red exclamation mark warns about enemies just beyond the visible area.
        var pixel = new Rectangle(0, 0, 1, 1);
        batch.Draw(marker, new Rectangle((int)enemy.X - 3, (int)enemy.Y - 22, 6, 12), pixel, Color.OrangeRed);
        batch.Draw(marker, new Rectangle((int)enemy.X - 3, (int)enemy.Y - 7, 6, 4), pixel, Color.OrangeRed);
    }

    private void DrawExits(SpriteBatch batch, Room room, Rectangle view)
    {
        foreach (IGameObject obj in room.Level.GetCollisionObjects())
        {
            if (obj is not ArmadilloGame.Entities.Door door)
            {
                continue;
            }
            Vector2 position = door.Bounds.Center.ToVector2();
            position.X = MathHelper.Clamp(position.X - 20, view.Left + 8, view.Right - 60);
            position.Y = MathHelper.Clamp(door.Bounds.Top - 24, view.Top + 8, view.Bottom - 28);
            batch.Draw(marker, new Rectangle((int)position.X - 3, (int)position.Y - 2, 56, 23), Color.Black * 0.8f);
            batch.DrawString(font, "EXIT", position, Color.LightGreen, 0, Vector2.Zero, 0.6f, SpriteEffects.None, 0);
        }
    }
    public void Dispose()
    {
        clouds.Dispose();
        marker.Dispose();
    }
}
