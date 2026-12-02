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
    public void Update(GameTime gameTime)
    {
        blocks.ForEach(block => block.Update(gameTime));
        ReleaseCrateItems();
        items.ForEach(item => item.Update(gameTime));
        triggers.ForEach(trigger => trigger.Update(gameTime));
    }

    internal void RecordPendingCrateDrops()
    {
        foreach (IBlock block in blocks)
        {
            if (block is SupplyCrate crate && crate.TryReleaseItem(out _))
            {
                Progress.RecordCrateOpened(crate.ProgressId);
            }
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        blocks.ForEach(block => block.Draw(spriteBatch));
        triggers.ForEach(trigger => trigger.Draw(spriteBatch));
        items.ForEach(item => item.Draw(spriteBatch));
        doors.ForEach(door => door.Draw(spriteBatch));
    }

    public IReadOnlyList<IGameObject> GetCollisionObjects()
    {
        objs.Clear();
        objs.AddRange(blocks);
        objs.AddRange(items);
        objs.AddRange(doors);
        objs.AddRange(triggers);
        return objs.AsReadOnly();
    }

}
