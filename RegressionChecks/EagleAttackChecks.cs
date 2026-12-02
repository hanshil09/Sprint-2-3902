using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.States;

internal static class EagleAttackChecks
{
    public static void Run()
    {
        CheckCycle(false, 1);
        CheckCycle(true, 2);
    }
    private static void CheckCycle(bool enraged, int expectedWarnings)
    {
        var target = new StubPlayer { Position = new Vector2(300, 300) };
        var settings = new BossConfiguration
        {
            IsEagle = true,
            CreateSprite = (_, _, size) => new BossTestSprite(size),
            CreateProjectileSprite = () => new BossTestSprite(14)
        };
        var projectiles = new ProjectileManager();
        var boss = new Boss(new Vector2(500, 100), target, projectiles, settings);
        if (enraged)
        {
            boss.TakeDamage(15);
        }
        int warnings = 0;
        bool sawRecovery = false;
        bool returnedToPatrol = false;
        object previous = boss.State;
        var step = new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(1.0 / 60));
        for (int frame = 0; frame < 1200; frame++)
        {
            boss.Update(step);
            if (!ReferenceEquals(previous, boss.State) && boss.State is EagleWarningState)
            {
                warnings++;
            }
            sawRecovery |= boss.State is EagleRecoveryState;
            if (sawRecovery && boss.State is EaglePatrolState)
            {
                returnedToPatrol = true;
                break;
            }
            previous = boss.State;
        }
        if (warnings != expectedWarnings || !returnedToPatrol || projectiles.Projectiles.Count != 8)
        {
            throw new InvalidOperationException("Eagle cycle must warn before every dive, recover, and fire feather fans.");
        }
        Console.WriteLine($"PASS: eagle cycle has {expectedWarnings} warned dives and returns to patrol");
    }
}
