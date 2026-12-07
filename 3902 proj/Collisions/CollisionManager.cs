using System;
using System.Collections.Generic;
using Collisions;
using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Collisions
{
    internal class CollisionManager
    {
        public const float PlayerFootInset = BlockCollision.PlayerFootInset;
        //public const int EnemyLedgeInset = BlockCollision.EnemyLedgeInset;

        private readonly Action damagePlayer;
        private readonly Action<Door> enterDoor;
        private Rectangle worldBounds;
        public Rectangle WorldBounds => worldBounds;
        private readonly BlockCollision blockCollision;
        private List<IGameObject> objects = new List<IGameObject>();
        private readonly RollHitTracker rollHits = new RollHitTracker();

        public CollisionManager(int maxWidth, int maxHeight, Action damagePlayer = null, Action<Door> enterDoor = null)
        {
            this.damagePlayer = damagePlayer;
            this.enterDoor = enterDoor;
            worldBounds = new Rectangle(0, 0, maxWidth, maxHeight);
            blockCollision = new BlockCollision(worldBounds);
        }

        // Switches the collision world to a new room's bounds so each level can be any size or shape.
        public void SetWorldBounds(Rectangle bounds)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bounds.Width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bounds.Height);
            worldBounds = bounds;
            blockCollision.SetWorldBounds(bounds);
        }

        public void SetBlocks(IGameObject gameObject, IReadOnlyList<IBlock> blocks, float footInset = 0) =>
            blockCollision.SetBlocks(gameObject, blocks, footInset);

        public bool IsOnGround(IGameObject gameObject) => blockCollision.IsOnGround(gameObject);

        public bool IsSpaceAvailable(IGameObject gameObject, Rectangle bounds) =>
            worldBounds.Contains(bounds) && blockCollision.IsSpaceAvailable(gameObject, bounds);

        public bool TryGroundedJump(IGameObject gameObject, Physics physics, float speed) =>
            blockCollision.TryGroundedJump(gameObject, physics, speed);

        public void Launch(IGameObject gameObject, Physics physics, float speed) =>
            blockCollision.Launch(gameObject, physics, speed);

        public Vector2 ApplyGravityAndResolveVerticalCollisions(IGameObject gameObject, Physics physics, Vector2 position,
            int width, int height, GameTime gameTime) =>
            blockCollision.ApplyGravityAndResolveVerticalCollisions(gameObject, physics, position, width, height, gameTime);

        public void ResolveFrameMovement(IGameObject entity, int width, int height, Physics physics, GameTime gameTime, float horizontalDistance) =>
            blockCollision.ResolveFrameMovement(entity, width, height, physics, gameTime, horizontalDistance);

        public void MovePlayerRecoil(IPlayer player, float distance)
        {
            player.Position = MoveHorizontally(player, player.Position, player.Width, player.Height,
                distance, worldBounds.Left, worldBounds.Right - player.Width);
        }

        public Vector2 MoveHorizontally(IGameObject gameObject, Vector2 position, int width, int height,
            float distance, float minimumX, float maximumX) =>
            blockCollision.MoveHorizontally(gameObject, position, width, height, distance, minimumX, maximumX);

        public Vector2 MoveVertically(IGameObject gameObject, Vector2 position, int width, int height,
            float distance, float minimumY, float maximumY) =>
            blockCollision.MoveVertically(gameObject, position, width, height, distance, minimumY, maximumY);

        public bool HasGroundAhead(IGameObject gameObject, int direction, float distance,
            Vector2 position, int width, int height) =>
            blockCollision.HasGroundAhead(gameObject, direction, distance, position, width, height);

        public void BuildTree(IReadOnlyList<IGameObject> objs)
        {
            ArgumentNullException.ThrowIfNull(objs);
            objects = [.. objs];
        }

        public void DetectCollision()
        {
            rollHits.BeginFrame();
            ProcessProjectileCollisions();
            ProcessObjectCollisions();
            rollHits.EndFrame();
            CleanupOutOfBoundsProjectiles();
        }

        private void ProcessProjectileCollisions()
        {
            foreach (IGameObject gameObject in objects)
            {
                if (gameObject is IProjectile projectile && projectile.IsActive)
                {
                    ProcessProjectileCollisions(projectile);
                }
            }
        }

        private void ProcessProjectileCollisions(IProjectile projectile)
        {
            if (projectile is BoomerangProjectile boomerang)
            {
                boomerang.ResolveFlight(objects);
                return;
            }
            List<(IGameObject Target, Rectangle Bounds, float Time)> impacts = [];
            foreach (IGameObject target in objects)
            {
                if (ReferenceEquals(projectile, target) || IsUnavailable(target)
                    || !TryGetBounds(target, out Rectangle bounds)) continue;
                float impact = CollisionHelper.ImpactTime(projectile, bounds);
                if (!float.IsPositiveInfinity(impact)) impacts.Add((target, bounds, impact));
            }
            impacts.Sort((a, b) => a.Time.CompareTo(b.Time));
            foreach (var impact in impacts)
            {
                HandleProjectileCollision(projectile, impact.Bounds, impact.Target);
                bool hitWall = BlockCollisionOperations.StopsProjectileTraversal(impact.Target, projectile);
                if (!projectile.IsActive || hitWall) break;
            }
        }

        private void ProcessObjectCollisions()
        {
            for (int i = 0; i < objects.Count; i++)
            {
                IGameObject objectA = objects[i];
                if (!TryGetBounds(objectA, out Rectangle boundsA) || IsUnavailable(objectA))
                {
                    continue;
                }

                for (int j = i + 1; j < objects.Count; j++)
                {
                    IGameObject objectB = objects[j];
                    if (ReferenceEquals(objectA, objectB)
                        || !TryGetBounds(objectB, out Rectangle boundsB)
                        || IsUnavailable(objectB))
                    {
                        continue;
                    }
                    HandleCollision(objectA, boundsA, objectB, boundsB);
                }
            }
        }

        private void CleanupOutOfBoundsProjectiles()
        {
            foreach (IGameObject gameObject in objects)
            {
                if (gameObject is IProjectile projectile && projectile.IsActive
                    && !projectile.Bounds.Intersects(worldBounds)
                    && !(projectile is BarrelProjectile && projectile.Bounds.Bottom <= worldBounds.Top))
                {
                    projectile.Deactivate();
                }
            }
        }

        private void HandleCollision(IGameObject objectA, Rectangle boundsA, IGameObject objectB, Rectangle boundsB)
        {
            if (!boundsA.Intersects(boundsB))
            {
                return;
            }
            if (objectA is IPlayer playerA)
            {
                HandlePlayerContact(playerA, objectB);
            }
            else if (objectB is IPlayer playerB)
            {
                HandlePlayerContact(playerB, objectA);
            }
        }

        private void HandlePlayerContact(IPlayer player, IGameObject other)
        {
            if (BlockContact.HandlePlayerContact(player, other, DamagePlayer))
            {
                return;
            }
            PlayerCollision.HandleContact(player, other, enterDoor, DamagePlayer, rollHits);
        }

        private void HandleProjectileCollision(IProjectile projectile, Rectangle targetBounds, IGameObject target)
        {
            ProjectileCollision.HandleImpact(projectile, targetBounds, target, DamagePlayer);
        }

        private void DamagePlayer(IPlayer player)
        {
            if (damagePlayer != null)
            {
                damagePlayer();
            }
            else
            {
                player.TakeDamage();
            }
        }

        private static bool TryGetBounds(IGameObject gameObject, out Rectangle bounds)
        {
            return BlockCollisionOperations.TryGetBounds(gameObject, out bounds)
                || CollisionHelper.TryGetBounds(gameObject, out bounds);
        }

        private static bool IsUnavailable(IGameObject gameObject)
        {
            return gameObject is IProjectile projectile && !projectile.IsActive
                || gameObject is IEnemy enemy && enemy.IsDestroyed;
        }
    }
}
