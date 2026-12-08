using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.UI;

namespace ArmadilloGame.Entities;

internal sealed class BossPresentation
{
    private readonly Boss boss;
    private ISprite sprite;
    private int previousHealth;
    private double flashTimer;

    public BossPresentation(Boss boss)
    {
        this.boss = boss;
        previousHealth = boss.Health;
    }
    public void SetPose(BossPose pose)
    {
        Color tint = Color.White;
        if (pose == BossPose.Defeated)
        {
            tint = Color.Gray;
        }
        sprite = boss.Configuration.CreateSprite(pose, tint, boss.Configuration.Size);
    }
    public void Update(GameTime time)
    {
        flashTimer -= time.ElapsedGameTime.TotalSeconds;
        if (previousHealth != boss.Health)
        {
            flashTimer = boss.Configuration.FlashSeconds;
            previousHealth = boss.Health;
        }
        if (sprite is ArmadilloGame.Sprites.EagleSprite eagle)
        {
            eagle.FacingLeft = boss.TargetCenter.X < boss.Center.X;
        }
        sprite.Update(time);
    }
    public void Draw(SpriteBatch batch, bool showHealth)
    {
        if (boss.IsHidden)
        {
            return;
        }
        bool hidden = flashTimer > 0 && (int)(flashTimer * 40) % 2 == 0;
        if (!hidden)
        {
            sprite.Draw(batch, boss.Position);
        }
        if (boss.State is ArmadilloGame.States.EagleWarningState warning)
        {
            Vector2 target = warning.Destination + new Vector2(boss.Configuration.Size / 2f);
            Rectangle horizontal = new Rectangle((int)target.X - 20, (int)target.Y - 2, 40, 4);
            Rectangle vertical = new Rectangle((int)target.X - 2, (int)target.Y - 20, 4, 40);
            batch.Draw(ArmadilloGame.Sprites.SpriteAtlas.Texture, horizontal,
                ArmadilloGame.Sprites.SpriteAtlas.WhitePixel, Color.OrangeRed);
            batch.Draw(ArmadilloGame.Sprites.SpriteAtlas.Texture, vertical,
                ArmadilloGame.Sprites.SpriteAtlas.WhitePixel, Color.OrangeRed);
        }
        if (!showHealth) return;

        Color color = boss.Configuration.NormalHealthColor;
        if (boss.Phase == 3)
        {
            color = boss.Configuration.EnragedHealthColor;
        }
        HeartMeter.Draw(batch, boss.HealthDisplayPosition, boss.Health,
            boss.Configuration.MaximumHealth, boss.Configuration.HealthHeartCount, color);
    }
}
