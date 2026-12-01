using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.UI;

internal static class ArenaWarnings
{
    public static void Platform(SpriteBatch batch, Rectangle bounds, double elapsed)
    {
        Color color = Color.DarkOrange;
        if ((int)(elapsed * 8) % 2 == 0)
        {
            color = Color.Gold;
        }
        for (int x = bounds.Left; x < bounds.Right; x += 16)
        {
            Fill(batch, new Rectangle(x, bounds.Top, 10, 3), color);
            Fill(batch, new Rectangle(x, bounds.Bottom - 3, 10, 3), color);
        }
        Fill(batch, new Rectangle(bounds.Left, bounds.Top, 3, bounds.Height), color);
        Fill(batch, new Rectangle(bounds.Right - 3, bounds.Top, 3, bounds.Height), color);
    }
    public static void Landing(SpriteBatch batch, Vector2 position)
    {
        Rectangle mark = new Rectangle((int)position.X - 24, (int)position.Y - 4, 48, 6);
        Fill(batch, mark, Color.OrangeRed);
        Fill(batch, new Rectangle(mark.Center.X - 3, mark.Y - 44, 6, 24), Color.Orange);
        for (int i = 0; i < 10; i++)
        {
            Fill(batch, new Rectangle(mark.Center.X - 10 + i, mark.Y - 20 + i, 20 - i * 2, 2), Color.Orange);
        }
    }
    private static void Fill(SpriteBatch batch, Rectangle bounds, Color color) =>
        batch.Draw(SpriteAtlas.Texture, bounds, SpriteAtlas.WhitePixel, color);
}
