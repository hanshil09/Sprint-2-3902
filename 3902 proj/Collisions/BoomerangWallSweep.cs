using System;
using Microsoft.Xna.Framework;

namespace ArmadilloGame.Collisions;

// Sweeps a projectile box to the first wall surface, including recovery from an embedded launch.
internal static class BoomerangWallSweep
{
    internal readonly record struct Hit(float Time, Vector2 Position, Vector2 Normal);

    public static Hit? Trace(Vector2 start, Vector2 end, Point size, Rectangle wall)
    {
        Vector2 step = end - start;
        if (start.X < wall.Right && start.X + size.X > wall.Left
            && start.Y < wall.Bottom && start.Y + size.Y > wall.Top)
        {
            Vector2 normal = -Vector2.UnitY;
            if (MathF.Abs(step.X) >= MathF.Abs(step.Y))
            {
                normal = -Vector2.UnitX;
                if (step.X < 0)
                {
                    normal = Vector2.UnitX;
                }
            }
            else if (step.Y < 0)
            {
                normal = Vector2.UnitY;
            }
            Vector2 contact = start;
            if (normal.X < 0)
            {
                contact.X = wall.Left - size.X;
            }
            else if (normal.X > 0)
            {
                contact.X = wall.Right;
            }
            else if (normal.Y < 0)
            {
                contact.Y = wall.Top - size.Y;
            }
            else
            {
                contact.Y = wall.Bottom;
            }
            return new Hit(0, contact, normal);
        }
        float enter = float.NegativeInfinity;
        float exit = float.PositiveInfinity;
        Vector2 surface = Vector2.Zero;
        if (!Clip(start.X, step.X, wall.Left - size.X, wall.Right, Vector2.UnitX, ref enter, ref exit, ref surface)
            || !Clip(start.Y, step.Y, wall.Top - size.Y, wall.Bottom, Vector2.UnitY, ref enter, ref exit, ref surface)
            || enter < 0 || enter > 1 || exit < enter)
        {
            return null;
        }
        return new Hit(enter, Vector2.Lerp(start, end, enter), Vector2.Normalize(surface));
    }

    private static bool Clip(float start, float distance, float minimum, float maximum, Vector2 axis,
        ref float enter, ref float exit, ref Vector2 normal)
    {
        if (MathF.Abs(distance) < 0.000001f)
        {
            return start > minimum && start < maximum;
        }
        float near = (minimum - start) / distance;
        float far = (maximum - start) / distance;
        Vector2 side = -axis;
        if (near > far)
        {
            (near, far) = (far, near);
            side = axis;
        }
        if (MathF.Abs(near - enter) < 0.00001f)
        {
            normal += side;
        }
        else if (near > enter)
        {
            enter = near;
            normal = side;
        }
        exit = MathF.Min(exit, far);
        return enter <= exit;
    }
}
