using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Core;

namespace ArmadilloGame.Sprites;

internal sealed class EagleSprite : ISprite
{
    private readonly ISprite sprite;
    private readonly ISprite flipped;
    public bool FacingLeft { get; set; }
    public EagleSprite(Color tint, int size, BossPose pose)
    {
        if (pose == BossPose.Attack)
        {
            tint = Color.Gold;
        }
        sprite = ExtraEnemySprites.Boss(size, tint, SpriteEffects.None, pose == BossPose.Dive);
        flipped = ExtraEnemySprites.Boss(size, tint, SpriteEffects.FlipHorizontally, pose == BossPose.Dive);
    }
    public int Width => sprite.Width;
    public int Height => sprite.Height;
    public void Update(GameTime time)
    {
        sprite.Update(time);
        flipped.Update(time);
    }
    public void Draw(SpriteBatch batch, Vector2 position)
    {
        if (FacingLeft)
        {
            flipped.Draw(batch, position);
        }
        else
        {
            sprite.Draw(batch, position);
        }
    }
}
