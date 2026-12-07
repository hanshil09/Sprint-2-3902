using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using ArmadilloGame.States;

namespace ArmadilloGame.Core;

// Orchestrates stages; each hazard and the climb keep their own rules and lifetime.
internal sealed class EagleEncounter
{
    private const double DiveSeconds = 7;
    private const double BarrelSeconds = 6;
    private const double HelperSeconds = 7;
    private readonly Boss boss;
    private readonly IProjectileManager projectiles;
    private readonly IPlayer player;
    private readonly BarrelRain barrels;
    private readonly EagleFlock flock;
    private readonly EagleAscent ascent;
    private double timer;

    public EagleEncounter(Boss boss, Level level, IPlayer player, IProjectileManager projectiles)
    {
        this.boss = boss;
        this.projectiles = projectiles;
        this.player = player;
        barrels = new BarrelRain(projectiles, level.WorldBounds);
        flock = new EagleFlock(level, player);
        ascent = new EagleAscent(boss, level, player);
    }
    public EncounterStage Stage { get; private set; }
    public string Instruction
    {
        get
        {
            return Stage switch
            {
                EncounterStage.Barrels => "DODGE THE MARKED BARREL DROPS",
                EncounterStage.Helpers => "CLEAR THE SMALL EAGLES - ATTACK THE EAGLE",
                EncounterStage.Ascending => "CLIMB THE APPEARING LEDGES - J BOOST",
                EncounterStage.Final => "FINAL FIGHT - DODGE THE DOUBLE DIVE",
                EncounterStage.Complete => "FIRE OUT - REACH THE UPPER BEACON",
                _ => "DODGE THE DIVE - ATTACK AFTERWARD"
            };
        }
    }
    public void Update(GameTime time)
    {
        if (boss.IsDefeated)
        {
            if (Stage != EncounterStage.Complete)
            {
                barrels.Clear();
                projectiles.Clear();
                flock.Clear();
                ascent.Finish();
                Stage = EncounterStage.Complete;
            }
            return;
        }
        flock.Update(time);
        ascent.Update(time);
        if (ascent.HasStarted)
        {
            if (Stage != EncounterStage.Ascending && Stage != EncounterStage.Final)
            {
                barrels.Clear();
                projectiles.Clear();
                flock.Clear();
            }
            Stage = EncounterStage.Ascending;
            if (ascent.ReachedSummit)
            {
                Stage = EncounterStage.Final;
            }
            return;
        }
        if (boss.IsFrozen)
        {
            return;
        }
        timer += time.ElapsedGameTime.TotalSeconds;
        barrels.Update(time, Stage == EncounterStage.Barrels, player);
        if (Stage == EncounterStage.Diving && timer >= DiveSeconds)
        {
            Stage = EncounterStage.Barrels;
            boss.State = new EagleGuardState(boss);
            timer = 0;
        }
        else if (Stage == EncounterStage.Barrels && timer >= BarrelSeconds)
        {
            barrels.Clear();
            flock.Summon();
            Stage = EncounterStage.Helpers;
            timer = 0;
        }
        else if (Stage == EncounterStage.Helpers && timer >= HelperSeconds)
        {
            flock.Clear();
            Stage = EncounterStage.Diving;
            boss.State = new EaglePatrolState(boss);
            timer = 0;
        }
    }
    public void AddCollisionObjects(List<IGameObject> objects) => flock.AddCollisionObjects(objects);
    public void Draw(SpriteBatch batch)
    {
        barrels.Draw(batch);
        flock.Draw(batch);
    }
}
