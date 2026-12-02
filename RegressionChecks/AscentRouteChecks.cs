using Microsoft.Xna.Framework;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using static BossStageFixture;

internal static class AscentRouteChecks
{
    public static void Run()
    {
        var f = new BossStageFixture();
        foreach (AppearingPlatform platform in f.Level.ArenaPlatforms)
        {
            platform.Reveal();
            platform.Update(Step(2));
        }
        f.Player.Position = new Vector2(608 - f.Player.Width / 2f, 316 - f.Player.Height);
        f.Player.Update(Step(1.0 / 60));
        foreach (AppearingPlatform target in f.Level.ArenaPlatforms)
        {
            BossStageFixture.Check("player can jump/boost to ledge at " + target.Position.Y, Reach(f.Player, target));
        }
    }
    private static bool Reach(Player player, AppearingPlatform target)
    {
        var boost = new AirBoost();
        float targetX = target.Bounds.Center.X;
        player.SetAimTarget(new Vector2(targetX, player.Position.Y));
        player.Jump();
        var step = Step(1.0 / 60);
        for (int frame = 0; frame < 240; frame++)
        {
            if (boost.Update(1.0 / 60, player.IsOnGround, frame == 12))
            {
                player.Bounce(AirBoost.LiftSpeed);
            }
            float offset = targetX - player.Center.X;
            if (offset < -4)
            {
                player.Move(Direction.Left);
            }
            else if (offset > 4)
            {
                player.Move(Direction.Right);
            }
            player.Update(step);
            if (frame > 10 && player.IsOnGround)
            {
                return Math.Abs(player.Position.Y + player.Height - target.Position.Y) < 2;
            }
        }
        return false;
    }
}
