using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Collisions;

internal static class MovingPlatformCollision
{
    public static Vector2 ResolvePlayerPosition(Vector2 position, Point size, Rectangle room,
        IReadOnlyList<IBlock> blocks, IBlock support)
    {
        IBlock carriedBy = null;
        if (support is MovingPlatform riderPlatform && riderPlatform.Delta != Vector2.Zero
            && WasStandingOn(position, size, riderPlatform))
        {
            carriedBy = riderPlatform;
            Vector2 carry = riderPlatform.Delta;
            if (carry.Y != 0)
            {
                carry.Y = riderPlatform.Bounds.Top - size.Y - position.Y;
            }

            position = ApplyMovement(position, size, room, blocks, riderPlatform, carry);
        }

        foreach (IBlock block in blocks)
        {
            if (block is MovingPlatform platform && platform != carriedBy && platform.Delta != Vector2.Zero
                && PlayerBounds(position, size).Intersects(Rectangle.Union(platform.Bounds, PreviousBounds(platform))))
            {
                position = ApplyMovement(position, size, room, blocks, platform, PushDistance(position, size, platform));
            }
        }

        return position;
    }

    private static Rectangle PreviousBounds(MovingPlatform platform)
    {
        Rectangle bounds = platform.Bounds;
        bounds.Offset(-(int)platform.Delta.X, -(int)platform.Delta.Y);
        return bounds;
    }

    private static bool WasStandingOn(Vector2 position, Point size, MovingPlatform platform)
    {
        Rectangle before = PreviousBounds(platform);
        return System.Math.Abs(position.Y + size.Y - before.Top) <= 2
            && position.X < before.Right && position.X + size.X > before.Left;
    }

    private static Vector2 ApplyMovement(Vector2 position, Point size, Rectangle room,
        IReadOnlyList<IBlock> blocks, MovingPlatform platform, Vector2 distance)
    {
        var obstacles = new List<IBlock>();
        foreach (IBlock block in blocks)
        {
            if (block != platform)
            {
                obstacles.Add(block);
            }
        }
        Vector2 moved = BlockCollisionOperations.MoveHorizontally(position, size.X, size.Y,
            distance.X, room.Left, room.Right - size.X, obstacles);
        moved = BlockCollisionOperations.MoveVertically(moved, size.X, size.Y,
            distance.Y, room.Top, room.Bottom - size.Y, obstacles);

        if (PlayerBounds(moved, size).Intersects(platform.Bounds))
        {
            platform.UndoMovement();
            return position;
        }

        return moved;
    }

    private static Vector2 PushDistance(Vector2 position, Point size, MovingPlatform platform)
    {
        Rectangle bounds = platform.Bounds;
        if (platform.Delta.X > 0)
        {
            return new Vector2(bounds.Right - position.X, 0);
        }
        if (platform.Delta.X < 0)
        {
            return new Vector2(bounds.Left - size.X - position.X, 0);
        }
        if (platform.Delta.Y > 0)
        {
            return new Vector2(0, bounds.Bottom - position.Y);
        }

        return new Vector2(0, bounds.Top - size.Y - position.Y);
    }

    private static Rectangle PlayerBounds(Vector2 position, Point size) =>
        new Rectangle((int)position.X, (int)position.Y, size.X, size.Y);
}
