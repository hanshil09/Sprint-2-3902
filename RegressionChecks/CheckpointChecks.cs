using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

internal static class CheckpointChecks
{
    private static int passed;
    private static GameTime Step(double seconds) => new(TimeSpan.Zero, TimeSpan.FromSeconds(seconds));

    public static void Run()
    {
        var files = Directory.GetFiles("3902 proj/Content/Levels", "*.room")
            .Where(path => !path.EndsWith("test.room", StringComparison.Ordinal)).Order().ToArray();
        foreach (string path in files)
        {
            var parsed = LevelParser.Parse(File.ReadAllLines(path));
            Check(parsed.Success, Path.GetFileName(path) + ": valid camp marker");
            var level = new Level(parsed.Data);
            var checkpoints = new CheckpointManager();
            checkpoints.EnterRoom(level, 0);
            Check(checkpoints.Camp != null, Path.GetFileName(path) + ": camp found");
            Vector2 spawn = checkpoints.Camp.Respawn;
            Check(CheckpointPlacement.IsSafe(new Rectangle((int)spawn.X, (int)spawn.Y, 68, 80),
                level.Blocks, level.WorldBounds), Path.GetFileName(path) + ": permanent, clear respawn");
            Check(!level.DoorBounds.Any(door => door.Intersects(new Rectangle((int)spawn.X, (int)spawn.Y, 68, 80))),
                Path.GetFileName(path) + ": respawn avoids door triggers");
        }
        CheckLifecycle();
        CheckRespawn();
        Console.WriteLine($"{passed} checkpoint checks passed.");
    }

    private static Level TestLevel() => new(LevelParser.Parse(new[]
    {
        "[tiles]", "....................", "....................", "P....z..............",
        "....................", "GGGGGGGGGGGGGGGGGGGG"
    }).Data);

    private static void CheckLifecycle()
    {
        Level level = TestLevel();
        var manager = new CheckpointManager();
        manager.EnterRoom(level, 0);
        var player = new Player(manager.Camp.Respawn, level.Blocks, new ProjectileManager());
        player.Position -= new Vector2(0, 50);
        Check(!manager.Interact(player), "airborne activation rejected");
        player.Position = manager.Camp.Respawn;
        int health = player.Health;
        Check(manager.Interact(player) && manager.ActiveRoom == 0 && manager.IsActive
            && manager.Camp.Phase == CampPhase.Lighting, "checkpoint saves immediately while lighting starts");
        Check(!manager.Interact(player), "repeated input cannot restart lighting");
        Check(!manager.Update(Step(0.3)) && manager.Update(Step(0.3)), "lighting finishes after its delay");
        Check(manager.ActiveRoom == 0 && manager.IsActive && player.Health == health, "activation sets checkpoint without healing");
        Check(!manager.Interact(player), "active camp cannot grant repeated rewards");
        manager.EnterRoom(level, 1);
        manager.Interact(player);
        Check(manager.ActiveRoom == 1, "new camp replaces old checkpoint before animation finishes");
        manager.EnterRoom(level, 1);
        Check(manager.Camp.Phase == CampPhase.Lit && manager.IsActive, "saved camp survives leaving during animation");
        manager.EnterRoom(level, 0);
        Check(manager.Camp.Phase == CampPhase.Lit && !manager.IsActive, "previous camp remains lit but inactive");
        Check(manager.Interact(player) && manager.ActiveRoom == 0, "previous camp can become active again");
        manager.Reset();
        Check(!manager.ActiveRoom.HasValue && manager.Camp == null, "fresh run clears camps");
    }

    private static void CheckRespawn()
    {
        var level = TestLevel();
        var progress = level.Progress;
        progress.RecordCollectedItem("placed:test");
        progress.RecordDoorUnlocked(1);
        var projectiles = new ProjectileManager();
        var player = new Player(level.PlayerStart, level.Blocks, projectiles);
        player.TryAddItem(ItemKind.Key);
        player.TryAddItem(ItemKind.MaxHealthUp);
        player.UnlockWeapon(WeaponKind.Pistol);
        player.AddWeaponAmmo(WeaponKind.Pistol, 3);
        var inventory = player.Inventory;
        int ammo = player.WeaponAmmo(WeaponKind.Pistol);
        for (int hit = 0; hit < 100; hit++) player.TakeDamage();
        var initial = new Room(level, projectiles, new GameObjectCycler());
        var manager = new RoomManager(initial, 2, player,
            _ => new Room(new Level(LevelParser.Parse(new[] { "[tiles]", "P.z.................",
                "....................", "....................", "GGGGGGGGGGGGGGGGGGGG" }).Data, roomProgress: progress),
                new ProjectileManager(), new GameObjectCycler()));
        player.RestoreAtCamp();
        manager.RespawnAt(0, new Vector2(250, 428));
        Check(manager.ActiveRoom != initial && manager.ActiveRoomIndex == 0, "death rebuilds even the same room");
        Check(player.Health == player.MaxHealth && player.MaxHealth > 50, "return heals but preserves health upgrades");
        Check(player.Inventory == inventory && player.KeyCount == 1 && player.WeaponAmmo(WeaponKind.Pistol) == ammo,
            "return preserves inventory, keys and ammo without duplication");
        Check(manager.ActiveRoom.Level.Progress.HasCollectedItem("placed:test")
            && manager.ActiveRoom.Level.Progress.IsDoorUnlocked(1), "room progress and opened doors survive");
        var host = new PickupHost { Player = player };
        var protectedPlayer = new RespawnProtection(player, host);
        host.Player = protectedPlayer;
        Check(!protectedPlayer.TakeDamage() && protectedPlayer.IsInvincible, "respawn protection blocks damage");
        protectedPlayer.Update(Step(3));
        Check(host.Player == player, "respawn protection expires after three seconds");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("FAIL: " + message);
        passed++;
        Console.WriteLine("PASS: " + message);
    }
}
