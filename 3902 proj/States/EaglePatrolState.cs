using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.States;

internal sealed class EaglePatrolState : IBossState
{
    private const double PatrolSeconds = 2;
    private readonly Boss boss;
    private double timer;
    private bool fired;
    private readonly Vector2 perch;

    public EaglePatrolState(Boss boss)
    {
        this.boss = boss;
        float x = boss.Configuration.PatrolRight;
        if (boss.Position.X > boss.TargetCenter.X)
        {
            x = boss.Configuration.PatrolLeft;
        }
        perch = new Vector2(x, boss.FlightTop);
        boss.SetPose(BossPose.Idle);
    }
    public void Update(GameTime time)
    {
        double elapsed = time.ElapsedGameTime.TotalSeconds;
        timer += elapsed;
        boss.MoveToward(perch, boss.Configuration.ReturnSpeed, (float)elapsed);
        if (!fired && timer >= PatrolSeconds / 2)
        {
            fired = true;
            boss.FireAtTarget(-18, 0, 18);
        }
        if (timer >= PatrolSeconds)
        {
            int dives = 1;
            if (boss.IsEnraged)
            {
                dives = 2;
            }
            boss.State = new EagleWarningState(boss, dives);
        }
    }
}
