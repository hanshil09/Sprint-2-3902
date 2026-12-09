using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.Factories
{
    internal partial class PlayerSpriteFactory
    {
        private const int PlayerWidth = 68;
        private const int PlayerHeight = 80;

        // The ball collides as a 28px box but draws a little larger so it still reads as a full
        // block. The smaller collision gives slack in one-block gaps and tunnels.
        private const int BallCollisionSize = 28;
        private const int BallVisualInflate = 2;

        private const double IdleFrameTime = 250;
        private const double RunFrameTime = 83;
        private const double RollFrameTime = 90;

        // Source rects cropped tight to the character (black/purple/white padding excluded) so the
        // art renders without a letterbox or squish. Frames vary in size; the sprite classes scale
        // each to the logical PlayerWidth x PlayerHeight box, bottom-center anchored.
        // Idle: 3 frames
        private static readonly Rectangle[] IdleFrames =
        {
            new Rectangle(8, 64, 62, 92),
            new Rectangle(80, 66, 62, 90),
            new Rectangle(154, 68, 60, 88)
        };

        // Run: 3 frames
        private static readonly Rectangle[] RunFrames =
        {
            new Rectangle(222, 64, 80, 88),
            new Rectangle(310, 66, 80, 86),
            new Rectangle(410, 64, 70, 88)
        };

        // Shoot: 1 frame
        private static readonly Rectangle ShootFrame =
            new Rectangle(490, 62, 66, 94);

        // Jump: 1 frame
        private static readonly Rectangle JumpFrame =
            new Rectangle(566, 62, 74, 96);

        // Crop each ball frame to its visible pixels so collision matches the sprite.
        private static readonly Rectangle[] BallFrames =
        {
            new Rectangle(662, 116, 42, 42),
            new Rectangle(738, 116, 42, 42)
        };

        private static readonly PlayerSpriteFactory instance =
            new PlayerSpriteFactory();

        private Texture2D defaultSpriteSheet;
        private OutfitSelection outfits;
        public Texture2D CurrentTexture => outfits?.Selected.Texture ?? defaultSpriteSheet;
        public Texture2D OutfitTexture => CurrentTexture;
        public static Rectangle OutfitPreviewFrame => IdleFrames[0];
        private Texture2D dilloSpriteSheet => CurrentTexture;

        private PlayerSpriteFactory()
        {
        }

        public static PlayerSpriteFactory Instance => instance;

        public void LoadAllTextures(ContentManager content, OutfitSelection outfits = null)
        {
            this.outfits = outfits;
            defaultSpriteSheet = content.Load<Texture2D>(
                "Sprites/dilloSpriteTest2");
        }

    }
}
