using System;
using System.Collections.Generic;
using Collisions;
using Microsoft.Xna.Framework;
using ArmadilloGame.Collisions;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal sealed partial class BoomerangProjectile
{
    private const int MaximumBounces = 4;
    private const float SurfaceGap = 0.1f;

    // Resolve every segment in order so walls shield enemies and unused frame movement survives a bounce.
    public void ResolveFlight(IReadOnlyList<IGameObject> objects)
    {
        if (!IsActive || IsStuck)
        {
            return;
        }
        if (IsReturning)
        {
            HitEnemies(objects, PreviousPosition, Position);
            return;
        }
        Vector2 start = PreviousPosition;
        float remaining = Vector2.Distance(start, Position);
        while (remaining > 0.0001f && !IsStuck)
        {
            Vector2 end = start + direction * remaining;
            BoomerangWallSweep.Hit? first = null;
            IBlock firstWall = null;
            foreach (IGameObject obj in objects)
            {
                if (obj is not IBlock { IsSolid: true } wall)
                {
                    continue;
                }
                var hit = BoomerangWallSweep.Trace(start, end, new Point(sprite.Width, sprite.Height), wall.Bounds);
                if (hit.HasValue && (!first.HasValue || hit.Value.Time < first.Value.Time))
                {
                    first = hit;
                    firstWall = wall;
                }
                else if (hit.HasValue && first.HasValue && MathF.Abs(hit.Value.Time - first.Value.Time) < 0.00001f)
                {
                    Vector2 combined = first.Value.Normal + hit.Value.Normal;
                    if (combined.LengthSquared() > 0)
                    {
                        first = first.Value with { Normal = Vector2.Normalize(combined) };
                    }
                }
            }
            if (!first.HasValue)
            {
                HitEnemies(objects, start, end);
                Position = end;
                break;
            }
            var impact = first.Value;
            HitEnemies(objects, start, impact.Position);
            remaining *= 1 - impact.Time;
            if (firstWall is Block { Kind: ArmadilloGame.Core.BlockKind.Crate } crate)
            {
                crate.Destroy();
                sparkPosition = impact.Position + new Vector2(sprite.Width / 2f, sprite.Height / 2f);
                ShowImpact();
                start = Position = impact.Position;
                continue;
            }
            Position = impact.Position + impact.Normal * SurfaceGap;
            RecordImpact(impact.Normal);
            rangeRemaining = FlightRange - remaining;
            start = Position;
        }
        PreviousPosition = Position;
    }

    private void HitEnemies(IReadOnlyList<IGameObject> objects, Vector2 start, Vector2 end)
    {
        PreviousPosition = start;
        Position = end;
        foreach (IGameObject obj in objects)
        {
            if (obj is IEnemy enemy && CollisionHelper.SweptIntersects(this, enemy.Bounds))
            {
                HitEnemy(enemy);
            }
        }
    }

    private void RecordImpact(Vector2 normal)
    {
        sparkPosition = Position + new Vector2(sprite.Width / 2f, sprite.Height / 2f);
        ShowImpact();
        if (BounceCount == MaximumBounces)
        {
            IsStuck = true;
            return;
        }
        BounceCount++;
        direction = Vector2.Reflect(direction, normal);
    }

    public void HitSolid(IBlock block)
    {
        ResolveFlight(new IGameObject[] { block });
    }
}
