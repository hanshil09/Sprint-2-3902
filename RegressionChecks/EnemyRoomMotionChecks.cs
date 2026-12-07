using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

internal static class EnemyRoomMotionChecks
{
    public static void Run()
    {
        var collisions = new CollisionManager(960, 540);
        var world = new Rectangle(0, -612, 1400, 1152);
        collisions.SetWorldBounds(world);
        var projectiles = new ProjectileManager();
        var player = new Player(new Vector2(300, -220), Array.Empty<IBlock>(), projectiles);
        var dragon = new Enemy(new Vector2(200, -300), Array.Empty<IBlock>(),
            EntityFactory.CreateEnemyConfiguration(EnemyKind.Sentinel), player, projectiles,
            collisionManager: collisions);
        dragon.FlyVertically(-10);
        Check("flying above screen zero does not teleport the dragon", dragon.Position.Y == -310);
        dragon.Position = new Vector2(1100, -300);
        dragon.FlyHorizontally(10);
        Check("flying uses room width instead of screen width", dragon.Position.X == 1110);
        dragon.FlyVertically(-1000);
        Check("flying still stops at the actual room ceiling", dragon.Position.Y == world.Top);
        dragon.Position = new Vector2(200, -300);
        Vector2 origin = dragon.Position;
        for (int i = 0; i < 120; i++)
        {
            dragon.Update(new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(1.0 / 60)));
        }
        Check("airborne dragon moves and shoots near its target",
            Vector2.Distance(origin, dragon.Position) > 20 && projectiles.Projectiles.Count > 0);
        var data = LevelParser.Parse(File.ReadAllLines("3902 proj/Content/Levels/hazards-06.room")).Data;
        Check("mouse is placed on the bottom fighting floor", data.Enemies.Any(e =>
            e.Kind == EnemyKind.Beetle && e.Row == data.Rows - 2));
        CheckMousePursuit();
        Console.WriteLine("7 enemy room motion checks passed.");
    }

    private static void CheckMousePursuit()
    {
        IBlock[] floor = Enumerable.Range(0, 96)
            .Select(i => (IBlock)new Block(new Vector2(i * 10, 450), new StubSprite(), true)).ToArray();
        var projectiles = new ProjectileManager();
        var target = new Player(new Vector2(240, 370), floor, projectiles);
        EnemyConfiguration original = EntityFactory.CreateEnemyConfiguration(EnemyKind.Beetle);
        var mouse = new Enemy(new Vector2(100, 402), floor,
            new EnemyConfiguration(EnemyKind.Beetle, original.Stats,
                new ArmadilloGame.Behaviors.MousePursuitBehavior()), target, projectiles);
        bool jumped = false;
        for (int frame = 0; frame < 180; frame++)
        {
            mouse.Update(new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(1.0 / 60)));
            jumped |= mouse.Position.Y < 390;
        }
        Check("mouse pursues a nearby player along the ground", mouse.Position.X > 150);
        Check("mouse jumps during its pursuit", jumped);
    }
    private static void Check(string name, bool passed)
    {
        if (!passed)
        {
            throw new InvalidOperationException("FAIL: " + name);
        }
        Console.WriteLine("PASS: " + name);
    }
}
