using System;
using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;

namespace ArmadilloGame.Behaviors;

// Airborne guards patrol and approach nearby players instead of hovering in one spot.
internal sealed class SentinelFlight
{
    private const float Speed = 65;
    private float elapsed;
    private int direction = -1;

    public void Update(Enemy enemy, float seconds)
    {
        elapsed += seconds;
        float desiredY = enemy.Home.Y + MathF.Sin(elapsed * 2) * 40;
        if (enemy.CanSeeTarget(enemy.Stats.SightRange, 320))
        {
            direction = enemy.DirectionToTarget;
            desiredY = enemy.TargetCenter.Y - 90;
        }
        else if (enemy.Position.X <= enemy.Home.X - 110)
        {
            direction = 1;
        }
        else if (enemy.Position.X >= enemy.Home.X + 110)
        {
            direction = -1;
        }
        enemy.Face(direction);
        if (enemy.FlyHorizontally(direction * Speed * seconds))
        {
            direction = -direction;
        }
        desiredY = MathHelper.Clamp(desiredY, enemy.WorldBounds.Top + 16,
            enemy.WorldBounds.Bottom - enemy.Height - 16);
        enemy.FlyVertically(MathHelper.Clamp(desiredY - enemy.Position.Y, -Speed * seconds, Speed * seconds));
    }
}
