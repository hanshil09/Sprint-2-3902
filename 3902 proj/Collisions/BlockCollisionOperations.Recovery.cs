using System;
using System.Collections.Generic;
using ArmadilloGame.Entities;
using Microsoft.Xna.Framework;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Collisions
{
    internal static partial class BlockCollisionOperations
    {
        public static Vector2 RecoverOverlap(Vector2 position, Point size, Rectangle room, IReadOnlyList<IBlock> blocks)
        {
            Rectangle body = new Rectangle((int)position.X, (int)position.Y, size.X, size.Y);
            if (room.Contains(body) && IsClear(body, blocks))
            {
                return position;
            }
            var occupied = new List<Rectangle>();
            foreach (IBlock block in blocks)
            {
                if (block.IsSolid)
                {
                    occupied.Add(block.Bounds);
                }
            }
            if (Core.LevelSpawnSearch.TryFind(position, size.X, size.Y, room, occupied, out Vector2 clear))
            {
                return clear;
            }
            return position;
        }

        private static bool IsClear(Rectangle body, IReadOnlyList<IBlock> blocks)
        {
            foreach (IBlock block in blocks)
            {
                if (IntersectsBlock(body, block))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IntersectsBlock(Rectangle bounds, IBlock block)
        {
            return block.IsSolid && bounds.Intersects(block.Bounds);
        }

        private static bool OverlapsHorizontally(float x, float width, Rectangle bounds) =>
            x + width > bounds.Left && x < bounds.Right;

        private static bool OverlapsVertically(float y, int height, Rectangle bounds) =>
            y + height > bounds.Top && y < bounds.Bottom;
    }
}
