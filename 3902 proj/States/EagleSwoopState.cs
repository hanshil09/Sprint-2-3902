using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.States;

internal sealed class EagleSwoopState : IBossState
{
    private readonly Boss boss;
    private readonly Vector2 destination;
    private readonly int remainingDives;

    public EagleSwoopState(Boss boss, Vector2 destination, int remainingDives)
    {
        this.boss = boss;
        boss.SetPose(BossPose.Dive);
        this.destination = destination;
        this.remainingDives = remainingDives;
    }
    public void Update(GameTime time)
    {
        float speed = boss.Configuration.ChargeSpeed;
        if (boss.IsEnraged)
        {
            speed = boss.Configuration.EnragedChargeSpeed;
        }
        if (boss.MoveToward(destination, speed, (float)time.ElapsedGameTime.TotalSeconds))
        {
            boss.State = new EagleRecoveryState(boss, remainingDives - 1);
        }
    }
}
