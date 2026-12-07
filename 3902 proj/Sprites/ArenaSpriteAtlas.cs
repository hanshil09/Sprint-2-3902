using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Sprites;

internal static class ArenaSpriteAtlas
{
    private static Texture2D texture;
    private static readonly Rectangle[] Barrels =
    {
        new Rectangle(85, 645, 150, 279), new Rectangle(398, 645, 150, 279),
        new Rectangle(712, 645, 150, 279), new Rectangle(1025, 645, 150, 279)
    };
    public static void Load(ContentManager content) => texture = content.Load<Texture2D>("Sprites/eagle-boss-atlas");
    public static ISprite Barrel() => new AnimatedSprite(texture, Barrels, 36, 68, Color.White, 100);
    public static ISprite Platform(int width) => new TextureRegionSprite(texture,
        new Rectangle(32, 1066, 250, 77), width, 32, Color.White);
}
