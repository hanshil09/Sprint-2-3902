using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace ArmadilloGame.Core;

internal static class LevelSpawnSearch
{
    // Nearest free position, considering the requested position and obstacle edges.
    public static Vector2 Find(Vector2 requested, int width, int height, Rectangle roomBounds,
        IReadOnlyList<Rectangle> occupied)
    {
        if (TryFind(requested, width, height, roomBounds, occupied, out Vector2 position))
        {
            return position;
        }
        throw new InvalidOperationException("The level has no non-overlapping spawn position for an entity.");
    }

    // Like Find, but reports failure instead of throwing so callers can fall back.
    public static bool TryFind(Vector2 requested, int width, int height, Rectangle roomBounds,
        IReadOnlyList<Rectangle> occupied, out Vector2 position)
    {
        position = Vector2.Zero;
        if (roomBounds.Width < width || roomBounds.Height < height)
        {
            return false;
        }
        float requestedX = MathHelper.Clamp(requested.X, roomBounds.Left, roomBounds.Right - width);
        float requestedY = MathHelper.Clamp(requested.Y, roomBounds.Top, roomBounds.Bottom - height);
        Rectangle requestedBounds = new Rectangle((int)requestedX, (int)requestedY, width, height);
        if (roomBounds.Contains(requestedBounds) && !Overlaps(requestedBounds, occupied))
        {
            position = new Vector2(requestedX, requestedY);
            return true;
        }
        var xs = new SortedSet<float> { requestedX, roomBounds.Left, roomBounds.Right - width };
        var ys = new SortedSet<float> { requestedY, roomBounds.Top, roomBounds.Bottom - height };
        foreach (Rectangle obstacle in occupied)
        {
            xs.Add(MathHelper.Clamp(obstacle.Left - width, roomBounds.Left, roomBounds.Right - width));
            xs.Add(MathHelper.Clamp(obstacle.Right, roomBounds.Left, roomBounds.Right - width));
            ys.Add(MathHelper.Clamp(obstacle.Top - height, roomBounds.Top, roomBounds.Bottom - height));
            ys.Add(MathHelper.Clamp(obstacle.Bottom, roomBounds.Top, roomBounds.Bottom - height));
        }
        float bestDistance = float.MaxValue;
        Vector2? best = null;
        foreach (float y in ys)
        {
            foreach (float x in xs)
            {
                Rectangle candidate = new Rectangle((int)x, (int)y, width, height);
                float distance = Vector2.DistanceSquared(new Vector2(x, y), requested);
                if (distance < bestDistance && roomBounds.Contains(candidate) && !Overlaps(candidate, occupied))
                {
                    bestDistance = distance;
                    best = new Vector2(x, y);
                }
            }
        }
        position = best ?? Vector2.Zero;
        return best.HasValue;
    }

    private static bool Overlaps(Rectangle candidate, IReadOnlyList<Rectangle> occupied)
    {
        foreach (Rectangle bounds in occupied)
        {
            if (candidate.Intersects(bounds))
            {
                return true;
            }
        }

        return false;
    }
}
