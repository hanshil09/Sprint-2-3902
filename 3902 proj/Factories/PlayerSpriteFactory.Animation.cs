using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.Factories
{
    internal partial class PlayerSpriteFactory
    {
        private static SpriteEffects GetFlipEffect(bool facingLeft)
        {
            return facingLeft
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
        }

        public ISprite CreateStandingRobotSprite(Direction facing)
        {
            return new AnimatedSprite(
                dilloSpriteSheet,
                IdleFrames,
                PlayerWidth,
                PlayerHeight,
                Color.White,
                IdleFrameTime,
                GetFlipEffect(facing == Direction.Left),
                preserveAspect: true);
        }

        public ISprite CreateRunningRobotSprite(bool facingLeft)
        {
            return new AnimatedSprite(
                dilloSpriteSheet,
                RunFrames,
                PlayerWidth,
                PlayerHeight,
                Color.White,
                RunFrameTime,
                GetFlipEffect(facingLeft),
                preserveAspect: true);
        }

        public ISprite CreateShootingRobotSprite(bool facingLeft)
        {
            return new TextureRegionSprite(
                dilloSpriteSheet,
                ShootFrame,
                PlayerWidth,
                PlayerHeight,
                Color.White,
                GetFlipEffect(facingLeft),
                preserveAspect: true);
        }

        public ISprite CreateJumpingRobotSprite(bool facingLeft)
        {
            return new TextureRegionSprite(
                dilloSpriteSheet,
                JumpFrame,
                PlayerWidth,
                PlayerHeight,
                Color.White,
                GetFlipEffect(facingLeft),
                preserveAspect: true);
        }

        public ISprite CreateBallSprite(bool facingLeft)
        {
            return new TextureRegionSprite(
                dilloSpriteSheet,
                BallFrames[0],
                BallCollisionSize,
                BallCollisionSize,
                Color.White,
                GetFlipEffect(facingLeft),
                preserveAspect: false,
                visualInflate: BallVisualInflate);
        }

        public ISprite CreateRollingBallSprite(bool facingLeft)
        {
            return new AnimatedSprite(
                dilloSpriteSheet,
                BallFrames,
                BallCollisionSize,
                BallCollisionSize,
                Color.White,
                RollFrameTime,
                GetFlipEffect(facingLeft),
                preserveAspect: false,
                visualInflate: BallVisualInflate);
        }
    }
}
