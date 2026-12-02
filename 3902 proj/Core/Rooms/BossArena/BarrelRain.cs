using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using ArmadilloGame.UI;

namespace ArmadilloGame.Core;

internal sealed class BarrelRain
{
    private const double WarningSeconds = 0.9;
    private const double WaveInterval = 1.7;
    private readonly IProjectileManager projectiles;
    private readonly Rectangle world;
    private readonly List<Vector2> warnings = new List<Vector2>();
    private readonly List<EnemyProjectile> barrels = new List<EnemyProjectile>();
    private double timer;

    public BarrelRain(IProjectileManager projectiles, Rectangle world)
    {
        this.projectiles = projectiles;
        this.world = world;
    }
    public int WarningCount => warnings.Count;
    public void Update(GameTime time, bool enabled, IPlayer target)
    {
        barrels.RemoveAll(barrel => !barrel.IsActive);
        if (!enabled)
        {
            warnings.Clear();
            timer = 0;
            return;
        }
        timer -= time.ElapsedGameTime.TotalSeconds;
        if (timer > 0)
        {
            return;
        }
        if (warnings.Count == 0)
        {
            float x = Math.Clamp(target.Center.X, world.Left + 48, world.Right - 48);
            float otherX = x + 180;
            if (otherX > world.Right - 48)
            {
                otherX = x - 180;
            }
            float y = target.Position.Y + target.Height;
            warnings.Add(new Vector2(x, y));
            warnings.Add(new Vector2(otherX, y));
            timer = WarningSeconds;
        }
        else
        {
            foreach (Vector2 marker in warnings)
            {
                float top = Math.Max(world.Top + 40, marker.Y - 400);
                Vector2 origin = new Vector2(marker.X, top);
                var barrel = new EnemyProjectile(origin, origin + Vector2.UnitY,
                    ArenaSpriteAtlas.Barrel(), 320);
                barrels.Add(barrel);
                projectiles.Add(barrel);
            }
            warnings.Clear();
            timer = WaveInterval;
        }
    }
    public void Clear()
    {
        warnings.Clear();
        foreach (EnemyProjectile barrel in barrels)
        {
            barrel.Deactivate();
        }
        barrels.Clear();
    }
    public void Draw(SpriteBatch batch)
    {
        foreach (Vector2 marker in warnings)
        {
            ArenaWarnings.Landing(batch, marker);
        }
    }
}
