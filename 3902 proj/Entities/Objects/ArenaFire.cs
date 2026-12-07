using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Sprites;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal sealed class ArenaFire : IPlayerTrigger
{
    public const int Height = 40;
    private const int FlameWidth = 16;
    private double elapsed;
    private readonly Rectangle area;
    public ArenaFire(Rectangle bounds)
    {
        area = bounds;
        Position = bounds.Location.ToVector2();
    }
    public Vector2 Position { get; set; }
    public Rectangle Bounds
    {
        get
        {
            if (!IsActive)
            {
                return Rectangle.Empty;
            }
            return new Rectangle((int)Position.X, (int)Position.Y, area.Width, area.Height);
        }
    }
    public void OnPlayerContact(IPlayer target)
    {
        if (!IsActive || target.IsShieldActive)
        {
            return;
        }
        while (target is PlayerDecorator decorator)
        {
            target = decorator.Inner;
        }
        if (target is Player player)
        {
            player.Defeat();
        }
    }
    public bool IsActive { get; set; } = true;
    public void Update(GameTime time) => elapsed += time.ElapsedGameTime.TotalSeconds;
    public void Draw(SpriteBatch batch)
    {
        if (!IsActive)
        {
            return;
        }
        batch.Draw(SpriteAtlas.Texture, Bounds, SpriteAtlas.WhitePixel, Color.OrangeRed);
        for (int x = Bounds.Left; x < Bounds.Right; x += FlameWidth)
        {
            int pulse = 7 + (int)(Math.Sin(elapsed * 12 + x) * 5);
            Rectangle flame = new Rectangle(x + 2, Bounds.Top + pulse, FlameWidth - 4, Height - pulse);
            batch.Draw(SpriteAtlas.Texture, flame, SpriteAtlas.WhitePixel, Color.Orange);
            Rectangle core = new Rectangle(x + 5, Bounds.Top + pulse + 12, 6, Height - pulse - 12);
            batch.Draw(SpriteAtlas.Texture, core, SpriteAtlas.WhitePixel, Color.Gold);
        }
    }
}
