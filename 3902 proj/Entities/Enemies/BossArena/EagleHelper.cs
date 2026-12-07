using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;

namespace ArmadilloGame.Entities;

internal sealed class EagleHelper : IEnemy
{
    private const float Speed = 125;
    private const double LifetimeSeconds = 9;
    private const double ArrivalWarningSeconds = 0.8;
    private readonly IPlayer target;
    private readonly IReadOnlyList<IBlock> blocks;
    private readonly ISprite sprite = ExtraEnemySprites.HelperEagle(SpriteEffects.None);
    private readonly ISprite flipped = ExtraEnemySprites.HelperEagle(SpriteEffects.FlipHorizontally);
    private readonly EnemyFreeze freeze = new EnemyFreeze();
    private int health = 2;
    private double elapsed;

    public EagleHelper(Vector2 position, IPlayer target, IReadOnlyList<IBlock> blocks)
    {
        Position = position;
        this.target = target;
        this.blocks = blocks;
    }
    public Vector2 Position { get; set; }
    public EnemyKind Kind => EnemyKind.Flyer;
    public bool IsDestroyed => health <= 0 || elapsed >= LifetimeSeconds;
    public Rectangle Bounds
    {
        get
        {
            if (IsDestroyed || elapsed < ArrivalWarningSeconds)
            {
                return Rectangle.Empty;
            }
            return new Rectangle((int)Position.X + 4, (int)Position.Y + 6, 36, 30);
        }
    }
    public void TakeDamage(int amount) => health = Math.Max(0, health - Math.Max(0, amount));
    public void Freeze() => freeze.Start();
    public void ApplyKnockback(int direction, float distance) => TryMove(new Vector2(direction * distance, 0));
    public void Update(GameTime time)
    {
        elapsed += time.ElapsedGameTime.TotalSeconds;
        sprite.Update(time);
        flipped.Update(time);
        if (freeze.Update(time) || IsDestroyed || elapsed < ArrivalWarningSeconds)
        {
            return;
        }
        Vector2 offset = target.Center - (Position + new Vector2(22, 20));
        float distance = offset.Length();
        if (distance > 1)
        {
            float step = Math.Min(distance, Speed * (float)time.ElapsedGameTime.TotalSeconds);
            TryMove(offset / distance * step);
        }
    }
    private void TryMove(Vector2 offset)
    {
        Rectangle candidate = new Rectangle((int)(Position.X + offset.X) + 4,
            (int)(Position.Y + offset.Y) + 6, 36, 30);
        foreach (IBlock block in blocks)
        {
            if (block.IsSolid && candidate.Intersects(block.Bounds))
            {
                return;
            }
        }
        Position += offset;
    }
    public void Draw(SpriteBatch batch)
    {
        if (IsDestroyed)
        {
            return;
        }
        if (elapsed >= ArrivalWarningSeconds || (int)(elapsed * 10) % 2 == 0)
        {
            if (target.Center.X < Position.X)
            {
                flipped.Draw(batch, Position);
            }
            else
            {
                sprite.Draw(batch, Position);
            }
        }
        freeze.Draw(batch, Bounds);
    }
}
