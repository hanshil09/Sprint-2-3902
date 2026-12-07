using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.Rendering;

// Uses the actual protection timer so brightness fades together with shield strength.
internal sealed class ShieldAuraRenderer
{
    private static readonly Rectangle[] Frames = SpriteAtlas.Aura;
    private double animationMilliseconds;

    public void Update(GameTime time, bool active)
    {
        if (active)
        {
            animationMilliseconds = (animationMilliseconds + time.ElapsedGameTime.TotalMilliseconds) % 180;
        }
    }

    public void Draw(SpriteBatch batch, IPlayer player, float remainingFraction)
    {
        if (!player.IsShieldActive)
        {
            return;
        }
        int size = 108;
        if (player.IsInBallForm)
        {
            size = 52;
        }
        Vector2 center = player.Position + new Vector2(player.Width / 2f, player.Height / 2f);
        Rectangle source = Frames[(int)(animationMilliseconds / 90)];
        var halo = new Rectangle((int)center.X - size / 2 - 6, (int)center.Y - size / 2 - 6, size + 12, size + 12);
        batch.Draw(SpriteAtlas.Texture, halo, source, Color.White * (remainingFraction * 0.45f));
        var ring = new Rectangle((int)center.X - size / 2, (int)center.Y - size / 2, size, size);
        batch.Draw(SpriteAtlas.Texture, ring, source, Color.White * remainingFraction);
    }
}
