using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using ArmadilloGame.States;

internal static class EagleArenaChecks
{
    private static GameTime Step(double seconds) => new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(seconds));
    private static void Check(string name, bool condition)
    {
        if (!condition)
        {
            throw new InvalidOperationException("FAIL: " + name);
        }
        Console.WriteLine("PASS: " + name);
    }
    public static void Run()
    {
        CheckBoost();
        CheckEagle();
        EagleAttackChecks.Run();
        CheckFire();
        Console.WriteLine("Eagle arena checks passed.");
    }
    private static void CheckBoost()
    {
        var boost = new AirBoost();
        Check("grounded boost is ignored", !boost.Update(0.016, true, true) && boost.IsReady);
        boost.Update(0.016, false, false);
        Check("airborne press starts boost", boost.Update(0.016, false, true) && !boost.IsReady);
        Check("boost ends after its short duration", !boost.Update(0.46, false, false));
        Check("second airborne press cannot boost again", !boost.Update(0.016, false, true));
        boost.Update(0.016, true, true);
        Check("landing recharges boost", boost.IsReady);
        Check("holding J through landing cannot auto-trigger", !boost.Update(0.016, false, true));
        boost.Update(0.016, false, false);
        Check("fresh press works after landing", boost.Update(0.016, false, true));
    }
    private static void CheckEagle()
    {
        var target = new StubPlayer { Position = new Vector2(300, 300) };
        var settings = new BossConfiguration
        {
            IsEagle = true,
            FreezeSeconds = 1,
            FreezeRecoverySeconds = 3,
            CreateSprite = (_, _, size) => new BossTestSprite(size),
            CreateProjectileSprite = () => new BossTestSprite(14)
        };
        var boss = new Boss(new Vector2(500, 100), target, new ProjectileManager(), settings);
        boss.Update(Step(2));
        Check("patrol changes to a visible warning", boss.State is EagleWarningState);
        var warning = (EagleWarningState)boss.State;
        Vector2 locked = warning.Destination;
        target.Position = new Vector2(700, 200);
        boss.Update(Step(0.2));
        Check("warning target stays locked when player moves", warning.Destination == locked);
        boss.Freeze();
        var frozenPosition = boss.Position;
        boss.Update(Step(0.5));
        Check("ice pauses boss movement and attack state", boss.IsFrozen && boss.Position == frozenPosition
            && ReferenceEquals(boss.State, warning));
        boss.Update(Step(0.6));
        Check("boss thaws after one second", !boss.IsFrozen);
        boss.Freeze();
        Check("freeze resistance prevents immediate refreeze", !boss.IsFrozen);
        boss.TakeDamage(15);
        Check("other weapons still damage frozen or thawed boss", boss.Health == 15);
        boss.Update(Step(3.1));
        boss.Freeze();
        Check("boss can freeze again after resistance ends", boss.IsFrozen);
        boss.TakeDamage(100);
        Check("defeat replaces attack state and removes hitbox", boss.IsDefeated
            && boss.Bounds.IsEmpty && boss.State is BossDefeatedState);
    }
    private static void CheckFire()
    {
        var player = new Player(Vector2.Zero, Array.Empty<IBlock>(), new ProjectileManager());
        player.TryAddItem(ItemKind.Shield);
        player.UseShield();
        var immunePlayer = new InvinciblePlayer(player, new PickupHost { Player = player });
        var fire = new ArenaFire(new Rectangle(0, 500, 960, 40));
        fire.OnPlayerContact(immunePlayer);
        Check("fire defeats even a shielded invincible player", player.Health == 0);
        var survivor = new Player(Vector2.Zero, Array.Empty<IBlock>(), new ProjectileManager());
        fire.IsActive = false;
        fire.OnPlayerContact(survivor);
        Check("extinguished fire has no collision and causes no damage", fire.Bounds.IsEmpty && survivor.Health > 0);
        var parsed = LevelParser.Parse(File.ReadAllLines("3902 proj/Content/Levels/fortress-07.room"));
        Check("burning canyon parses successfully", parsed.Success);
        string[] safeRoute = File.ReadAllLines("3902 proj/Content/Levels/fortress-07.room");
        safeRoute[^1] = new string('X', parsed.Data.Columns);
        Check("beacon reachable across ledges without touching the burning floor",
            ParkourCheck.CanReachExit(LevelParser.Parse(safeRoute).Data));
        var progress = new RoomProgress();
        var level = new Level(parsed.Data, new Random(1), progress);
        var projectiles = new ProjectileManager();
        var enemies = new GameObjectCycler();
        var boss = new Boss(new Vector2(400, 100), survivor, projectiles);
        enemies.Add(boss);
        var room = new Room(level, projectiles, enemies, survivor);
        boss.MinimumHealth = 0;
        boss.TakeDamage(100);
        room.Update(Step(0.016));
        Check("boss defeat extinguishes fire and unlocks beacon immediately", progress.BossDefeated
            && level.Goal.IsUnlocked && room.GetCollisionObjects(survivor).OfType<ArenaFire>().Single().Bounds.IsEmpty);
        var revisited = new Room(level, projectiles, new GameObjectCycler(), survivor);
        Check("defeated-boss progress keeps fire out on re-entry",
            revisited.GetCollisionObjects(survivor).OfType<ArenaFire>().Single().Bounds.IsEmpty);
    }
}
