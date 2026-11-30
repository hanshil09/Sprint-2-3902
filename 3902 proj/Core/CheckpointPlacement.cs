using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal static class CheckpointPlacement
{
    private const int CampWidth = 48;
    private const int CampHeight = 64;
    private const int PlayerWidth = 68;
    private const int PlayerHeight = 80;
    private const int Gap = 12;

    public static bool TryFind(Vector2 requested, IReadOnlyList<IBlock> blocks, Rectangle world,
        out Vector2 camp, out Vector2 spawn, IReadOnlyList<Rectangle> excluded = null)
    {
        float best = float.PositiveInfinity;
        camp = spawn = Vector2.Zero;
        foreach (IBlock floor in blocks)
        {
            if (!floor.IsSolid || !IsPermanent(floor)) continue;
            for (int x = floor.Bounds.Left; x < floor.Bounds.Right; x += 8)
            {
                Rectangle body = new Rectangle(x, floor.Bounds.Top - CampHeight, CampWidth, CampHeight);
                float distance = Vector2.DistanceSquared(body.Location.ToVector2(), requested);
                if (distance >= best || !IsSafe(body, blocks, world) || Overlaps(body, excluded)) continue;
                foreach (int side in new[] { 1, -1 })
                {
                    Rectangle player = new Rectangle(side > 0 ? body.Right + Gap : body.Left - Gap - PlayerWidth,
                        body.Bottom - PlayerHeight, PlayerWidth, PlayerHeight);
                    if (!IsSafe(player, blocks, world) || Overlaps(player, excluded)) continue;
                    best = distance;
                    camp = body.Location.ToVector2();
                    spawn = player.Location.ToVector2();
                    break;
                }
            }
        }
        return !float.IsPositiveInfinity(best);
    }

    public static bool IsSafe(Rectangle body, IReadOnlyList<IBlock> blocks, Rectangle world)
    {
        if (!world.Contains(body)) return false;
        List<Rectangle> supports = new();
        foreach (IBlock block in blocks)
        {
            if ((block.IsSolid || block is Entities.Block { IsHazard: true })
                && block.Bounds.Intersects(body)) return false;
            if (block.IsSolid && IsPermanent(block) && block.Bounds.Top == body.Bottom)
                supports.Add(block.Bounds);
        }
        supports.Sort((first, second) => first.Left.CompareTo(second.Left));
        int supportedTo = body.Left;
        foreach (Rectangle support in supports)
        {
            if (support.Left > supportedTo) break;
            supportedTo = Math.Max(supportedTo, support.Right);
            if (supportedTo >= body.Right) return true;
        }
        return false;
    }

    private static bool IsPermanent(IBlock block) => block is Entities.Block
        { Kind: not BlockKind.Crate and not BlockKind.ReinforcedCrate and not BlockKind.MorphBallCrate }
        && block is not IStandingBlock;

    private static bool Overlaps(Rectangle body, IReadOnlyList<Rectangle> excluded)
    {
        if (excluded == null) return false;
        foreach (Rectangle bounds in excluded)
        {
            Rectangle clearance = bounds;
            clearance.Inflate(16, 0);
            if (body.Intersects(clearance)) return true;
        }
        return false;
    }
}
