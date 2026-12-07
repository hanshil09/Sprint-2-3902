using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;

internal static class ShieldProtectionChecks
{
    public static void Run()
    {
        var player = new Player(new Vector2(200, 100), Array.Empty<IBlock>(), new ProjectileManager());
        player.TryAddItem(ItemKind.Shield);
        Check("manual activation spends one shield", player.UseShield() && player.Inventory.ShieldCount == 0);
        int health = player.Health;
        Check("standing form takes no shielded damage", !player.TakeDamage() && player.Health == health);
        player.Transform();
        Check("ball form takes no shielded damage", !player.TakeDamage() && player.Health == health);
        new ArenaFire(new Rectangle(0, 0, 960, 40)).OnPlayerContact(player);
        Check("boss-room fire respects an active shield", player.Health == health);
        var timer = new PlayerShield();
        timer.Start();
        Check("shield starts at full brightness", timer.RemainingFraction == 1);
        timer.Update(TimeSpan.FromSeconds(5));
        Check("shield fades to half brightness after five seconds", timer.IsActive && timer.RemainingFraction == 0.5f);
        timer.Update(TimeSpan.FromSeconds(4.99));
        Check("shield still protects just before ten seconds", timer.IsActive);
        timer.Update(TimeSpan.FromSeconds(0.01));
        Check("protection and glow end at ten seconds", !timer.IsActive && timer.RemainingFraction == 0);
        player.Update(new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(10)));
        Check("normal damage resumes after expiry", player.TakeDamage() && player.Health < health);
        Console.WriteLine("9 shield protection checks passed.");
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
