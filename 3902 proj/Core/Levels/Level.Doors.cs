using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Entities;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal partial class Level
{
    public Door FindDoorTo(int targetRoomIndex) => doors.Find(door => door.TargetRoomIndex == targetRoomIndex);

    // Permanently unlocks the door leading to the given room (recorded in progress so it stays
    // open when the room is rebuilt) and opens it in the current room if present.
    public void UnlockDoorTo(int targetRoomIndex)
    {
        Progress.RecordDoorUnlocked(targetRoomIndex);
        Door door = FindDoorTo(targetRoomIndex);
        if (door != null)
        {
            door.IsLocked = false;
        }
    }

    // Prefer standing just to the right of the door, then just to the left, and finally fall
    // back to the level's start if neither side has room (e.g. a door against a wall).
    public Vector2 ArrivalFrom(int fromRoomIndex)
    {
        Door door = FindDoorTo(fromRoomIndex);
        if (door == null)
        {
            return PlayerStart;
        }

        ISprite sprite = PlayerSpriteFactory.Instance.CreateStandingRobotSprite(Direction.Right);
        const int gap = 8;
        int y = door.Bounds.Bottom - sprite.Height;
        List<Rectangle> solids = SolidBlockBounds();
        foreach (Door otherDoor in doors)
        {
            solids.Add(otherDoor.Bounds);
        }

        Rectangle bounds = WorldBounds;

        int rightStart = door.Bounds.Right + gap;
        Rectangle rightSide = new Rectangle(rightStart, bounds.Top, bounds.Right - rightStart, bounds.Height);
        if (rightSide.Width >= sprite.Width &&
            LevelSpawnSearch.TryFind(new Vector2(rightStart, y), sprite.Width, sprite.Height, rightSide, solids, out Vector2 right))
        {
            return right;
        }

        int leftEnd = door.Bounds.Left - gap;
        Rectangle leftSide = new Rectangle(bounds.Left, bounds.Top, leftEnd - bounds.Left, bounds.Height);
        if (leftSide.Width >= sprite.Width &&
            LevelSpawnSearch.TryFind(new Vector2(leftEnd - sprite.Width, y), sprite.Width, sprite.Height, leftSide, solids, out Vector2 left))
        {
            return left;
        }

        return PlayerStart;
    }

    public string Name => data.Name;

    // Locks the door leading back to the given room behind the player on their FIRST entry, so the
    // way out is barred until they produce a key. Once the player has unlocked it, the door stays
    // open on later entries. Marked LockedBehind so passing back through only requires holding a
    // key, not spending one.
    public void LockReturnDoor(int toRoomIndex)
    {
        if (Progress.IsDoorUnlocked(toRoomIndex))
        {
            return;
        }
        Door door = FindDoorTo(toRoomIndex);
        if (door == null)
        {
            return;
        }
        door.IsLocked = true;
        door.LockedBehind = true;
    }

}
