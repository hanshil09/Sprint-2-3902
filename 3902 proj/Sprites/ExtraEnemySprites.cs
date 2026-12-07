using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Sprites;

internal static class ExtraEnemySprites
{
    private static Texture2D boss;
    private static Texture2D eagle;
    private static Texture2D mushroom;
    private static Texture2D plant;
    private static Texture2D slug;
    private static readonly Rectangle[] Flight =
    {
        new Rectangle(99, 16, 33, 24), new Rectangle(138, 11, 35, 31), new Rectangle(178, 12, 35, 29)
    };
    private static readonly Rectangle[] Dive =
    {
        new Rectangle(39, 20, 18, 14), new Rectangle(71, 20, 18, 14)
    };
    private static readonly Rectangle[] SmallEagle = Strip(6, 40, 41);
    private static readonly Rectangle[] Mushroom = Strip(7, 32, 39);
    private static readonly Rectangle[] Plant = Strip(12, 61, 45);
    private static readonly Rectangle[] Slug = Strip(12, 32, 21);
    public static void Load(ContentManager content)
    {
        boss = content.Load<Texture2D>("Sprites/newFinalBossDemo");
        eagle = content.Load<Texture2D>("Sprites/extraEnemies/eagle");
        mushroom = content.Load<Texture2D>("Sprites/extraEnemies/mushroom");
        plant = content.Load<Texture2D>("Sprites/extraEnemies/evilPlant");
        slug = content.Load<Texture2D>("Sprites/extraEnemies/slug");
    }
    public static ISprite Boss(int size, Color tint, SpriteEffects effects, bool diving)
    {
        Rectangle[] frames = Flight;
        if (diving)
        {
            frames = Dive;
        }
        return new AnimatedSprite(boss, frames, size, size, tint, 140, effects);
    }
    public static ISprite HelperEagle(SpriteEffects effects) =>
        new AnimatedSprite(eagle, SmallEagle, 44, 40, Color.White, 110,
            effects ^ SpriteEffects.FlipHorizontally);
    public static bool Supports(EnemyKind kind) => kind is EnemyKind.Mushroom or EnemyKind.EvilPlant or EnemyKind.Slug;
    public static ISprite Enemy(EnemyKind kind, Color tint, bool facingLeft)
    {
        SpriteEffects effects = SpriteEffects.None;
        if (!facingLeft)
        {
            effects = SpriteEffects.FlipHorizontally;
        }
        return kind switch
        {
            EnemyKind.Mushroom => new AnimatedSprite(mushroom, Mushroom, 40, 48, tint, 180, effects),
            EnemyKind.EvilPlant => new AnimatedSprite(plant, Plant, 48, 64, tint, 160, effects),
            EnemyKind.Slug => new AnimatedSprite(slug, Slug, 40, 28, tint, 140, effects),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }
    private static Rectangle[] Strip(int count, int width, int height)
    {
        var frames = new Rectangle[count];
        for (int i = 0; i < count; i++)
        {
            frames[i] = new Rectangle(i * width, 0, width, height);
        }
        return frames;
    }
}
