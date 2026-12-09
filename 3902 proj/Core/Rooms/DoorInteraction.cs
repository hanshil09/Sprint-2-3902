using System;
using System.Collections.Generic;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

namespace ArmadilloGame.Core;

internal sealed class DoorInteraction
{
    private const double ArrivalCooldownMilliseconds = 600;
    private readonly DoorReentryGuard reentryGuard = new();
    private readonly LockedDoorSoundCooldown soundCooldown = new();
    private readonly HashSet<(int From, int To)> unlockedDoors = new();
    private readonly Action<GameSound> playSound;
    private Door pendingDoor;
    private double arrivalCooldownMilliseconds;

    public DoorInteraction(Action<GameSound> playSound)
    {
        this.playSound = playSound;
    }

    public void RecordContact(Door door) => pendingDoor = door;

    public void GuardArrival(Door door, Rectangle playerBounds) => reentryGuard.Arm(door, playerBounds);

    public void StartArrivalCooldown()
    {
        pendingDoor = null;
        arrivalCooldownMilliseconds = ArrivalCooldownMilliseconds;
    }

    public void Reset()
    {
        pendingDoor = null;
        arrivalCooldownMilliseconds = 0;
        soundCooldown.Reset();
        reentryGuard.Reset();
        unlockedDoors.Clear();
    }

    public int? Update(TimeSpan elapsed, IPlayer player, Rectangle playerBounds, RoomManager rooms)
    {
        Door touchedDoor = pendingDoor;
        pendingDoor = null;
        bool suppress = reentryGuard.ShouldSuppress(touchedDoor, playerBounds);
        soundCooldown.Update(elapsed);
        if (arrivalCooldownMilliseconds > 0)
        {
            arrivalCooldownMilliseconds -= elapsed.TotalMilliseconds;
            return null;
        }

        if (touchedDoor == null || suppress || player.Health <= 0)
        {
            return null;
        }

        return GetDestination(touchedDoor, player, rooms);
    }

    private int? GetDestination(Door door, IPlayer player, RoomManager rooms)
    {
        if (!door.Spec.IsTargeted)
        {
            return door.Direction == 0 ? null : rooms.GetAdjacentRoomIndex(Math.Sign(door.Direction));
        }

        int target = door.TargetRoomIndex.Value;
        if (target < 0 || target >= rooms.RoomCount)
        {
            return null;
        }

        (int From, int To) id = (rooms.ActiveRoomIndex, target);
        if (unlockedDoors.Contains(id) || (!door.IsLocked && !door.LockedBehind))
        {
            return target;
        }

        // A door locked on entry only requires holding a key. A regular lock spends one.
        bool canUnlock = door.LockedBehind ? player.KeyCount > 0 : player.TryUseKey();
        if (!canUnlock)
        {
            if (soundCooldown.TryStart()) playSound(GameSound.DoorLocked);
            return null;
        }

        door.LockedBehind = false;
        door.IsLocked = false;
        unlockedDoors.Add(id);
        rooms.ActiveRoom.Level.UnlockDoorTo(target);
        playSound(GameSound.DoorUnlock);
        return target;
    }
}
