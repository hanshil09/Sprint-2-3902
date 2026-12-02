using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

// Owns damage, freeze resistance, and projectile creation; movement stays in boss states.
internal sealed class BossCombat
{
    private readonly Boss boss;
    private readonly IProjectileManager projectiles;
    private readonly EnemyFreeze freeze = new EnemyFreeze();
    private double hitCooldown;
    private double freezeCooldown;

    public BossCombat(Boss boss, IProjectileManager projectiles)
    {
        this.boss = boss;
        this.projectiles = projectiles;
        Health = boss.Configuration.MaximumHealth;
    }
    public int Health { get; private set; }
    public bool IsFrozen { get; private set; }
    public bool TakeDamage(int amount)
    {
        if (Health <= 0 || boss.IsHidden || hitCooldown > 0 || amount <= 0)
        {
            return false;
        }
        Health = Math.Max(boss.MinimumHealth, Health - amount);
        hitCooldown = boss.Configuration.HitCooldownSeconds;
        return true;
    }
    public void Freeze()
    {
        if (Health <= 0 || boss.IsHidden || freezeCooldown > 0)
        {
            return;
        }
        freeze.Start(boss.Configuration.FreezeSeconds);
        freezeCooldown = boss.Configuration.FreezeSeconds + boss.Configuration.FreezeRecoverySeconds;
        IsFrozen = true;
    }
    public bool Update(GameTime time)
    {
        double elapsed = time.ElapsedGameTime.TotalSeconds;
        hitCooldown -= elapsed;
        freezeCooldown = Math.Max(0, freezeCooldown - elapsed);
        IsFrozen = freeze.Update(time);
        return IsFrozen;
    }
    public void DrawFreeze(SpriteBatch batch)
    {
        if (!boss.IsDefeated)
        {
            freeze.Draw(batch, boss.Bounds);
        }
    }
    public void FireAtTarget(float[] angles)
    {
        Vector2 aim = boss.TargetCenter - boss.Center;
        float baseAngle = (float)Math.Atan2(aim.Y, aim.X);
        foreach (float offset in angles)
        {
            FireInDirection(baseAngle + MathHelper.ToRadians(offset));
        }
    }
    public void FireRing(int count, float rotationDegrees)
    {
        for (int i = 0; i < count; i++)
        {
            FireInDirection(MathHelper.ToRadians(rotationDegrees) + i * MathHelper.TwoPi / count);
        }
    }
    private void FireInDirection(float radians)
    {
        Vector2 direction = new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians));
        projectiles.Add(new EnemyProjectile(boss.Center, boss.Center + direction * 100f,
            boss.Configuration.CreateProjectileSprite(), boss.Configuration.FireballSpeed));
    }
}
