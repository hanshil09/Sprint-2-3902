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
    public string Status
    {
        get
        {
            if (Active) return FormattableString.Invariant($"G: AUTOPILOT {remaining:0.0}s");
            return messageTime > 0 ? message : "G: Use Energon";
        }
    }

    public bool TryStart(IPlayer player, WeaponKind equipped, Room room, Rectangle view)
    {
        if (Active) return false;
        if (player.Inventory.EnergonCount == 0) return Reject("G: No Energon");
        if (player.IsInBallForm) return Reject("G: Stand to use Energon");
        if (!HasAmmo(player, equipped)) return Reject("G: Weapon is empty");
        if (EnergonAim.Find(player, equipped, room, view) == null) return Reject("G: No clear target");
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
        if (!HasAmmo(player, weapon) || EnergonAim.Find(player, weapon, room, view) is not EnergonAim aim) return;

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
}
