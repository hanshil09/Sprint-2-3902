using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal sealed class CheckpointManager
{
    private readonly HashSet<int> litCamps = new();
    private int currentRoom;
    public int? ActiveRoom { get; private set; }
    public Vector2 Respawn { get; private set; }
    public Campfire Camp { get; private set; }
    public bool IsActive => Camp != null && ActiveRoom == currentRoom;

    public void EnterRoom(Level level, int roomIndex)
    {
        currentRoom = roomIndex;
        Camp = null;
        foreach (Vector2 requested in level.CampPositions)
        {
            if (!CheckpointPlacement.TryFind(requested, level.Blocks, level.WorldBounds,
                out Vector2 position, out Vector2 spawn, level.DoorBounds.ToArray())) continue;
            Camp = new Campfire(position, spawn);
            if (litCamps.Contains(roomIndex)) Camp.MarkLit();
            break;
        }
    }

    public bool Interact(IPlayer player)
    {
        if (Camp == null || IsActive) return false;
        if (!Camp.TryLight(player) && (Camp.Phase != CampPhase.Lit || !Camp.CanInteract(player))) return false;
        Activate();
        return true;
    }

    public bool Update(GameTime time) => Camp?.Update(time) == true;

    public void Reset()
    {
        litCamps.Clear();
        ActiveRoom = null;
        Camp = null;
    }

    private void Activate()
    {
        litCamps.Add(currentRoom);
        ActiveRoom = currentRoom;
        Respawn = Camp.Respawn;
    }
}
