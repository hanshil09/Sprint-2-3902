using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.Entities;

internal sealed partial class BoomerangProjectile
{
    private float sparkSeconds;
    private Vector2 sparkPosition;

    private void ShowImpact()
    {
        sparkSeconds = 0.18f;
        impactSound?.Invoke();
    }

    public void Draw(SpriteBatch batch)
    {
        sprite.Draw(batch, Position);
        if (sparkSeconds <= 0)
        {
            return;
        }
        for (int i = 0; i < 6; i++)
        {
            float angle = i * MathHelper.TwoPi / 6;
            float radius = (0.18f - sparkSeconds) * 90;
            Vector2 point = sparkPosition + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius;
            batch.Draw(SpriteAtlas.Texture, new Rectangle((int)point.X, (int)point.Y, 3, 3),
                SpriteAtlas.WhitePixel, Color.Gold * (sparkSeconds / 0.18f));
        }
    }
}
