using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

internal static class BoomerangCrateChecks
{
    public static void Run()
    {
        foreach (ItemKind kind in new[] { ItemKind.HealthCell, ItemKind.Energon, ItemKind.PistolAmmo,
            ItemKind.ShotgunAmmo, ItemKind.Key, ItemKind.ShotgunCall })
        {
            var crate = new SupplyCrate(new Vector2(100, 50), new StubSprite(), kind, "test");
            BoomerangProjectile shot = Throw(crate);
            Check("boomerang breaks shootable " + kind + " crate", crate.IsDestroyed && !crate.IsSolid);
            Check("destroyed crate releases its reward only once", crate.TryReleaseItem(out ItemKind reward)
                && reward == kind && !crate.TryReleaseItem(out _));
            Check("boomerang continues through a destroyed crate", shot.Position.X > crate.Bounds.Right
                && shot.BounceCount == 0 && !shot.IsStuck);
        }
        var ballCrate = new SupplyCrate(new Vector2(100, 50), new StubSprite(), ItemKind.BombPack,
            "ball", requiresMorphBall: true);
        var reinforced = new SupplyCrate(new Vector2(100, 50), new StubSprite(), ItemKind.Energon,
            "reinforced", reinforced: true);
        foreach (SupplyCrate crate in new[] { ballCrate, reinforced })
        {
            var shot = Throw(crate);
            Check("ball-only crate resists the boomerang", crate.IsSolid && !crate.IsDestroyed && shot.BounceCount == 1);
        }
        Console.WriteLine("Boomerang crate checks passed.");
    }
    private static BoomerangProjectile Throw(IBlock crate)
    {
        var shot = new BoomerangProjectile(new Vector2(50, 50), Vector2.UnitX,
            () => new Vector2(55, 55), new StubSprite());
        shot.Update(new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(0.2)));
        shot.ResolveFlight(new IGameObject[] { crate });
        return shot;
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
