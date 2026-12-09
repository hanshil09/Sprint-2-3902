using Microsoft.Xna.Framework;
using ArmadilloGame.States;

namespace ArmadilloGame.Core;

internal sealed partial class EagleEncounter
{
    private bool barrelsFinished;
    private bool helpersFinished;

    // Complete an active wave before considering the next crossed health threshold.
    private void UpdateHealthStages(GameTime time)
    {
        barrels.Update(time, Stage == EncounterStage.Barrels, player);
        if (Stage == EncounterStage.Barrels || Stage == EncounterStage.Helpers)
        {
            timer += time.ElapsedGameTime.TotalSeconds;
            if (Stage == EncounterStage.Barrels && timer >= BarrelSeconds)
            {
                barrels.Clear();
                barrelsFinished = true;
                ResumeDiving();
            }
            else if (Stage == EncounterStage.Helpers && timer >= HelperSeconds)
            {
                flock.Clear();
                helpersFinished = true;
                ResumeDiving();
            }
            return;
        }
        if (!barrelsFinished && AtHealthPercent(80))
        {
            Stage = EncounterStage.Barrels;
            boss.State = new EagleGuardState(boss);
            timer = 0;
        }
        else if (barrelsFinished && !helpersFinished && AtHealthPercent(65))
        {
            flock.Summon();
            Stage = EncounterStage.Helpers;
            timer = 0;
        }
    }

    private bool AtHealthPercent(int percent) =>
        (long)boss.Health * 100 <= (long)boss.Configuration.MaximumHealth * percent;

    private void ResumeDiving()
    {
        Stage = EncounterStage.Diving;
        boss.State = new EaglePatrolState(boss);
        timer = 0;
    }
}
