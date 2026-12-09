using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using static BossStageFixture;

internal static class BossHealthPhaseChecks
{
    public static void Run()
    {
        var f = new BossStageFixture();
        f.Boss.TakeDamage(100);
        f.Tick(0.02);
        BossStageFixture.Check("large hit queues barrels before helpers and climb", f.Encounter.Stage == EncounterStage.Barrels
            && !f.Boss.IsHidden && f.Boss.Health == 15);
        f.Tick(5.5);
        BossStageFixture.Check("queued barrel phase receives its full duration", f.Encounter.Stage == EncounterStage.Barrels);
        f.Tick(0.7);
        var objects = new List<IGameObject>();
        f.Encounter.AddCollisionObjects(objects);
        BossStageFixture.Check("queued helper wave appears instead of being skipped", f.Encounter.Stage == EncounterStage.Helpers
            && objects.OfType<EagleHelper>().Count() == 3 && !f.Boss.IsHidden);
        f.Tick(6);
        BossStageFixture.Check("climb waits for helper phase to finish", f.Encounter.Stage == EncounterStage.Helpers && !f.Boss.IsHidden);
        f.Tick(1.2);
        objects.Clear();
        f.Encounter.AddCollisionObjects(objects);
        BossStageFixture.Check("queued climb starts after helpers and clears the wave", f.Encounter.Stage == EncounterStage.Ascending
            && f.Boss.IsHidden && objects.Count == 0 && f.Projectiles.Projectiles.Count == 0);
        var frozen = new BossStageFixture();
        frozen.Boss.TakeDamage(100);
        frozen.Boss.Freeze();
        frozen.Tick(0.02);
        BossStageFixture.Check("freeze cannot bypass queued events into the climb", frozen.Encounter.Stage == EncounterStage.Diving
            && !frozen.Boss.IsHidden);
        frozen.Tick(6);
        BossStageFixture.Check("health-triggered events resume after freeze", frozen.Encounter.Stage == EncounterStage.Barrels);
    }
}
