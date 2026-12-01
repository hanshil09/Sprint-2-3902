using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal sealed class CrowFlock
{
    private readonly List<ArenaCrow> crows = new List<ArenaCrow>();
    private readonly Level level;
    private readonly IPlayer target;
    public CrowFlock(Level level, IPlayer target)
    {
        this.level = level;
        this.target = target;
    }
    public void Summon()
    {
        crows.Clear();
        float y = MathHelper.Clamp(target.Position.Y - 150, level.WorldBounds.Top + 40, 280);
        crows.Add(new ArenaCrow(new Vector2(32, y), target, level.Blocks));
        crows.Add(new ArenaCrow(new Vector2(884, y), target, level.Blocks));
        crows.Add(new ArenaCrow(new Vector2(450, y - 70), target, level.Blocks));
    }
    public void Clear() => crows.Clear();
    public void Update(GameTime time)
    {
        foreach (ArenaCrow crow in crows)
        {
            crow.Update(time);
        }
        crows.RemoveAll(crow => crow.IsDestroyed);
    }
    public void AddCollisionObjects(List<IGameObject> objects) => objects.AddRange(crows);
    public void Draw(SpriteBatch batch)
    {
        foreach (ArenaCrow crow in crows)
        {
            crow.Draw(batch);
        }
    }
}
