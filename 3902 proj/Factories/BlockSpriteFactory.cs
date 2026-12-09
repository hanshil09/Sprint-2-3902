using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.Factories
{
    internal class BlockSpriteFactory
    {
        private static readonly Color EnergonCrateTint = new Color(255, 79, 94);
        public const int BlockSize = 32;
        private const int GoalHeight = 64;
        private const double GoalFrameTime = 160;

        private static BlockSpriteFactory instance = new BlockSpriteFactory();

        private Texture2D blockSpriteSheet;
        private Texture2D objectSpriteSheet;
        private Texture2D additionalItemSprites;
        private Texture2D castleTileset;

        private BlockSpriteFactory()
        {
        }

        public static BlockSpriteFactory Instance
        {
            get
            {
                return instance;
            }
        }

        public void LoadAllTextures(ContentManager content)
        {
            blockSpriteSheet = content.Load<Texture2D>("Sprites/blocks2");
            objectSpriteSheet = content.Load<Texture2D>(SpriteAtlas.AssetName);
            additionalItemSprites = content.Load<Texture2D>("Sprites/additionalItemSprites");
            castleTileset = content.Load<Texture2D>("Sprites/castle-tileset");
        }

        public ISprite CreateBlockSprite(BlockKind kind)
        {
            if (kind == BlockKind.ReinforcedCrate)
            {
                return CreateSupplyCrateSprite(ItemKind.Energon, reinforced: true);
            }
            if (kind == BlockKind.Alloy)
            {
                return new TextureRegionSprite(objectSpriteSheet, SpriteAtlas.AlloyBlock, BlockSize, BlockSize, Color.White);
            }
            int index = kind switch
            {
                BlockKind.Crate => 1,
                BlockKind.MorphBallCrate => 1,
                BlockKind.Hazard => 3,
                BlockKind.Wood => 4,
                BlockKind.Caution => 5,
                _ => (int)kind
            };
            Color tint = kind == BlockKind.Crate ? Color.Orange
                : kind == BlockKind.MorphBallCrate ? Color.OrangeRed
                : kind == BlockKind.Hazard ? Color.Red : Color.White;
            Rectangle frame = new Rectangle(index * BlockSize, 0, BlockSize, BlockSize);
            return new TextureRegionSprite(blockSpriteSheet, frame, BlockSize, BlockSize, tint);
        }

        public ISprite CreateSupplyCrateSprite(ItemKind kind, bool requiresMorphBall = false, bool reinforced = false)
        {
            if (kind == ItemKind.ShotgunCall)
            {
                return new TextureRegionSprite(
                    additionalItemSprites,
                    new Rectangle(164, 15, 16, 17),
                    BlockSize,
                    BlockSize,
                    Color.White
                );
            }
            if (kind == ItemKind.PistolAmmo || kind == ItemKind.ShotgunAmmo)
            {
                Color ammoTint = Color.OrangeRed;
                if (kind == ItemKind.ShotgunAmmo)
                {
                    ammoTint = Color.DeepSkyBlue;
                }
                return new TextureRegionSprite(additionalItemSprites, new Rectangle(71, 15, 16, 17),
                    BlockSize, BlockSize, ammoTint);
            }
            Rectangle frame = reinforced
                ? new Rectangle(102, 15, 16, 17)
                : new Rectangle(71, 15, 16, 17);
            Color tint = kind == ItemKind.Energon ? EnergonCrateTint : reinforced
                ? Color.White
                : requiresMorphBall ? Color.OrangeRed
                : kind == ItemKind.HealthCell ? Color.LightGreen : Color.Gold;
            return new TextureRegionSprite(additionalItemSprites, frame, BlockSize, BlockSize, tint);
        }

        public ISprite CreateCrumblingSprite(CrumbleKind kind, bool warning, bool reforming)
        {
            Color tint;
            switch (kind)
            {
                case CrumbleKind.Fast: tint = Color.Coral; break;
                case CrumbleKind.Medium: tint = Color.Gold; break;
                default: tint = Color.MediumPurple; break;
            }
            if (warning) tint = Color.White;
            if (reforming) tint *= 0.35f;
            Rectangle frame = new Rectangle(BlockSize, 0, BlockSize, BlockSize);
            return new TextureRegionSprite(blockSpriteSheet, frame, BlockSize, BlockSize, tint);
        }

        // Door frames from the castle tileset: a planked closed door and a dark open archway.
        private static readonly Rectangle ClosedDoorFrame = new Rectangle(30, 150, 20, 28);
        private static readonly Rectangle OpenDoorFrame = new Rectangle(78, 150, 20, 28);

        // Renders a door. Locked doors use the closed planked frame; unlocked doors use the open
        // archway. Direction is kept for signature compatibility with existing callers.
        public ISprite CreateDoorSprite(int direction, bool locked = false)
        {
            Rectangle frame = locked ? ClosedDoorFrame : OpenDoorFrame;
            return new TextureRegionSprite(castleTileset, frame, 48, 64, Color.White);
        }

        public ISprite CreatePlatformTileSprite(bool elevator)
        {
            Rectangle frame = elevator ? SpriteAtlas.ElevatorTile : SpriteAtlas.PlatformTile;
            return new TextureRegionSprite(objectSpriteSheet, frame, BlockSize, MovingPlatform.Thickness, Color.White);
        }

        public ISprite CreateSpringSprite(SpringPose pose)
        {
            Rectangle frame = pose switch
            {
                SpringPose.Compressed => SpriteAtlas.SpringCompressed,
                SpringPose.Released => SpriteAtlas.SpringLaunched,
                _ => SpriteAtlas.SpringIdle
            };
            return new TextureRegionSprite(objectSpriteSheet, frame, BlockSize, BlockSize, Color.White);
        }

        public ISprite CreateGoalSprite(bool active)
        {
            return active
                ? new AnimatedSprite(objectSpriteSheet, SpriteAtlas.GoalActive, BlockSize, GoalHeight, Color.White, GoalFrameTime)
                : new TextureRegionSprite(objectSpriteSheet, SpriteAtlas.GoalLocked, BlockSize, GoalHeight, Color.White);
        }
    }
}
