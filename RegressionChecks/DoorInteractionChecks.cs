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

        Console.WriteLine($"{passed} door interaction checks passed.");
    }
}
