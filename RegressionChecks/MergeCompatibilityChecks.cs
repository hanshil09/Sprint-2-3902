using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Core;
using ArmadilloGame.States;

internal static class MergeCompatibilityChecks
{
    public static void Run()
    {
        CheckMenu(false, false);
        CheckMenu(true, false);
        CheckMenu(false, true);
        var f = new BossStageFixture();
        var checkpoints = new CheckpointManager();
        checkpoints.EnterRoom(f.Level, 7);
        Check("boss arena keeps its campfire", f.Level.CampPositions.Count() == 1 && checkpoints.Camp != null);
        var camp = checkpoints.Camp;
        int floor = (int)camp.Respawn.Y + f.Player.Height;
        Check("camp and respawn stay on the safe entrance ledge", floor == 444 && camp.Position.Y + 64 == floor);
        f.Player.Position = camp.Respawn;
        Check("player can activate the boss room checkpoint", checkpoints.Interact(f.Player) && checkpoints.ActiveRoom == 7);
    }
    private static void CheckMenu(bool automatic, bool resetInstead)
    {
        GameState state = GameState.GameOver;
        KeyboardState keys = new KeyboardState();
        int returns = 0;
        int starts = 0;
        var menu = new MenuState(null, null,
            () => { starts++; state = GameState.Gameplay; },
            () => state = GameState.StartMenu,
            () => { }, () => { }, () => state, () => null, Color.Black,
            () => { returns++; state = GameState.Respawning; }, () => true, () => keys);
        menu.Open();
        if (resetInstead)
        {
            keys = new KeyboardState(Keys.R);
            menu.Update(Step(0.01));
            Check("R still opens start menu when a checkpoint is available", state == GameState.StartMenu);
            keys = new KeyboardState(Keys.Enter);
            menu.Update(Step(0.01));
            menu.Update(Step(4));
            Check("Enter starts fresh and cancels the old respawn countdown", starts == 1
                && returns == 0 && state == GameState.Gameplay);
        }
        else
        {
            if (automatic)
            {
                menu.Update(Step(2.9));
                Check("camp countdown waits before returning", returns == 0);
                menu.Update(Step(0.2));
            }
            else
            {
                keys = new KeyboardState(Keys.Enter);
                menu.Update(Step(0.01));
            }
            menu.Update(Step(4));
            Check("camp return runs once, with Enter or the countdown", returns == 1 && starts == 0
                && state == GameState.Respawning);
        }
    }
    private static GameTime Step(double seconds) => new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(seconds));
    private static void Check(string name, bool condition)
    {
        if (!condition)
        {
            throw new InvalidOperationException("FAIL: " + name);
        }
        Console.WriteLine("PASS: " + name);
    }
}
