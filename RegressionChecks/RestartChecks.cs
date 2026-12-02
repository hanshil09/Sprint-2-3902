using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Core;
using ArmadilloGame.States;

internal static class RestartChecks
{
    public static void Run()
    {
        CheckRestart(GameState.GameOver);
        CheckRestart(GameState.Victory);
    }
    private static void CheckRestart(GameState endState)
    {
        GameState state = endState;
        KeyboardState keys = new KeyboardState();
        int starts = 0;
        int resets = 0;
        var menu = new MenuState(null, null,
            () => { starts++; state = GameState.Gameplay; },
            () => { resets++; state = GameState.StartMenu; },
            () => { }, () => { }, () => state, () => null, Color.Black, getKeyboardState: () => keys);
        var time = new GameTime();
        for (int cycle = 0; cycle < 3; cycle++)
        {
            state = endState;
            keys = new KeyboardState();
            menu.Open();
            keys = new KeyboardState(Keys.Enter);
            menu.Update(time);
            Require(state == endState, "Enter must not restart an end screen without resetting");
            keys = new KeyboardState(Keys.R);
            menu.Update(time);
            Require(state == GameState.StartMenu && resets == cycle + 1, "R must reset to the start menu");
            menu.Update(time);
            Require(resets == cycle + 1, "holding R must not reset repeatedly");
            keys = new KeyboardState(Keys.Enter);
            menu.Update(time);
            Require(state == GameState.Gameplay && starts == cycle + 1, "Enter after R must start the new game");
            menu.Update(time);
            Require(starts == cycle + 1, "holding Enter must not start repeatedly");
        }
        Console.WriteLine($"PASS: {endState} resets and starts correctly across three cycles");
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
