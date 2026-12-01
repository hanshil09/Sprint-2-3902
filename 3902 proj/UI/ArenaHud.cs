using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Entities;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.UI;

internal static class ArenaHud
{
    private static SpriteFont font;
    public static void Load(ContentManager content) => font = content.Load<SpriteFont>("Fonts/Controls");
    public static void Draw(SpriteBatch batch, AirBoost boost, bool fireActive, Vector2 position, string instruction)
    {
        Color color = Color.LightGreen;
        string text = "J: BOOST READY";
        if (!boost.IsReady)
        {
            color = Color.SandyBrown;
            text = "BOOST USED - LAND TO RECHARGE";
        }
        if (!fireActive)
        {
            text = "FIRE OUT - REACH THE BEACON";
        }
        Rectangle panel = new Rectangle((int)position.X, (int)position.Y, 430, 44);
        batch.Draw(SpriteAtlas.Texture, panel, SpriteAtlas.WhitePixel, new Color(40, 23, 14, 230));
        if (font != null)
        {
            batch.DrawString(font, text, position + new Vector2(6, 3), color,
                0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);
            if (!string.IsNullOrEmpty(instruction))
            {
                batch.DrawString(font, instruction, position + new Vector2(6, 23), Color.Gold,
                    0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);
            }
        }
    }
}
