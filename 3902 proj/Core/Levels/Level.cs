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

internal partial class Level : ILevel
{
    private const int ScreenHeight = 540;
    private const int TileSize = BlockSpriteFactory.BlockSize;

    private readonly LevelData data;
    private readonly List<IGameObject> objs;
    private readonly List<IBlock> blocks;
    private readonly List<IItem> items;
    private readonly Dictionary<IItem, string> itemProgressIds = new();
    private readonly HashSet<string> spawnedEnemyDrops = new();
    private readonly List<Door> doors = new();
    private readonly List<IPlayerTrigger> triggers;
    private Rectangle playerSpawnBounds;

    public Level(LevelData data, Random random = null, RoomProgress roomProgress = null, float difficultyTier = 0f)
    {
        ArgumentNullException.ThrowIfNull(data);
        this.data = data;
        DifficultyTier = difficultyTier;
        Progress = roomProgress ?? new RoomProgress();
        objs = new List<IGameObject>();
        blocks = new List<IBlock>();
        items = new List<IItem>();
        LevelBlockFactory blockFactory = new LevelBlockFactory(data, random, Progress);

        foreach (Placement<BlockKind> placement in data.Blocks)
        {
            Vector2 position = CellPosition(placement.Column, placement.Row);
            if (data.Name == ArenaLayout.RoomName && placement.Kind == BlockKind.Wood)
            {
                blocks.Add(new Block(position, new ArmadilloGame.Sprites.ArenaWoodSprite(), true, BlockKind.Wood));
            }
            else
            {
                blocks.Add(blockFactory.Create(placement, position));
            }
        }
        if (random != null)
        {
            //CrumblingPlatformLayout.Apply(blocks, data, CellPosition, random, blockFactory.ReinforcedSupply);
        }
        LevelObjects levelObjects = new LevelObjects(data.Objects, CellPosition, data.Gravity);
        blocks.AddRange(levelObjects.Platforms);
        triggers = levelObjects.Triggers;
        Goal = levelObjects.Goal;

        foreach (Placement<ItemKind> placement in data.Items)
        {
            AddItem(placement.Kind, CellPosition(placement.Column, placement.Row),
                PlacedItemId(placement.Column, placement.Row));
        }
        foreach (SupplyCrate crate in blocks.OfType<SupplyCrate>())
        {
            string dropId = CrateDropId(crate.ProgressId);
            if (crate.IsDestroyed && !Progress.HasCollectedCrateDrop(dropId))
            {
                AddItem(crate.ItemKind, crate.Position, dropId);
            }
        }
        foreach (Placement<DoorSpec> placement in data.Doors)
        {
            Door door = new Door(CellPosition(placement.Column, placement.Row), placement.Kind,
                BlockSpriteFactory.Instance.CreateDoorSprite(placement.Kind.Direction, false),
                BlockSpriteFactory.Instance.CreateDoorSprite(placement.Kind.Direction, true));
            // Keep a door that was already unlocked this game open when the room is rebuilt.
            if (door.TargetRoomIndex.HasValue && Progress.IsDoorUnlocked(door.TargetRoomIndex.Value))
            {
                door.IsLocked = false;
            }
            doors.Add(door);
        }
        ArenaPlatforms = ArenaLayout.Create(data.Name);
        blocks.AddRange(ArenaPlatforms);
        PlacePlayerStart();
    }

    public IReadOnlyList<IBlock> Blocks => blocks;

    public IReadOnlyList<IItem> Items => items;

    public Vector2 PlayerStart { get; private set; }

    public IReadOnlyList<AppearingPlatform> ArenaPlatforms { get; }
}
