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
    // Returns the items picked up this frame so power-ups can be applied by the game.
    public IReadOnlyList<IItem> CollectItems(IPlayer player)
    {
        Rectangle playerBounds = new Rectangle((int)player.Position.X, (int)player.Position.Y, player.Width, player.Height);
        List<IItem> collected = new List<IItem>();
        foreach (IItem item in items)
        {
            if (!playerBounds.Intersects(item.Bounds) || !item.TryCollect(player))
            {
                continue;
            }
            collected.Add(item);
            if (itemProgressIds.TryGetValue(item, out string itemId))
            {
                if (itemId.StartsWith("crate:", StringComparison.Ordinal))
                {
                    Progress.RecordCollectedCrateDrop(itemId);
                }
                else
                {
                    Progress.RecordCollectedItem(itemId);
                }
            }
        }
        foreach (IItem item in collected)
        {
            items.Remove(item);
            itemProgressIds.Remove(item);
        }
        return collected;
    }

    // Spawns a key pickup at the given position (used when an enemy is defeated). The drop id
    // keeps the key from re-spawning once the player has collected it, even after leaving and
    // returning to the room.
    public void SpawnKeyDrop(Vector2 position, string dropId)
    {
        AddItem(ItemKind.Key, position, EnemyDropId(dropId));
    }

    // True once the key for this enemy drop has already been handed out this room lifetime so the
    // caller does not spawn a duplicate every frame the enemy stays destroyed.
    public bool HasSpawnedEnemyDrop(string dropId)
    {
        return spawnedEnemyDrops.Contains(EnemyDropId(dropId));
    }

}
