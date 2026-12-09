using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using static BossStageFixture;

internal static class BossStageChecks
{
    public static void Run()
    {
        CheckProgression();
        BossHealthPhaseChecks.Run();
        BossHazardChecks.Run();
        AscentRouteChecks.Run();
    }
    private static void CheckProgression()
    {
        var f = new BossStageFixture();
        BossStageFixture.Check("climbing space exists and six platforms begin missing", f.Level.WorldBounds.Top < -500
            && f.Level.ArenaPlatforms.Count == 6 && f.Level.ArenaPlatforms.All(p => !p.IsSolid));
        f.Tick(15);
        BossStageFixture.Check("time alone does not trigger barrels at full health", f.Encounter.Stage == EncounterStage.Diving);
        f.Boss.TakeDamage(6);
        f.Tick(0.02);
        BossStageFixture.Check("eighty percent health starts the barrel event", f.Boss.Health == 24
            && f.Encounter.Stage == EncounterStage.Barrels && !f.Boss.IsHidden);
        f.Tick(6.1);
        BossStageFixture.Check("barrels finish without triggering helpers above their threshold", f.Encounter.Stage == EncounterStage.Diving);
        f.Boss.TakeDamage(4);
        f.Tick(0.4);
        BossStageFixture.Check("helpers wait while health is above sixty-five percent", f.Encounter.Stage == EncounterStage.Diving);
        f.Boss.TakeDamage(1);
        f.Tick(0.02);
        var objects = new List<IGameObject>();
        f.Encounter.AddCollisionObjects(objects);
        BossStageFixture.Check("sixty-five percent threshold summons three small eagles", f.Encounter.Stage == EncounterStage.Helpers
            && objects.OfType<EagleHelper>().Count() == 3);
        f.Tick(7.1);
        BossStageFixture.Check("helper event finishes and resumes normal fighting", f.Encounter.Stage == EncounterStage.Diving);
        f.Tick(20);
        objects.Clear();
        f.Encounter.AddCollisionObjects(objects);
        BossStageFixture.Check("barrel and helper events do not repeat", f.Encounter.Stage == EncounterStage.Diving && objects.Count == 0);
        f.Boss.TakeDamage(100);
        BossStageFixture.Check("large hit cannot skip final half of fight", f.Boss.Health == 15 && !f.Boss.IsDefeated);
        f.Tick(0.02);
        BossStageFixture.Check("half health hides boss after both events", f.Encounter.Stage == EncounterStage.Ascending
            && f.Boss.IsHidden && f.Boss.Bounds.IsEmpty);
        f.Boss.TakeDamage(100);
        BossStageFixture.Check("hidden boss cannot take damage during climb", f.Boss.Health == 15);
        f.Tick(9);
        BossStageFixture.Check("climbing platforms appear and remain solid", f.Level.ArenaPlatforms.All(p => p.IsSolid));
        var summit = f.Level.ArenaPlatforms[^1];
        f.Player.Position = new Vector2(summit.Bounds.Center.X - f.Player.Width / 2f, summit.Position.Y - f.Player.Height);
        f.Tick(0.1);
        BossStageFixture.Check("summit brings boss back for final fight", f.Encounter.Stage == EncounterStage.Final
            && !f.Boss.IsHidden && f.Boss.MinimumHealth == 0);
        BossStageFixture.Check("beacon is on the supported upper ledge", f.Level.Goal.Bounds.Bottom == summit.Bounds.Top
            && summit.Bounds.Contains(f.Level.Goal.Bounds.Center.X, summit.Bounds.Top));
        f.Boss.TakeDamage(100);
        f.Tick(0.1);
        BossStageFixture.Check("defeat clears remaining projectiles", f.Boss.IsDefeated && f.Encounter.Stage == EncounterStage.Complete
            && f.Projectiles.Projectiles.Count == 0);
    }
}
