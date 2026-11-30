using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Entities;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core
{
    internal class Level : ILevel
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
                blocks.Add(blockFactory.Create(placement, CellPosition(placement.Column, placement.Row)));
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
            PlacePlayerStart();
        }

        public IReadOnlyList<IBlock> Blocks => blocks;
        public IEnumerable<Rectangle> DoorBounds => doors.Select(door => door.Bounds);
        public IEnumerable<Vector2> CampPositions => data.Objects
            .Where(placement => placement.Kind == ObjectKind.Camp)
            .Select(placement => CellPosition(placement.Column, placement.Row));

        public IReadOnlyList<IItem> Items => items;

        public Vector2 PlayerStart { get; private set; }

        // Permanently unlocks the door leading to the given room (recorded in progress so it stays
        // open when the room is rebuilt) and opens it in the current room if present.
        public void UnlockDoorTo(int targetRoomIndex)
        {
            Progress.RecordDoorUnlocked(targetRoomIndex);
            Door door = doors.Find(d => d.TargetRoomIndex == targetRoomIndex);
            if (door != null)
            {
                door.IsLocked = false;
            }
        }

        // Prefer standing just to the right of the door, then just to the left, and finally fall
        // back to the level's start if neither side has room (e.g. a door against a wall).
        public Vector2 ArrivalFrom(int fromRoomIndex)
        {
            Door door = doors.Find(d => d.TargetRoomIndex == fromRoomIndex);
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
            Door door = doors.Find(d => d.TargetRoomIndex == toRoomIndex);
            if (door == null)
            {
                return;
            }
            door.IsLocked = true;
            door.LockedBehind = true;
        }

        public float Gravity => data.Gravity;

        // 0 for the first room up to 1 for the hardest; scales enemy health.
        public float DifficultyTier { get; }

        internal RoomProgress Progress { get; }

        // World-space pixel bounds of the whole room. The grid is anchored to the bottom of a
        // 540px screen, so rooms taller than one screen extend upward into negative Y.
        public Rectangle WorldBounds =>
            new Rectangle(0, ScreenHeight - data.Rows * TileSize, data.Columns * TileSize, data.Rows * TileSize);

        public bool HasIntactReinforcedCrate =>
            blocks.Exists(block => block is SupplyCrate { Kind: BlockKind.ReinforcedCrate, IsDestroyed: false });

        // The end-of-level beacon, or null when this room has none.
        public Goal Goal { get; }

        public void FillEnemyCycler(IGameObjectCycler cycler, IPlayer player, IProjectileManager projectiles,
            CollisionManager collisionManager)
        {
            List<Rectangle> occupied = SolidBlockBounds();
            occupied.Add(playerSpawnBounds);
            foreach (Placement<EnemyKind> placement in data.Enemies)
            {
                if (placement.Kind == EnemyKind.Warlord && Progress.BossDefeated)
                {
                    continue;
                }
                Point size = EntityFactory.SpawnSize(placement.Kind);
                // Skip an enemy that has nowhere to stand instead of crashing the whole level.
                if (!LevelSpawnSearch.TryFind(CellPosition(placement.Column, placement.Row),
                        size.X, size.Y, WorldBounds, occupied, out Vector2 start))
                {
                    continue;
                }
                IEnemy enemy = placement.Kind == EnemyKind.Warlord
                    ? new Boss(start, player, projectiles)
                    : new Enemy(start, blocks, EntityFactory.CreateEnemyConfiguration(placement.Kind, DifficultyTier), player,
                        projectiles, Gravity, collisionManager);
                cycler.Add(enemy);
                occupied.Add(new Rectangle((int)start.X, (int)start.Y, size.X, size.Y));
            }

        }

        public void FillEnemyCycler(IGameObjectCycler cycler, IPlayer player, IProjectileManager projectiles)
        {
            FillEnemyCycler(cycler, player, projectiles, null);
        }

        // Returns the items picked up this frame so power-ups can be applied by the game.
        public IReadOnlyList<IItem> CollectItems(IPlayer player)
        {
            Rectangle playerBounds = new Rectangle((int)player.Position.X, (int)player.Position.Y, player.Width, player.Height);
            List<IItem> collected = new List<IItem>();
            foreach (IItem item in items)
            {
                if (!playerBounds.Intersects(item.Bounds) || !item.TryCollect(player))
                {
                    continue;
                }
                collected.Add(item);
                if (itemProgressIds.TryGetValue(item, out string itemId))
                {
                    if (itemId.StartsWith("crate:", StringComparison.Ordinal))
                    {
                        Progress.RecordCollectedCrateDrop(itemId);
                    }
                    else
                    {
                        Progress.RecordCollectedItem(itemId);
                    }
                }
            }
            foreach (IItem item in collected)
            {
                items.Remove(item);
                itemProgressIds.Remove(item);
            }
            return collected;
        }

        // Spawns a key pickup at the given position (used when an enemy is defeated). The drop id
        // keeps the key from re-spawning once the player has collected it, even after leaving and
        // returning to the room.
        public void SpawnKeyDrop(Vector2 position, string dropId)
        {
            AddItem(ItemKind.Key, position, EnemyDropId(dropId));
        }

        // True once the key for this enemy drop has already been handed out this room lifetime so the
        // caller does not spawn a duplicate every frame the enemy stays destroyed.
        public bool HasSpawnedEnemyDrop(string dropId)
        {
            return spawnedEnemyDrops.Contains(EnemyDropId(dropId));
        }

        public void Update(GameTime gameTime)
        {
            blocks.ForEach(block => block.Update(gameTime));
            ReleaseCrateItems();
            items.ForEach(item => item.Update(gameTime));
            triggers.ForEach(trigger => trigger.Update(gameTime));
        }

        internal void RecordPendingCrateDrops()
        {
            foreach (IBlock block in blocks)
            {
                if (block is SupplyCrate crate && crate.TryReleaseItem(out _))
                {
                    Progress.RecordCrateOpened(crate.ProgressId);
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            blocks.ForEach(block => block.Draw(spriteBatch));
            triggers.ForEach(trigger => trigger.Draw(spriteBatch));
            items.ForEach(item => item.Draw(spriteBatch));
            doors.ForEach(door => door.Draw(spriteBatch));
        }

        public IReadOnlyList<IGameObject> GetCollisionObjects()
        {
            objs.Clear();
            objs.AddRange(blocks);
            objs.AddRange(items);
            objs.AddRange(doors);
            objs.AddRange(triggers);
            return objs.AsReadOnly();
        }

        private void ReleaseCrateItems()
        {
            foreach (IBlock block in blocks)
            {
                if (block is SupplyCrate crate && crate.TryReleaseItem(out ItemKind kind))
                {
                    Progress.RecordCrateOpened(crate.ProgressId);
                    AddItem(kind, block.Position, CrateDropId(crate.ProgressId));
                }
            }
        }

        private void AddItem(ItemKind kind, Vector2 position, string progressId)
        {
            if ((progressId.StartsWith("placed:", StringComparison.Ordinal)
                    || progressId.StartsWith("enemy:", StringComparison.Ordinal))
                && Progress.HasCollectedItem(progressId))
            {
                return;
            }
            if (progressId.StartsWith("enemy:", StringComparison.Ordinal))
            {
                spawnedEnemyDrops.Add(progressId);
            }
            IItem item = EntityFactory.CreateItem(kind, position);
            items.Add(item);
            itemProgressIds.Add(item, progressId);
        }

        private static string PlacedItemId(int column, int row) => $"placed:{column}:{row}";

        private static string EnemyDropId(string dropId) => $"enemy:{dropId}";

        private static string CrateId(int column, int row) => $"crate:{column}:{row}";

        private static string CrateDropId(string crateId) => $"{crateId}:drop";

        private void PlacePlayerStart()
        {
            ISprite playerSprite = PlayerSpriteFactory.Instance.CreateStandingRobotSprite(Direction.Right);
            Vector2 requested = CellPosition(data.PlayerColumn, data.PlayerRow);
            requested.Y += TileSize - playerSprite.Height;
            PlayerStart = LevelSpawnSearch.Find(requested,
                playerSprite.Width, playerSprite.Height, WorldBounds, SolidBlockBounds());
            playerSpawnBounds = new Rectangle((int)PlayerStart.X, (int)PlayerStart.Y, playerSprite.Width, playerSprite.Height);
        }

        private Vector2 CellPosition(int column, int row)
        {
            return new Vector2(column * TileSize, ScreenHeight - (data.Rows - row) * TileSize);
        }

        private List<Rectangle> SolidBlockBounds()
        {
            return blocks.FindAll(block => block.IsSolid).ConvertAll(block => block.Bounds);
        }
    }
}
