using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal sealed class RoomEnemyProgress
{
    private readonly Level level;
    private readonly GameObjectCycler enemies;
    private bool keyDropped;

    public RoomEnemyProgress(Level level, GameObjectCycler enemies)
    {
        this.level = level;
        this.enemies = enemies;
    }
    public void RecordBosses()
    {
        foreach (IGameObject enemy in enemies.Objects)
        {
            if (enemy is Boss boss && boss.IsDefeated)
            {
                level.Progress.RecordBossDefeated();
            }
        }
    }
    public bool HasLiveBoss()
    {
        foreach (IGameObject enemy in enemies.Objects)
        {
            if (enemy is Boss boss && !boss.IsDestroyed)
            {
                return true;
            }
        }
        return false;
    }
    public void TryDropKey(IGameObject enemy)
    {
        if (keyDropped)
        {
            return;
        }
        foreach (IGameObject candidate in enemies.Objects)
        {
            if (candidate is IEnemy combatant && !combatant.IsDestroyed)
            {
                return;
            }
        }
        keyDropped = true;
        const string dropId = "room";
        if (!level.HasSpawnedEnemyDrop(dropId))
        {
            level.SpawnKeyDrop(enemy.Position, dropId);
        }
    }
}
