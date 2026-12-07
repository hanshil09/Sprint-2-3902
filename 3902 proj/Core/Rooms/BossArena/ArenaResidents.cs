using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Collisions;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.Core;

internal static class ArenaResidents
{
    private const float Difficulty = 0.15f;
    public static void Add(Level level, IPlayer player, IProjectileManager projectiles,
        CollisionManager collisions, GameObjectCycler enemies)
    {
        if (level.Name != ArenaLayout.RoomName || level.Progress.BossDefeated)
        {
            return;
        }
        Add(EnemyKind.Mushroom, new Vector2(576, 316), level, player, projectiles, collisions, enemies);
        Add(EnemyKind.EvilPlant, new Vector2(784, 380), level, player, projectiles, collisions, enemies);
        Add(EnemyKind.Slug, new Vector2(416, 412), level, player, projectiles, collisions, enemies);
    }
    private static void Add(EnemyKind kind, Vector2 feet, Level level, IPlayer player,
        IProjectileManager projectiles, CollisionManager collisions, GameObjectCycler enemies)
    {
        Point size = EntityFactory.SpawnSize(kind);
        Vector2 position = feet - new Vector2(0, size.Y);
        enemies.Add(new Enemy(position, level.Blocks, EntityFactory.CreateEnemyConfiguration(kind, Difficulty),
            player, projectiles, level.Gravity, collisions));
    }
    public static void Clear(IReadOnlyList<IGameObject> enemies)
    {
        foreach (IGameObject obj in enemies)
        {
            if (obj is IEnemy enemy && ExtraEnemySprites.Supports(enemy.Kind) && !enemy.IsDestroyed)
            {
                enemy.TakeDamage(int.MaxValue);
            }
        }
    }
}
