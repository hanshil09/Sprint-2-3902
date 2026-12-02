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
    private void ReleaseCrateItems()
    {
        foreach (IBlock block in blocks)
        {
            if (block is SupplyCrate crate && crate.TryReleaseItem(out ItemKind kind))
            {
                Progress.RecordCrateOpened(crate.ProgressId);
                AddItem(kind, block.Position, CrateDropId(crate.ProgressId));
            }
        }
    }

    private void AddItem(ItemKind kind, Vector2 position, string progressId)
    {
        if ((progressId.StartsWith("placed:", StringComparison.Ordinal)
                || progressId.StartsWith("enemy:", StringComparison.Ordinal))
            && Progress.HasCollectedItem(progressId))
        {
            return;
        }
        if (progressId.StartsWith("enemy:", StringComparison.Ordinal))
        {
            spawnedEnemyDrops.Add(progressId);
        }
        IItem item = EntityFactory.CreateItem(kind, position);
        items.Add(item);
        itemProgressIds.Add(item, progressId);
    }

    private static string PlacedItemId(int column, int row) => $"placed:{column}:{row}";

    private static string EnemyDropId(string dropId) => $"enemy:{dropId}";

    private static string CrateId(int column, int row) => $"crate:{column}:{row}";

    private static string CrateDropId(string crateId) => $"{crateId}:drop";

}
