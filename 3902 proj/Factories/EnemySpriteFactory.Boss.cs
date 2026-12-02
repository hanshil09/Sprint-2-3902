using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.Factories;

internal partial class EnemySpriteFactory
{
        public ISprite CreateBossSprite(BossPose pose, Color tint, int size = BossSize)
        {
            return pose switch
            {
                BossPose.Attack => Still(SpriteAtlas.BossAttack, tint, size),
                BossPose.Enraged => new AnimatedSprite(objectSpriteSheet, SpriteAtlas.BossEnraged, size, size, tint, BossFrameTime / 2),
                BossPose.Defeated => Still(SpriteAtlas.BossDefeated, tint, size),
                _ => new AnimatedSprite(objectSpriteSheet, SpriteAtlas.BossIdle, size, size, tint, BossFrameTime)
            };
        }

        private ISprite Still(Rectangle frame, Color tint, int size)
        {
            return new TextureRegionSprite(objectSpriteSheet, frame, size, size, tint);
        }

}
