using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Sprites;

internal static class ArenaSpriteAtlas
{
    private static Texture2D texture;
    private static readonly Rectangle[] Eagles =
    {
        new Rectangle(26, 70, 278, 190), new Rectangle(337, 70, 278, 190),
        new Rectangle(650, 70, 278, 190), new Rectangle(969, 70, 278, 190)
    };
    private static readonly Rectangle[] Crows =
    {
        new Rectangle(51, 365, 204, 205), new Rectangle(364, 365, 204, 205),
        new Rectangle(678, 365, 204, 205), new Rectangle(991, 365, 204, 205)
    };
    private static readonly Rectangle[] Barrels =
    {
        new Rectangle(85, 645, 150, 279), new Rectangle(398, 645, 150, 279),
        new Rectangle(712, 645, 150, 279), new Rectangle(1025, 645, 150, 279)
    };
    public static void Load(ContentManager content) => texture = content.Load<Texture2D>("Sprites/eagle-boss-atlas");
    public static ISprite Eagle(int size, Color tint, SpriteEffects effects) =>
        new AnimatedSprite(texture, Eagles, size, size, tint, 130, effects);
    public static ISprite Crow(SpriteEffects effects = SpriteEffects.None) =>
        new AnimatedSprite(texture, Crows, 44, 40, Color.White, 110, effects);
    public static ISprite Barrel() => new AnimatedSprite(texture, Barrels, 36, 68, Color.White, 100);
    public static ISprite Platform(int width) => new TextureRegionSprite(texture,
        new Rectangle(32, 1066, 250, 77), width, 32, Color.White);
}
