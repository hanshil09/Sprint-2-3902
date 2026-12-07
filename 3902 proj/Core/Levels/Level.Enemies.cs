using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Entities;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal partial class Level
{
    public float Gravity => data.Gravity;

    // 0 for the first room up to 1 for the hardest; scales enemy health.
    public float DifficultyTier { get; }

    internal RoomProgress Progress { get; }

    // World-space pixel bounds of the whole room. The grid is anchored to the bottom of a
    // 540px screen, so rooms taller than one screen extend upward into negative Y.
    public Rectangle WorldBounds =>
        new Rectangle(0, ScreenHeight - data.Rows * TileSize, data.Columns * TileSize, data.Rows * TileSize);

    public bool HasIntactReinforcedCrate =>
        blocks.Exists(block => block is SupplyCrate { Kind: BlockKind.ReinforcedCrate, IsDestroyed: false });

    // The end-of-level beacon, or null when this room has none.
    public Goal Goal { get; }

    public void FillEnemyCycler(IGameObjectCycler cycler, IPlayer player, IProjectileManager projectiles,
        CollisionManager collisionManager)
    {
        List<Rectangle> occupied = SolidBlockBounds();
        occupied.Add(playerSpawnBounds);
        foreach (Placement<EnemyKind> placement in data.Enemies)
        {
            if (placement.Kind == EnemyKind.Warlord && Progress.BossDefeated)
            {
                continue;
            }
            Point size = EntityFactory.SpawnSize(placement.Kind);
            // Skip an enemy that has nowhere to stand instead of crashing the whole level.
            if (!LevelSpawnSearch.TryFind(CellPosition(placement.Column, placement.Row),
                    size.X, size.Y, WorldBounds, occupied, out Vector2 start))
            {
                continue;
            }
            EnemyConfiguration configuration = null;
            if (placement.Kind != EnemyKind.Warlord)
            {
                configuration = EntityFactory.CreateEnemyConfiguration(placement.Kind, DifficultyTier);
                if (data.Name == "Hazard Crossing" && placement.Kind == EnemyKind.Beetle)
                {
                    configuration = new EnemyConfiguration(placement.Kind, configuration.Stats,
                        new ArmadilloGame.Behaviors.MousePursuitBehavior(), configuration.StartingHealth);
                }
            }
            IEnemy enemy = placement.Kind == EnemyKind.Warlord
                ? new Boss(start, player, projectiles)
                : new Enemy(start, blocks, configuration, player,
                    projectiles, Gravity, collisionManager);
            cycler.Add(enemy);
            occupied.Add(new Rectangle((int)start.X, (int)start.Y, size.X, size.Y));
        }

    }

    public void FillEnemyCycler(IGameObjectCycler cycler, IPlayer player, IProjectileManager projectiles)
    {
        FillEnemyCycler(cycler, player, projectiles, null);
    }

}
