using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal sealed class EagleFlock
{
    private readonly List<EagleHelper> helpers = new List<EagleHelper>();
    private readonly Level level;
    private readonly IPlayer target;
    public EagleFlock(Level level, IPlayer target)
    {
        this.level = level;
        this.target = target;
    }
    public void Summon()
    {
        helpers.Clear();
        float y = MathHelper.Clamp(target.Position.Y - 150, level.WorldBounds.Top + 40, 280);
        helpers.Add(new EagleHelper(new Vector2(32, y), target, level.Blocks));
        helpers.Add(new EagleHelper(new Vector2(884, y), target, level.Blocks));
        helpers.Add(new EagleHelper(new Vector2(450, y - 70), target, level.Blocks));
    }
    public void Clear() => helpers.Clear();
    public void Update(GameTime time)
    {
        foreach (EagleHelper helper in helpers)
        {
            helper.Update(time);
        }
        helpers.RemoveAll(helper => helper.IsDestroyed);
    }
    public void AddCollisionObjects(List<IGameObject> objects) => objects.AddRange(helpers);
    public void Draw(SpriteBatch batch)
    {
        foreach (EagleHelper helper in helpers)
        {
            helper.Draw(batch);
        }
    }
}
