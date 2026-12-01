using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Sprites;

internal sealed class FeatherSprite : ISprite
{
    public int Width => 14;
    public int Height => 22;
    public void Update(GameTime time) { }
    public void Draw(SpriteBatch batch, Vector2 position)
    {
        batch.Draw(SpriteAtlas.Texture, new Rectangle((int)position.X + 2, (int)position.Y, 10, 15),
            SpriteAtlas.WhitePixel, Color.BurlyWood);
        batch.Draw(SpriteAtlas.Texture, new Rectangle((int)position.X + 6, (int)position.Y + 4, 2, 18),
            SpriteAtlas.WhitePixel, Color.Ivory);
    }
}
