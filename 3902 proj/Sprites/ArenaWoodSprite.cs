using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Sprites;

internal sealed class ArenaWoodSprite : ISprite
{
    private readonly ISprite sprite = ArenaSpriteAtlas.Platform(32);
    public int Width => 32;
    public int Height => 32;
    public void Update(GameTime time) => sprite.Update(time);
    public void Draw(SpriteBatch batch, Vector2 position) => sprite.Draw(batch, position);
}
