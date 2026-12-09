using System;
using System.Collections.Generic;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

namespace ArmadilloGame.Entities;

internal sealed class EnergonAutopilot
{
    private const double Duration = 2.5;
    private const float ApproachDistance = 145f;
    private const int GroundProbeDistance = 28;
    private double remaining;
    private double cooldown;
    private double messageTime;
    private string message;
    private WeaponKind weapon;

    public bool Active => remaining > 0;
    public string Status => Active ? FormattableString.Invariant($"G: AUTOPILOT {remaining:0.0}s")
        : messageTime > 0 ? message : "G: Use Energon";

    public bool TryStart(IPlayer player, WeaponKind equipped, Room room, Rectangle view)
    {
        if (Active) return false;
        if (player.Inventory.EnergonCount == 0) return Reject("G: No Energon");
        if (player.IsInBallForm) return Reject("G: Stand to use Energon");
        if (!HasAmmo(player, equipped)) return Reject("G: Weapon is empty");
        if (FindAim(player, equipped, room, view) == null) return Reject("G: No clear target");
        if (!player.TryUseEnergon()) return false;

        weapon = equipped;
        remaining = Duration;
        cooldown = 0;
        messageTime = 0;
        return true;
    }

    public void Update(IPlayer player, Room room, Rectangle view, GameTime time)
    {
        double seconds = time.ElapsedGameTime.TotalSeconds;
        messageTime -= seconds;
        remaining = Math.Max(0, remaining - seconds);
        if (!Active) return;

        cooldown -= seconds;
        if (!HasAmmo(player, weapon) || FindAim(player, weapon, room, view) is not Aim aim) return;

        player.SetAimTarget(aim.Position);
        Approach(player, aim.Target, room.Level.Blocks);
        if (cooldown > 0 || (weapon == WeaponKind.Boomerang && RecallOrWait(room))) return;

        player.FireWeapon(weapon);
        cooldown = weapon switch
        {
            WeaponKind.Pistol => 0.34,
            WeaponKind.Shotgun => 0.65,
            WeaponKind.Molotov => 0.90,
            _ => 0.4
        };
    }

    public void Reset()
    {
        remaining = 0;
        messageTime = 0;
    }

    private bool Reject(string text)
    {
        message = text;
        messageTime = 2;
        return false;
    }

    private static bool HasAmmo(IPlayer player, WeaponKind weapon) =>
        player.IsWeaponUnlocked(weapon) && (player.WeaponHasUnlimitedAmmo(weapon) || player.WeaponAmmo(weapon) > 0);

    private static Aim? FindAim(IPlayer player, WeaponKind weapon, Room room, Rectangle view)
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
        Aim? aim = null;
        foreach (IGameObject obj in room.GetCollisionObjects(player))
        {
            if (obj is not IEnemy { IsDestroyed: false } enemy) continue;
            Rectangle bounds = enemy.Bounds;
            if (bounds.IsEmpty || !view.Intersects(bounds)) continue;

            Vector2 target = bounds.Center.ToVector2();
            float distance = Vector2.DistanceSquared(origin, target);
            if (distance >= nearest || !HasClearLine(origin, target, room.Level.Blocks)) continue;

            nearest = distance;
            if (weapon == WeaponKind.Molotov)
            {
                float flightTime = MathF.Sqrt(distance) / WeaponTuning.MolotovMaxSpeed;
                aim = new Aim(target, target - new Vector2(0, player.Gravity * flightTime * flightTime / 2));
            }
            else
            {
                aim = new Aim(target, target);
            }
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

    private static bool RecallOrWait(Room room)
    {
        foreach (IProjectile projectile in room.Projectiles.Projectiles)
        {
            if (projectile is not BoomerangProjectile { IsActive: true } boomerang) continue;
            if (boomerang.IsStuck) boomerang.Recall();
            return true;
        }
        return false;
    }

    private static void Approach(IPlayer player, Vector2 target, IReadOnlyList<IBlock> blocks)
    {
        Vector2 delta = target - player.Center;
        if (Math.Abs(delta.Y) > 56f || Math.Abs(delta.X) < ApproachDistance) return;

        var body = new Rectangle((int)player.Position.X, (int)player.Position.Y, player.Width, player.Height);
        int step = delta.X > 0 ? GroundProbeDistance : -GroundProbeDistance;
        Rectangle next = body;
        next.Offset(step, 0);
        var sole = new Rectangle(body.Center.X, body.Bottom, 1, 3);
        var probe = new Rectangle(next.Center.X, next.Bottom, 1, 3);
        bool supported = false;
        bool groundAhead = false;
        foreach (IBlock block in blocks)
        {
            if (block is Block { IsHazard: true } && (next.Intersects(block.Bounds) || probe.Intersects(block.Bounds)))
                return;
            if (!block.IsSolid) continue;
            if (next.Intersects(block.Bounds)) return;

            supported |= sole.Intersects(block.Bounds);
            groundAhead |= probe.Intersects(block.Bounds);
        }
        if (supported && groundAhead) player.Move(step > 0 ? Direction.Right : Direction.Left);
    }

    private readonly record struct Aim(Vector2 Target, Vector2 Position);
}
