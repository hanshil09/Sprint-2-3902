using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal sealed partial class BoomerangProjectile : IPlayerWeapon
{
    private const float FlightSpeed = 420;
    private const float FlightRange = 600;
    private const float ReturnSpeed = 650;
    private const float CatchDistance = 28;
    private readonly Func<Vector2> ownerCenter;
    private readonly ISprite sprite;
    private readonly Action impactSound;
    private readonly HashSet<IEnemy> hitThisPass = new();
    private Vector2 direction;
    private float rangeRemaining = FlightRange;

    public BoomerangProjectile(Vector2 position, Vector2 direction, Func<Vector2> ownerCenter,
        ISprite sprite, Action impactSound = null)
    {
        Position = PreviousPosition = position;
        this.direction = Vector2.UnitX;
        if (direction.LengthSquared() > float.Epsilon)
        {
            this.direction = Vector2.Normalize(direction);
        }
        this.ownerCenter = ownerCenter;
        this.sprite = sprite;
        this.impactSound = impactSound;
    }
    public Vector2 Position { get; set; }
    public Vector2 PreviousPosition { get; private set; }
    public Rectangle Bounds => new((int)Position.X, (int)Position.Y, sprite.Width, sprite.Height);
    public bool IsActive { get; private set; } = true;
    public bool IsReturning { get; private set; }
    public bool IsStuck { get; private set; }
    public int BounceCount { get; private set; }

    public void Update(GameTime time)
    {
        float seconds = (float)time.ElapsedGameTime.TotalSeconds;
        PreviousPosition = Position;
        sparkSeconds = Math.Max(0, sparkSeconds - seconds);
        if (!IsActive || IsStuck)
        {
            return;
        }
        if (!IsReturning && rangeRemaining <= 0)
        {
            Recall();
        }
        if (IsReturning)
        {
            FlyHome(seconds);
        }
        else
        {
            float distance = Math.Min(rangeRemaining, FlightSpeed * seconds);
            Position += direction * distance;
            rangeRemaining -= distance;
        }
        sprite.Update(time);
    }
    public void HitEnemy(IEnemy enemy)
    {
        if (!IsStuck && !enemy.IsDestroyed && hitThisPass.Add(enemy))
        {
            enemy.TakeDamage(3);
        }
    }
    public void Recall()
    {
        if (!IsActive || IsReturning)
        {
            return;
        }
        IsStuck = false;
        IsReturning = true;
        hitThisPass.Clear();
    }
    public void Deactivate() => IsActive = false;

    private void FlyHome(float seconds)
    {
        Vector2 center = Position + new Vector2(sprite.Width / 2f, sprite.Height / 2f);
        Vector2 offset = ownerCenter() - center;
        float distance = offset.Length();
        if (distance <= CatchDistance)
        {
            Deactivate();
            return;
        }
        Position += offset / distance * Math.Min(distance, ReturnSpeed * seconds);
    }
}
