using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;

namespace ArmadilloGame.Behaviors;

// A ground pursuer that reuses ledge checks, jumping, and wall collision.
internal sealed class MousePursuitBehavior : GroundBehavior
{
    private const float JumpSpeed = 460;
    private const float VerticalSight = 180;
    private const float StopDistance = 28;
    private double jumpCooldown;
    private float airSpeed;

    public override void Update(Enemy enemy, GameTime time)
    {
        float seconds = (float)time.ElapsedGameTime.TotalSeconds;
        jumpCooldown -= seconds;
        bool chasing = enemy.CanSeeTarget(enemy.Stats.SightRange, VerticalSight);
        if (!enemy.IsOnGround)
        {
            enemy.MoveBy(airSpeed * seconds);
        }
        else if (chasing)
        {
            int direction = enemy.DirectionToTarget;
            enemy.Face(direction);
            bool moving = enemy.HorizontalDistanceToTarget > StopDistance;
            bool clear = true;
            Vector2 before = enemy.Position;
            if (moving)
            {
                clear = WalkSafely(enemy, direction, enemy.Stats.MovementSpeed, time);
                clear = clear && (enemy.Position - before).LengthSquared() > 0.01f;
            }
            bool targetAbove = enemy.TargetCenter.Y < enemy.Center.Y - 32;
            if (jumpCooldown <= 0 && (!clear || targetAbove || enemy.HorizontalDistanceToTarget < 140))
            {
                airSpeed = 0;
                if (moving)
                {
                    airSpeed = direction * enemy.Stats.MovementSpeed;
                }
                enemy.Jump(JumpSpeed);
                jumpCooldown = enemy.Stats.CooldownSeconds;
            }
        }
        else
        {
            airSpeed = 0;
            Patrol(enemy, time);
        }
        enemy.ApplyGravity(time);
    }
}
