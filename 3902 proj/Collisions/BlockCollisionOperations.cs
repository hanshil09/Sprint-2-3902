using System;
using System.Collections.Generic;
using ArmadilloGame.Entities;
using Microsoft.Xna.Framework;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Collisions
{
    internal static partial class BlockCollisionOperations
    {
        public static bool TryGetBounds(IGameObject gameObject, out Rectangle bounds)
        {
            if (gameObject is IBlock block)
            {
                bounds = block.Bounds;
                return block.IsSolid || block is Block hazard && hazard.IsHazard;
            }
            bounds = Rectangle.Empty;
            return false;
        }

        public static bool StopsProjectileTraversal(IGameObject target, IProjectile projectile) =>
            target is IBlock { IsSolid: true } && projectile is not Bomb
            && projectile is not MolotovProjectile { IsBurning: true }
            && projectile is not BoomerangProjectile { IsReturning: true };

        public static Vector2 MoveHorizontally(Vector2 position, int width, int height, float distance,
            float minimumX, float maximumX, IReadOnlyList<IBlock> blocks) =>
            MoveHorizontally(position, width, height, distance, minimumX, maximumX, blocks, out _);

        public static Vector2 MoveHorizontally(Vector2 position, int width, int height, float distance,
            float minimumX, float maximumX, IReadOnlyList<IBlock> blocks, out IBlock hitBlock)
        {
            float startX = position.X;
            float desiredX = MathHelper.Clamp(startX + distance, minimumX, maximumX);
            float resolvedX = desiredX;
            hitBlock = null;
            foreach (IBlock block in blocks)
            {
                Rectangle bounds = block.Bounds;
                if (!block.IsSolid || !OverlapsVertically(position.Y, height, bounds))
                {
                    continue;
                }

                if (distance > 0 && startX + width <= bounds.Left && resolvedX + width > bounds.Left)
                {
                    resolvedX = bounds.Left - width;
                    hitBlock = block;
                }
                else if (distance < 0 && startX >= bounds.Right && resolvedX < bounds.Right)
                {
                    resolvedX = bounds.Right;
                    hitBlock = block;
                }
            }
            position.X = MathHelper.Clamp(resolvedX, minimumX, maximumX);
            return position;
        }

    }
}
