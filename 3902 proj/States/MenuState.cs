using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Commands;
using ArmadilloGame.Controllers;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.UI;

namespace ArmadilloGame.States;

// Supports start, victory, and death with an optional camp checkpoint.
internal sealed partial class MenuState : IGameState
{
    private const double CampReturnSeconds = 3;
    private readonly ControlsOverlay overlay;
    private readonly OutfitMenu outfitMenu;
    private readonly GraphicsDevice graphics;
    private readonly Action start;
    private readonly Action reset;
    private readonly Action mute;
    private readonly Action quit;
    private readonly Func<KeyboardState> getKeyboardState;
    private readonly Func<GameState> state;
    private readonly Func<IPlayer> player;
    private readonly Color background;
    private readonly Action respawn;
    private readonly Func<bool> canRespawn;
    private IController controller;
    private double respawnSecondsRemaining;

    public MenuState(ControlsOverlay overlay, GraphicsDevice graphics,
        Action start, Action reset, Action mute, Action quit,
        Func<GameState> state, Func<IPlayer> player, Color background,
        Action respawn = null, Func<bool> canRespawn = null,
        Func<KeyboardState> getKeyboardState = null, OutfitMenu outfitMenu = null)
    {
        this.overlay = overlay;
        this.outfitMenu = outfitMenu;
        this.graphics = graphics;
        this.start = start;
        this.reset = reset;
        this.mute = mute;
        this.quit = quit;
        this.state = state;
        this.player = player;
        this.background = background;
        this.respawn = respawn;
        this.canRespawn = canRespawn;
        this.getKeyboardState = getKeyboardState;
    }
    public void Open()
    {
        GameState screen = state();
        bool hasCheckpoint = screen == GameState.GameOver && respawn != null && canRespawn?.Invoke() == true;
        respawnSecondsRemaining = 0;
        KeyboardController keyboard = new KeyboardController(getKeyboardState);
        if (hasCheckpoint)
        {
            respawnSecondsRemaining = CampReturnSeconds;
            keyboard.RegisterSinglePressCommand(Keys.Enter, new GameActionCommand(respawn));
        }
        if (screen == GameState.StartMenu)
        {
            keyboard.RegisterSinglePressCommand(Keys.Enter, new GameActionCommand(start));
            outfitMenu?.Open();
            if (overlay != null)
            {
                keyboard.RegisterSinglePressCommand(new GameActionCommand(overlay.ToggleHelp), Keys.F1, Keys.H);
            }
        }
        else
        {
            keyboard.RegisterSinglePressCommand(Keys.R, new GameActionCommand(ResetToStartMenu));
        }
        keyboard.RegisterSinglePressCommand(Keys.M, new GameActionCommand(mute));
        keyboard.RegisterSinglePressCommand(new GameActionCommand(quit), Keys.Q, Keys.Escape);
        controller = keyboard;
    }
    private void ResetToStartMenu()
    {
        reset();
        Open();
    }
    public void Update(GameTime gameTime)
    {
        controller.Update();
        if (state() == GameState.StartMenu)
        {
            outfitMenu?.Update(graphics.Viewport);
        }
        if (state() != GameState.GameOver || respawnSecondsRemaining <= 0)
        {
            return;
        }
        respawnSecondsRemaining -= gameTime.ElapsedGameTime.TotalSeconds;
        if (respawnSecondsRemaining <= 0)
        {
            respawn?.Invoke();
        }
    }
}
