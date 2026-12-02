using System;
using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.States;

// Locks the target before diving, leaving time to dodge. Every second dive warns again.
internal sealed class EagleWarningState : IBossState
{
    private readonly Boss boss;
    private readonly int remainingDives;
    private double timer;

    public EagleWarningState(Boss boss, int remainingDives)
    {
        this.boss = boss;
        this.remainingDives = remainingDives;
        BossConfiguration settings = boss.Configuration;
        Vector2 target = boss.TargetCenter - new Vector2(settings.Size / 2f);
        Destination = new Vector2(Math.Clamp(target.X, settings.MinimumX, settings.MaximumX),
            Math.Clamp(target.Y, boss.FlightTop, boss.FlightBottom));
        boss.SetPose(BossPose.Attack);
    }
    public Vector2 Destination { get; }
    public void Update(GameTime time)
    {
        timer += time.ElapsedGameTime.TotalSeconds;
        if (timer >= boss.Configuration.WarningSeconds)
        {
            boss.State = new EagleSwoopState(boss, Destination, remainingDives);
        }
    }
}
