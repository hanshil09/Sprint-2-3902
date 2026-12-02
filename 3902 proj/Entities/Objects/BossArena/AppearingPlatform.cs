using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using ArmadilloGame.UI;

namespace ArmadilloGame.Entities;

internal sealed class AppearingPlatform : IBlock
{
    private const double WarningSeconds = 1;
    private readonly ISprite sprite;
    private readonly int width;
    private double elapsed;
    private IPlayer occupant;
    public AppearingPlatform(Vector2 position, int width)
    {
        Position = position;
        this.width = width;
        sprite = ArenaSpriteAtlas.Platform(width);
    }
    public Vector2 Position { get; set; }
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, width, 12);
    public bool IsSolid { get; private set; }
    public bool IsRevealing { get; private set; }
    public void Protect(IPlayer player) => occupant = player;
    public void Reveal() => IsRevealing = true;
    public void Update(GameTime time)
    {
        if (!IsRevealing || IsSolid)
        {
            return;
        }
        elapsed += time.ElapsedGameTime.TotalSeconds;
        Rectangle playerBounds = Rectangle.Empty;
        if (occupant != null)
        {
            playerBounds = new Rectangle((int)occupant.Position.X, (int)occupant.Position.Y,
                occupant.Width, occupant.Height);
        }
        if (elapsed >= WarningSeconds && !Bounds.Intersects(playerBounds))
        {
            IsSolid = true;
        }
    }
    public void Draw(SpriteBatch batch)
    {
        if (IsSolid)
        {
            sprite.Draw(batch, Position);
        }
        else if (IsRevealing)
        {
            ArenaWarnings.Platform(batch, Bounds, elapsed);
        }
    }
}
