using Microsoft.Xna.Framework;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;

namespace ArmadilloGame.States;

// Encounter hazards own this pause; the eagle remains available to attack when visible.
internal sealed class EagleGuardState : IBossState
{
    public EagleGuardState(Boss boss)
    {
        boss.SetPose(BossPose.Idle);
    }
    public void Update(GameTime gameTime) { }
}
