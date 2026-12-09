using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

internal static class BossHealthPhaseChecks
{
    public static void Run()
    {
        foreach (int damageBefore in new[] { 0, 6, 11 })
        {
            var f = new BossStageFixture();
            if (damageBefore > 0)
            {
                f.Boss.TakeDamage(damageBefore);
                f.Tick(0.4);
            }
            f.Boss.TakeDamage(100);
            f.Tick(0.02);
            BossStageFixture.Check("half health interrupts stage " + damageBefore,
                f.Encounter.Stage == EncounterStage.Ascending && f.Boss.IsHidden
                && f.Boss.Bounds.IsEmpty && f.Boss.Health == 15);
            var objects = new List<IGameObject>();
            f.Encounter.AddCollisionObjects(objects);
            BossStageFixture.Check("climb clears helper and projectile attacks " + damageBefore,
                objects.Count == 0 && f.Projectiles.Projectiles.Count == 0);
            f.Boss.TakeDamage(100);
            BossStageFixture.Check("hidden eagle cannot be damaged " + damageBefore, f.Boss.Health == 15);
        }
        var frozen = new BossStageFixture();
        frozen.Boss.TakeDamage(100);
        frozen.Boss.Freeze();
        frozen.Tick(0.02);
        BossStageFixture.Check("half health hides eagle even while frozen",
            frozen.Boss.IsHidden && frozen.Encounter.Stage == EncounterStage.Ascending);
    }
}
