using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using Microsoft.Xna.Framework;

internal static class AmmoCrateChecks
{
    public static void Run()
    {
        var parsed = LevelParser.Parse(new[] { "[tiles]", "...........", "...........", "...........",
            "...........", "P..a..d....", "GGGGGGGGGGG" });
        Check("ammo crates parse as breakable supply crates", parsed.Success && parsed.Data.CrateDrops.Count == 2
            && parsed.Data.CrateDrops.Any(p => p.Kind == ItemKind.PistolAmmo)
            && parsed.Data.CrateDrops.Any(p => p.Kind == ItemKind.ShotgunAmmo));
        var progress = new RoomProgress();
        var level = new Level(parsed.Data, roomProgress: progress);
        foreach (SupplyCrate crate in level.Blocks.OfType<SupplyCrate>())
        {
            var shot = new EnergyProjectile(Vector2.Zero, Vector2.UnitX, false, false, new StubSprite());
            shot.HitSolid(crate);
            Check("shooting breaks an ammo crate", crate.IsDestroyed);
        }
        var time = new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(1.0 / 60));
        level.Update(time);
        level.Update(time);
        Check("broken crates release one pickup each", level.Items.Count == 2);
        var player = new Player(level.PlayerStart, level.Blocks, new ProjectileManager());
        player.UnlockWeapon(WeaponKind.Pistol);
        player.UnlockWeapon(WeaponKind.Shotgun);
        int pistol = player.WeaponAmmo(WeaponKind.Pistol);
        int shotgun = player.WeaponAmmo(WeaponKind.Shotgun);
        foreach (var pickup in level.Items.ToArray())
        {
            player.Position = pickup.Position - new Vector2(0, player.Height - pickup.Bounds.Height);
            Check("player can collect the dropped ammo", level.CollectItems(player).Count == 1);
            Check("collected ammo cannot be counted twice", !pickup.TryCollect(player));
        }
        Check("red pack adds ten yellow-fire shots", player.WeaponAmmo(WeaponKind.Pistol) == pistol + 10);
        Check("blue ball adds three shotgun shots", player.WeaponAmmo(WeaponKind.Shotgun) == shotgun + 3);
        var revisit = new Level(parsed.Data, roomProgress: progress);
        Check("collected ammo stays cleared on revisit", revisit.Items.Count == 0
            && revisit.Blocks.OfType<SupplyCrate>().All(c => c.IsDestroyed));
        int total = 0;
        foreach (string path in Directory.GetFiles("3902 proj/Content/Levels", "*.room").Where(p => Path.GetFileName(p) != "test.room"))
        {
            LevelParseResult room = LevelParser.Parse(File.ReadAllLines(path));
            Check("room still parses: " + Path.GetFileName(path), room.Success);
            var runtime = new Level(room.Data);
            var spawn = new Rectangle((int)runtime.PlayerStart.X, (int)runtime.PlayerStart.Y, 68, 80);
            Check("ammo crates do not overlap the player spawn: " + Path.GetFileName(path),
                runtime.Blocks.OfType<SupplyCrate>().Where(c => c.ItemKind is ItemKind.PistolAmmo or ItemKind.ShotgunAmmo)
                    .All(c => !c.Bounds.Intersects(spawn)));
            total += room.Data.CrateDrops.Count(c => c.Kind is ItemKind.PistolAmmo or ItemKind.ShotgunAmmo);
        }
        Check("fourteen ammo crates are placed across the adventure", total == 14);
        Console.WriteLine("Ammo crate checks passed.");
    }
    private static void Check(string name, bool passed)
    {
        if (!passed)
        {
            throw new InvalidOperationException("FAIL: " + name);
        }
        Console.WriteLine("PASS: " + name);
    }
}
