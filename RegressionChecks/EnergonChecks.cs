using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using Microsoft.Xna.Framework;

internal static class EnergonChecks
{
    public static void Run()
    {
        CheckChargeLimit();
        CheckAutopilot();
        Console.WriteLine("Energon checks passed.");
    }

    private static void CheckChargeLimit()
    {
        int pickups = 0;
        foreach (string path in Directory.GetFiles("3902 proj/Content/Levels", "*.room"))
        {
            if (Path.GetFileName(path) == "test.room") continue;
            LevelData level = LevelParser.Parse(File.ReadAllLines(path)).Data;
            pickups += level.Items.Count(item => item.Kind == ItemKind.Energon);
            pickups += level.CrateDrops.Count(drop => drop.Kind == ItemKind.Energon);
        }
        Check(pickups == 3, "the campaign has three Energon pickups");

        var inventory = new PlayerInventory();
        for (int i = 0; i < 3; i++)
        {
            Check(inventory.TryCollect(ItemKind.Energon), "charge is collectible");
            Check(inventory.TryUseEnergon(), "charge can be spent");
        }
        Check(inventory.EnergonCount == 0 && inventory.EnergonCollected == 3
            && !inventory.TryCollect(ItemKind.Energon) && !inventory.TryUseEnergon(),
            "spending charges keeps the victory total and cannot bypass the run cap");
    }

    private static void CheckAutopilot()
    {
        LevelData data = LevelParser.Parse(new[]
        {
            "[tiles]", "........................", "........................", "........................",
            "..P.....................", "........................", "GGGGGGGGGGGGGGGGGGGGGGGG"
        }).Data;
        var level = new Level(data);
        var projectiles = new ProjectileManager();
        var player = new Player(level.PlayerStart, level.Blocks, projectiles);
        var enemies = new GameObjectCycler();
        var room = new Room(level, projectiles, enemies);
        var autopilot = new EnergonAutopilot();
        const WeaponKind weapon = WeaponKind.Pistol;
        player.UnlockWeapon(weapon);
        player.TryAddItem(ItemKind.Energon);
        Check(!autopilot.TryStart(player, weapon, room, level.WorldBounds) && player.Inventory.EnergonCount == 1,
            "activation without a target preserves the charge");

        enemies.Add(new Enemy(player.Position + new Vector2(180, 0), level.Blocks,
            EntityFactory.CreateEnemyConfiguration(EnemyKind.Crawler), player, projectiles));
        Check(autopilot.TryStart(player, weapon, room, level.WorldBounds) && player.Inventory.EnergonCount == 0,
            "activation consumes exactly one charge");
        Check(!autopilot.TryStart(player, weapon, room, level.WorldBounds), "autopilot cannot stack");

        int ammo = player.WeaponAmmo(weapon);
        autopilot.Update(player, room, level.WorldBounds, new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(0.1)));
        Check(player.WeaponAmmo(weapon) == ammo - 1 && projectiles.Projectiles.Count == 1,
            "autopilot fires the player's weapon and spends a round");
        for (int i = 0; i < 25; i++)
        {
            autopilot.Update(player, room, level.WorldBounds, new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(0.1)));
        }
        Check(!autopilot.Active, "control returns after the burst");
    }

    private static void Check(bool passed, string description)
    {
        if (!passed) throw new InvalidOperationException("FAIL: " + description);
        Console.WriteLine("PASS: " + description);
    }
}
