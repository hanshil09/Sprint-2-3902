using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Commands;
using ArmadilloGame.Controllers;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.UI;

namespace ArmadilloGame.States
{
    // Handles the start, game-over and victory screens.
    internal sealed class MenuState : IGameState
    {
        private const double CampReturnSeconds = 3;

        private readonly ControlsOverlay overlay;
        private readonly GraphicsDevice graphics;
        private readonly Action start;
        private readonly Action reset;
        private readonly Action mute;
        private readonly Action quit;
        private IController controller;
        private readonly Func<GameState> state;
        private readonly Func<IPlayer> player;
        private readonly Color background;
        private readonly Action respawn;
        private readonly Func<bool> canRespawn;
        private double respawnSecondsRemaining;

        public MenuState(ControlsOverlay overlay, GraphicsDevice graphics,
            Action start, Action reset, Action mute, Action quit,
            Func<GameState> state, Func<IPlayer> player, Color background,
            Action respawn, Func<bool> canRespawn)
        {
            this.overlay = overlay;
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
        }

        public void Open()
        {
            GameState screen = state();
            bool hasCheckpoint = screen == GameState.GameOver && canRespawn();
            respawnSecondsRemaining = hasCheckpoint ? CampReturnSeconds : 0;
            KeyboardController keyboard = new KeyboardController();
            if (hasCheckpoint)
                keyboard.RegisterSinglePressCommand(Keys.Enter, new GameActionCommand(respawn));
            if (screen == GameState.StartMenu)
                keyboard.RegisterSinglePressCommand(Keys.Enter, new GameActionCommand(start));
            else
                keyboard.RegisterSinglePressCommand(Keys.R, new GameActionCommand(reset));
            keyboard.RegisterSinglePressCommand(Keys.M, new GameActionCommand(mute));
            keyboard.RegisterSinglePressCommand(new GameActionCommand(quit), Keys.Q, Keys.Escape);
            controller = keyboard;
        }

        public void Update(GameTime gameTime)
        {
            controller.Update();
            if (state() != GameState.GameOver || respawnSecondsRemaining <= 0) return;

            respawnSecondsRemaining -= gameTime.ElapsedGameTime.TotalSeconds;
            if (respawnSecondsRemaining <= 0) respawn();
        }

        public void Draw(SpriteBatch batch)
        {
            graphics.Clear(background);
            batch.Begin(samplerState: SamplerState.PointClamp);
            GameState screen = state();
            if (screen == GameState.GameOver)
                overlay.DrawGameOver(batch, graphics.Viewport, (int)Math.Ceiling(respawnSecondsRemaining));
            else
                overlay.DrawMenu(batch, graphics.Viewport, screen, player());
            batch.End();
        }
    }
}
