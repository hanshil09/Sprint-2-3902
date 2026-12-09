using System;
using System.Collections.Generic;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

namespace ArmadilloGame.Entities;

internal readonly record struct EnergonAim(Vector2 Target, Vector2 Position)
{
    public static EnergonAim? Find(IPlayer player, WeaponKind weapon, Room room, Rectangle view)
    {
        float range = weapon switch
        {
            WeaponKind.Shotgun => WeaponTuning.ShotgunRange,
            WeaponKind.Boomerang => WeaponTuning.BoomerangPreviewLength,
            WeaponKind.Pistol => WeaponTuning.PistolPreviewLength,
            _ => 350f
        };
        float nearest = range * range;
        Vector2 origin = player.Center;
        EnergonAim? aim = null;
        foreach (IGameObject obj in room.GetCollisionObjects(player))
        {
            if (obj is not IEnemy { IsDestroyed: false } enemy) continue;
            Rectangle bounds = enemy.Bounds;
            if (bounds.IsEmpty || !view.Intersects(bounds)) continue;

            Vector2 target = bounds.Center.ToVector2();
            float distance = Vector2.DistanceSquared(origin, target);
            if (distance >= nearest || !HasClearLine(origin, target, room.Level.Blocks)) continue;

            nearest = distance;
            Vector2 position = target;
            if (weapon == WeaponKind.Molotov)
            {
                float flightTime = MathF.Sqrt(distance) / WeaponTuning.MolotovMaxSpeed;
                position.Y -= player.Gravity * flightTime * flightTime / 2;
            }
            aim = new EnergonAim(target, position);
        }
        return aim;
    }

    private static bool HasClearLine(Vector2 origin, Vector2 target, IReadOnlyList<IBlock> blocks)
    {
        Vector2 offset = target - origin;
        float distance = offset.Length();
        if (distance < 1f) return false;

        Ray ray = new Ray(new Vector3(origin, 0), new Vector3(offset / distance, 0));
        foreach (IBlock block in blocks)
        {
            if (!block.IsSolid) continue;
            Rectangle bounds = block.Bounds;
            var box = new BoundingBox(new Vector3(bounds.Left, bounds.Top, -1),
                new Vector3(bounds.Right, bounds.Bottom, 1));
            if (ray.Intersects(box) is float hit && hit < distance) return false;
        }
        return true;
    }
}
