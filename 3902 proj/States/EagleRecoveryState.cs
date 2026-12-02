using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.States;

// The eagle pauses near the platforms so the player has a clear attack window.
internal sealed class EagleRecoveryState : IBossState
{
    private const double RecoverySeconds = 0.85;
    private readonly Boss boss;
    private readonly int remainingDives;
    private double timer;

    public EagleRecoveryState(Boss boss, int remainingDives)
    {
        this.boss = boss;
        this.remainingDives = remainingDives;
        boss.SetPose(BossPose.Idle);
        if (remainingDives == 0)
        {
            boss.FireAtTarget(-24, -12, 0, 12, 24);
        }
    }
    public void Update(GameTime time)
    {
        timer += time.ElapsedGameTime.TotalSeconds;
        if (timer < RecoverySeconds)
        {
            return;
        }
        if (remainingDives > 0)
        {
            boss.State = new EagleWarningState(boss, remainingDives);
        }
        else
        {
            boss.State = new EaglePatrolState(boss);
        }
    }
}
