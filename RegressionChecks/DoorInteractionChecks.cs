using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;

internal static class DoorInteractionChecks
{
    public static void Run()
    {
        int passed = 0;
        void Check(string name, bool condition)
        {
            if (!condition) throw new InvalidOperationException("FAIL: " + name);
            Console.WriteLine("PASS: " + name);
            passed++;
        }

        var arrivalDoor = new Door(new Vector2(100, 100), DoorSpec.ToRoom(0, true),
            new StubSprite(), new StubSprite());
        var otherDoor = new Door(new Vector2(300, 100), DoorSpec.ToRoom(2, false),
            new StubSprite(), new StubSprite());
        var playerAtArrival = new Rectangle(85, 90, 20, 30);
        var guard = new DoorReentryGuard();
        guard.Arm(arrivalDoor, playerAtArrival);

        Check("arrival door is suppressed while the player remains nearby",
            guard.ShouldSuppress(arrivalDoor, playerAtArrival));
        Check("other doors are not suppressed by the arrival guard",
            !guard.ShouldSuppress(otherDoor, playerAtArrival));
        Check("arrival door stays suppressed while being crossed",
            guard.ShouldSuppress(arrivalDoor, new Rectangle(105, 90, 20, 30)));
        Check("arrival door is re-enabled after the player moves away",
            !guard.ShouldSuppress(arrivalDoor, new Rectangle(200, 90, 20, 30))
            && !guard.ShouldSuppress(arrivalDoor, new Rectangle(105, 90, 20, 30)));

        var soundCooldown = new LockedDoorSoundCooldown();
        Check("first locked-door contact can play its sound", soundCooldown.TryStart());
        Check("repeated contact is suppressed during the cooldown", !soundCooldown.TryStart());
        soundCooldown.Update(TimeSpan.FromMilliseconds(1000));
        Check("sound stays suppressed before the cooldown expires", !soundCooldown.TryStart());
        soundCooldown.Update(TimeSpan.FromMilliseconds(201));
        Check("sound can play again after the cooldown", soundCooldown.TryStart());

        CheckDoorRouting(Check);
        Console.WriteLine($"{passed} door interaction checks passed.");
    }

    private static void CheckDoorRouting(Action<string, bool> check)
    {
        var level = new Level(LevelParser.Parse(new[]
        {
            "[tiles]", "..........", "P.........", "..........", "..........", "GGGGGGGGGG"
        }).Data);
        var projectiles = new ProjectileManager();
        var player = new Player(level.PlayerStart, level.Blocks, projectiles);
        var room = new Room(level, projectiles, new GameObjectCycler());
        var rooms = new RoomManager(room, 3, player, _ => throw new InvalidOperationException());
        var sounds = new List<GameSound>();
        var interaction = new DoorInteraction(sounds.Add);

        Door regularLock = MakeDoor(DoorSpec.ToRoom(1, true));
        check("a regular lock rejects a player with no key", Touch(regularLock) == null && regularLock.IsLocked);
        check("repeated locked door contact plays only one cue",
            Touch(regularLock) == null && sounds.SequenceEqual(new[] { GameSound.DoorLocked }));
        player.TryAddItem(ItemKind.Key);
        check("a regular lock spends a key and persists the unlock",
            Touch(regularLock) == 1 && player.KeyCount == 0 && !regularLock.IsLocked && level.Progress.IsDoorUnlocked(1)
            && sounds.Last() == GameSound.DoorUnlock);
        check("the same door remains usable without another key", Touch(regularLock) == 1 && sounds.Count == 2);

        Door entranceLock = MakeDoor(DoorSpec.ToRoom(2, true));
        entranceLock.LockedBehind = true;
        check("a door locked on entry requires holding a key", Touch(entranceLock) == null);
        player.TryAddItem(ItemKind.Key);
        check("a door locked on entry preserves the key",
            Touch(entranceLock) == 2 && player.KeyCount == 1 && !entranceLock.LockedBehind);
        check("relative doors use the room manager's wrapping order",
            Touch(MakeDoor(DoorSpec.Relative(-1))) == 2 && Touch(MakeDoor(DoorSpec.Relative(1))) == 1);
        check("a destination outside the playable room list is ignored",
            Touch(MakeDoor(DoorSpec.ToRoom(7, true))) == null && player.KeyCount == 1);

        interaction.StartArrivalCooldown();
        interaction.RecordContact(regularLock);
        check("contact waits until the frame after the arrival cooldown expires",
            Update(600) == null && Update() == null && Touch(regularLock) == 1);

        static Door MakeDoor(DoorSpec spec) => new(Vector2.Zero, spec, new StubSprite(), new StubSprite());

        int? Touch(Door door)
        {
            interaction.RecordContact(door);
            return Update();
        }

        int? Update(int milliseconds = 0) =>
            interaction.Update(TimeSpan.FromMilliseconds(milliseconds), player,
                new Rectangle(0, 0, player.Width, player.Height), rooms);
    }
}
