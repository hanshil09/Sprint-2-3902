using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using static BossStageFixture;

internal static class BossHazardChecks
{
    public static void Run()
    {
        var target = new StubPlayer { Position = new Vector2(300, 300) };
        var shots = new ProjectileManager();
        var rain = new BarrelRain(shots, new Rectangle(0, -580, 960, 1120));
        float lockedX = target.Center.X;
        rain.Update(Step(0.01), true, target);
        BossStageFixture.Check("barrel wave shows markers before spawning projectiles", rain.WarningCount == 2 && shots.Projectiles.Count == 0);
        target.Position += new Vector2(200, 0);
        rain.Update(Step(0.91), true, target);
        BossStageFixture.Check("barrels use their warned positions instead of chasing", shots.Projectiles.Count == 2
            && Math.Abs(shots.Projectiles[0].Bounds.Center.X - lockedX) < 2);
        float before = shots.Projectiles[0].Position.Y;
        shots.Update(Step(0.1));
        BossStageFixture.Check("burning barrels fall downward", shots.Projectiles[0].Position.Y > before);
        rain.Clear();
        BossStageFixture.Check("clearing wave removes warnings and deactivates barrels", rain.WarningCount == 0
            && shots.Projectiles.All(p => !p.IsActive));
        var crow = new EagleHelper(new Vector2(100, 100), target, Array.Empty<IBlock>());
        BossStageFixture.Check("eagle helper arrival has a harmless warning", crow.Bounds.IsEmpty);
        crow.Update(Step(0.9));
        var position = crow.Position;
        var ice = new IceProjectile(Vector2.Zero, Vector2.UnitX, false, false, new BossTestSprite(8));
        ice.HitEnemy(crow);
        crow.Update(Step(1));
        BossStageFixture.Check("ice can freeze eagle helpers", crow.Position == position && !ice.IsActive);
        crow.TakeDamage(2);
        BossStageFixture.Check("helper can be defeated by normal damage", crow.IsDestroyed && crow.Bounds.IsEmpty);
        var f = new BossStageFixture();
        var platform = new AppearingPlatform(f.Player.Position + new Vector2(0, 20), 192);
        platform.Protect(f.Player);
        platform.Reveal();
        platform.Update(Step(2));
        BossStageFixture.Check("platform cannot appear inside player", !platform.IsSolid);
        f.Player.Position += new Vector2(0, 200);
        platform.Update(Step(0.01));
        platform.Update(Step(30));
        BossStageFixture.Check("platform appears once clear and stays solid", platform.IsSolid);
    }
}
