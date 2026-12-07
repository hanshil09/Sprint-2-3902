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
        CheckImmediateHide(EncounterStage.Diving, false);
        CheckImmediateHide(EncounterStage.Barrels, false);
        CheckImmediateHide(EncounterStage.Helpers, false);
        CheckImmediateHide(EncounterStage.Diving, true);
        BossHazardChecks.Run();
        AscentRouteChecks.Run();
    }
    private static void CheckProgression()
    {
        var f = new BossStageFixture();
        BossStageFixture.Check("climbing space exists and six platforms begin missing", f.Level.WorldBounds.Top < -500
            && f.Level.ArenaPlatforms.Count == 6 && f.Level.ArenaPlatforms.All(p => !p.IsSolid));
        f.Tick(7.2);
        BossStageFixture.Check("full-health fight still changes from dives to barrels", f.Encounter.Stage == EncounterStage.Barrels
            && !f.Boss.IsHidden);
        f.Tick(6.1);
        var objects = new List<IGameObject>();
        f.Encounter.AddCollisionObjects(objects);
        BossStageFixture.Check("eagle helper phase summons exactly three helpers", f.Encounter.Stage == EncounterStage.Helpers
            && objects.OfType<EagleHelper>().Count() == 3);
        f.Boss.TakeDamage(100);
        BossStageFixture.Check("large hit cannot skip the second half of the encounter", f.Boss.Health == 15 && !f.Boss.IsDefeated);
        f.Tick(1.0 / 60);
        objects.Clear();
        f.Encounter.AddCollisionObjects(objects);
        BossStageFixture.Check("half-health transition hides boss and clears helpers", f.Encounter.Stage == EncounterStage.Ascending
            && f.Boss.IsHidden && f.Boss.Bounds.IsEmpty && objects.Count == 0);
        f.Boss.TakeDamage(100);
        BossStageFixture.Check("hidden boss cannot take damage during climb", f.Boss.Health == 15);
        f.Tick(9);
        BossStageFixture.Check("all climbing platforms become solid and remain available", f.Level.ArenaPlatforms.All(p => p.IsSolid));
        var summit = f.Level.ArenaPlatforms[^1];
        f.Player.Position = new Vector2(summit.Bounds.Center.X - f.Player.Width / 2f, summit.Position.Y - f.Player.Height);
        f.Tick(0.1);
        BossStageFixture.Check("reaching summit brings boss back and unlocks final health", f.Encounter.Stage == EncounterStage.Final
            && !f.Boss.IsHidden && f.Boss.MinimumHealth == 0 && f.Boss.FlightTop < 0);
        BossStageFixture.Check("beacon moves to supported upper ledge", f.Level.Goal.Bounds.Bottom == summit.Bounds.Top
            && summit.Bounds.Contains(f.Level.Goal.Bounds.Center.X, summit.Bounds.Top));
        f.Boss.TakeDamage(100);
        f.Tick(0.1);
        BossStageFixture.Check("final defeat ends encounter and clears active projectiles", f.Boss.IsDefeated
            && f.Encounter.Stage == EncounterStage.Complete && f.Projectiles.Projectiles.Count == 0);
    }
    private static void CheckImmediateHide(EncounterStage startingStage, bool frozen)
    {
        var f = new BossStageFixture();
        if (startingStage == EncounterStage.Barrels)
        {
            f.Tick(7.2);
        }
        else if (startingStage == EncounterStage.Helpers)
        {
            f.Tick(13.3);
        }
        BossStageFixture.Check("half-health test starts in " + startingStage, f.Encounter.Stage == startingStage);
        f.Boss.TakeDamage(15);
        if (frozen)
        {
            f.Boss.Freeze();
        }
        f.Encounter.Update(Step(1.0 / 60));
        var objects = new List<IGameObject>();
        f.Encounter.AddCollisionObjects(objects);
        BossStageFixture.Check("half health immediately hides eagle from " + startingStage + "; frozen=" + frozen,
            f.Boss.IsHidden && f.Boss.Bounds.IsEmpty && f.Encounter.Stage == EncounterStage.Ascending
            && objects.Count == 0 && f.Projectiles.Projectiles.Count == 0
            && f.Level.ArenaPlatforms[0].IsRevealing);
    }

}
