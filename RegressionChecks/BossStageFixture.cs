using Microsoft.Xna.Framework;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;

internal sealed class BossStageFixture
{
    public BossStageFixture()
    {
        var parsed = LevelParser.Parse(File.ReadAllLines("3902 proj/Content/Levels/fortress-07.room"));
        Level = new Level(parsed.Data);
        var collisions = new CollisionManager(960, 540);
        collisions.SetWorldBounds(Level.WorldBounds);
        Player = new Player(Level.PlayerStart, Level.Blocks, Projectiles, Level.Gravity, collisions);
        Boss = new Boss(new Vector2(450, 100), Player, Projectiles, new BossConfiguration
        {
            IsEagle = true,
            CreateSprite = (_, _, size) => new BossTestSprite(size),
            CreateProjectileSprite = () => new BossTestSprite(14)
        });
        Encounter = new EagleEncounter(Boss, Level, Player, Projectiles);
    }
    public Level Level { get; }
    public Player Player { get; }
    public Boss Boss { get; }
    public ProjectileManager Projectiles { get; } = new ProjectileManager();
    public EagleEncounter Encounter { get; }
    public static GameTime Step(double seconds) => new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(seconds));
    public static void Check(string name, bool condition)
    {
        if (!condition)
        {
            throw new InvalidOperationException("FAIL: " + name);
        }
        Console.WriteLine("PASS: " + name);
    }
    public void Tick(double seconds)
    {
        int steps = (int)Math.Ceiling(seconds * 60);
        for (int i = 0; i < steps; i++)
        {
            var time = Step(seconds / steps);
            Level.Update(time);
            Boss.Update(time);
            Encounter.Update(time);
            Projectiles.Update(time);
        }
    }
}
