using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

internal static class CrateColorRuleChecks
{
    public static void Run()
    {
        foreach (string weapon in new[] { "pistol", "shotgun", "boomerang", "molotov" })
        {
            var red = Crate(false);
            Attack(weapon, red);
            Check(weapon + " breaks a red crate", red.IsDestroyed && !red.IsSolid);
            var green = Crate(true);
            Attack(weapon, green);
            Check(weapon + " cannot break a green crate", !green.IsDestroyed && green.IsSolid);
        }
        var redRoll = Crate(false);
        Check("ball cannot break red crates", !redRoll.TryBreakFromRoll() && redRoll.IsSolid);
        foreach (Block green in new Block[] { Crate(true),
            new Block(new Vector2(100, 50), new StubSprite(), true, BlockKind.MorphBallCrate),
            new SupplyCrate(new Vector2(100, 50), new StubSprite(), ItemKind.Energon, reinforced: true) })
        {
            Check("ball breaks every green crate type", green.TryBreakFromRoll() && green.IsDestroyed);
        }
        foreach (bool ballOnly in new[] { false, true })
        {
            var crate = Crate(ballOnly);
            var bomb = new Bomb(crate.Position, new StubSprite(), gravity: 0, createExplosion: () => new StubSprite());
            bomb.Update(Step(1.21));
            BlockContact.HandleProjectileImpact(bomb, crate.Bounds, crate);
            Check("explosion respects red/green rules", crate.IsDestroyed != ballOnly);
        }
        var parsed = LevelParser.Parse(File.ReadAllLines("3902 proj/Content/Levels/crates-05.room"));
        var level = new Level(parsed.Data, new Random(1));
        var crates = level.Blocks.OfType<Block>().Where(b => b.Kind is BlockKind.Crate
            or BlockKind.MorphBallCrate or BlockKind.ReinforcedCrate).ToArray();
        Check("foggy maze has only ball-breakable crates", crates.Length > 0
            && crates.All(b => b.Kind != BlockKind.Crate));
        foreach (Block crate in crates)
        {
            Check("every maze crate breaks by rolling", crate.TryBreakFromRoll());
        }
        level.Update(Step(0.02));
        Check("maze still releases its original rewards", level.Items.OfType<ResourcePickup>()
            .Any(p => p.Kind == ItemKind.PistolAmmo) && level.Items.OfType<ResourcePickup>()
            .Any(p => p.Kind == ItemKind.ShotgunAmmo));
        Console.WriteLine("Crate color rule checks passed.");
    }
    private static SupplyCrate Crate(bool ballOnly) =>
        new(new Vector2(100, 50), new StubSprite(), ItemKind.HealthCell, "test", requiresMorphBall: ballOnly);
    private static GameTime Step(double seconds) => new(TimeSpan.Zero, TimeSpan.FromSeconds(seconds));
    private static void Attack(string kind, IBlock crate)
    {
        if (kind == "boomerang")
        {
            var shot = new BoomerangProjectile(new Vector2(50, 50), Vector2.UnitX, () => Vector2.Zero, new StubSprite());
            shot.Update(Step(0.2));
            shot.ResolveFlight(new IGameObject[] { crate });
        }
        else if (kind == "molotov")
        {
            new MolotovProjectile(Vector2.Zero, Vector2.UnitX, new StubSprite(), new[] { crate }, 0, null).HitSolid(crate);
        }
        else
        {
            new EnergyProjectile(Vector2.Zero, Vector2.UnitX, false, false, new StubSprite()).HitSolid(crate);
        }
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
