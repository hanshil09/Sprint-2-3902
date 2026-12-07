using ArmadilloGame.Collisions;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

internal static class BoomerangBounceChecks
{
    private static int passed;
    public static void Run()
    {
        var sprite = new StubSprite();
        var left = new Block(new Vector2(0, 50), sprite, true);
        var right = new Block(new Vector2(100, 50), sprite, true);
        int sounds = 0;
        var shot = new BoomerangProjectile(new Vector2(50, 50), Vector2.UnitX,
            () => new Vector2(55, 55), sprite, () => sounds++);
        IGameObject[] walls = { left, right };
        for (int frame = 0; frame < 100 && !shot.IsStuck; frame++)
        {
            Tick(shot, walls, 1.0 / 60);
            Check("flight remains clear of both walls", !shot.Bounds.Intersects(left.Bounds)
                && !shot.Bounds.Intersects(right.Bounds));
        }
        Check("four real bounces then fifth impact sticks", shot.BounceCount == 4 && shot.IsStuck && sounds == 5);
        Vector2 stuck = shot.Position;
        Tick(shot, walls, 10);
        Check("stuck projectile waits without expiring", shot.IsActive && shot.Position == stuck);
        shot.Recall();
        Check("recall releases a stuck projectile", shot.IsReturning && !shot.IsStuck);
        for (int frame = 0; frame < 60 && shot.IsActive; frame++)
        {
            Tick(shot, walls, 1.0 / 60);
        }
        Check("recalled projectile reaches its owner", !shot.IsActive);
        var embedded = New(new Vector2(95, 50), Vector2.UnitX);
        Tick(embedded, walls, 1.0 / 60);
        Check("embedded launch exits the wall with only one bounce",
            !embedded.Bounds.Intersects(right.Bounds) && embedded.BounceCount == 1 && !embedded.IsStuck);
        var free = New(new Vector2(50, 50), Vector2.UnitX);
        for (int frame = 0; frame < 60; frame++)
        {
            Tick(free, Array.Empty<IGameObject>(), 1.0 / 60);
        }
        Check("open flight lasts longer than the old 0.65 seconds", !free.IsReturning && free.Position.X > 450);
        for (int frame = 0; frame < 40; frame++)
        {
            Tick(free, Array.Empty<IGameObject>(), 1.0 / 60);
        }
        Check("unblocked flight still returns automatically", free.IsReturning);
        CheckFrameRates(walls);
        var corner = BoomerangWallSweep.Trace(Vector2.Zero, new Vector2(120, 120), new Point(10, 10),
            new Rectangle(100, 100, 32, 32));
        Check("diagonal corner has a two-axis reflection", corner.HasValue
            && corner.Value.Normal.X < 0 && corner.Value.Normal.Y < 0);
        var grazing = BoomerangWallSweep.Trace(new Vector2(20, 40), new Vector2(120, 40), new Point(10, 10),
            right.Bounds);
        Check("moving along a wall edge does not count as another impact", !grazing.HasValue);
        var recalled = New(new Vector2(110, 50), Vector2.UnitX);
        recalled.Recall();
        Tick(recalled, walls, 0.1);
        Check("recall passes through walls without counting impacts", recalled.IsReturning && recalled.BounceCount == 0);
        var enemy = new StubEnemy { Position = new Vector2(70, 50) };
        var ricochet = New(new Vector2(50, 50), Vector2.UnitX);
        Tick(ricochet, new IGameObject[] { enemy, right }, 0.2);
        Check("enemy is hit along the outbound path before the bounce", enemy.Hits > 0);
        var hidden = new StubEnemy { Position = new Vector2(120, 50) };
        var blocked = New(new Vector2(50, 50), Vector2.UnitX);
        Tick(blocked, new IGameObject[] { hidden, right }, 0.2);
        Check("wall prevents damage to an enemy behind it", hidden.Hits == 0);
        Console.WriteLine($"{passed} boomerang checks passed.");
    }
    private static void CheckFrameRates(IGameObject[] walls)
    {
        var coarse = New(new Vector2(50, 50), Vector2.UnitX);
        var fine = New(new Vector2(50, 50), Vector2.UnitX);
        Tick(coarse, walls, 0.4);
        for (int frame = 0; frame < 48; frame++)
        {
            Tick(fine, walls, 1.0 / 120);
        }
        Check("multiple bounces preserve remaining frame movement", coarse.BounceCount >= 2);
        Check("bounce position stays consistent across frame rates",
            coarse.BounceCount == fine.BounceCount && Vector2.Distance(coarse.Position, fine.Position) < 0.02f);
    }
    private static BoomerangProjectile New(Vector2 position, Vector2 direction) =>
        new(position, direction, () => new Vector2(55, 55), new StubSprite());
    private static void Tick(BoomerangProjectile shot, IGameObject[] objects, double seconds)
    {
        shot.Update(new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(seconds)));
        var collisions = new CollisionManager(960, 540);
        collisions.BuildTree(new List<IGameObject>(objects) { shot });
        collisions.DetectCollision();
    }
    private static void Check(string name, bool condition)
    {
        if (!condition)
        {
            throw new InvalidOperationException("FAIL: " + name);
        }
        passed++;
        Console.WriteLine("PASS: " + name);
    }
}
