using System;
using System.Collections.Generic;
using ArmadilloGame.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

// Room coordinates runtime objects. Level owns layout, items, doors, and placement.
internal sealed class Room
{
    private readonly RoomEnemyProgress progress;
    private readonly BurningArena arena;

    public Room(Level level, IProjectileManager projectiles, GameObjectCycler enemies, IPlayer player = null)
    {
        Level = level;
        Projectiles = projectiles;
        Enemies = enemies;
        progress = new RoomEnemyProgress(level, enemies);
        if (level.Name == ArenaLayout.RoomName && player != null)
        {
            arena = new BurningArena(level, player, enemies, projectiles);
        }
    }
    public Level Level { get; }
    public IProjectileManager Projectiles { get; }
    public GameObjectCycler Enemies { get; }
    public bool IsGoalReached => Level.Goal != null && Level.Goal.IsReached;
    public string Objective
    {
        get
        {
            if (Level.Goal == null)
            {
                return "GOLD door: next room    CYAN door: return    T/Y U/I O/P: object showcase";
            }
            if (Level.Goal.IsUnlocked)
            {
                return "The beacon is online! Touch it to complete the mission.";
            }
            return "Defeat the eagle. J: air boost (recharges on landing). Dodge barrels and small eagles, then climb!";
        }
    }
    public void Update(GameTime time)
    {
        Level.Update(time);
        foreach (IGameObject enemy in Enemies.Objects)
        {
            if (enemy is IEnemy combatant && combatant.IsDestroyed)
            {
                progress.TryDropKey(enemy);
            }
            else
            {
                enemy.Update(time);
            }
        }
        progress.RecordBosses();
        Projectiles.Update(time);
        Level.Goal?.SetUnlocked(Level.Progress.BossDefeated || !progress.HasLiveBoss());
        arena?.Update(time);
    }
    public void Draw(SpriteBatch batch, Action<SpriteBatch> drawEnemyPoses = null, bool showArenaHud = true)
    {
        Level.Draw(batch);
        if (drawEnemyPoses == null)
        {
            DrawEnemies(batch);
        }
        else
        {
            drawEnemyPoses(batch);
        }
        Projectiles.Draw(batch);
        arena?.Draw(batch, showArenaHud);
    }
    public void DrawEnemies(SpriteBatch batch) => DrawEnemies(batch, true);

    public void DrawEnemies(SpriteBatch batch, bool showBossHealth)
    {
        foreach (IGameObject enemy in Enemies.Objects)
        {
            if (enemy is IEnemy { IsDestroyed: true }) continue;
            if (enemy is Boss boss)
            {
                boss.Draw(batch, showBossHealth);
            }
            else
            {
                enemy.Draw(batch);
            }
        }
    }
    public IReadOnlyList<IItem> CollectItems(IPlayer player) => Level.CollectItems(player);
    public IReadOnlyList<IGameObject> GetCollisionObjects(IPlayer player)
    {
        List<IGameObject> objects = new List<IGameObject>(Level.GetCollisionObjects()) { player };
        objects.AddRange(Enemies.Objects);
        if (arena != null)
        {
            arena.AddCollisionObjects(objects);
        }
        foreach (IProjectile projectile in Projectiles.Projectiles)
        {
            if (projectile.IsActive)
            {
                objects.Add(projectile);
            }
        }
        return objects.AsReadOnly();
    }
    public void Unload()
    {
        Level.RecordPendingCrateDrops();
        progress.RecordBosses();
        Projectiles.Clear();
    }
}
