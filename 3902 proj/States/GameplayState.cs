
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ArmadilloGame.States
{
    internal sealed class GameplayState : IGameState
    {
        // update responsibilities
        private readonly Action<GameTime> updateFilmGrain;
        private readonly Action setShotgunAim;
        private readonly Func<bool> isShotgunActive;
        private readonly Action<GameTime> updateShotgun;
        private readonly Action updateSelfieShortcut;
        private readonly Func<bool> isGameplay;
        private readonly Action<GameTime> updateGameplayFrame;

        // draw responsibilities
        private readonly Func<Room> getActiveRoom;
        private readonly Action<Room> drawWorld;
        private readonly Action<SpriteBatch> drawOverlay;
        private readonly Action<Room> drawHud;

        public GameplayState(
            Action<GameTime> updateFilmGrain,
            Action setShotgunAim,
            Func<bool> isShotgunActive,
            Action<GameTime> updateShotgun,
            Action updateSelfieShortcut,
            Func<bool> isGameplay,
            Action<GameTime> updateGameplayFrame,
            SpriteBatch spriteBatch,
            Func<Room> getActiveRoom,
            Action<Room> drawWorld,
            Action<SpriteBatch> drawOverlay,
            Action<Room> drawHud)
        {
            this.updateFilmGrain = updateFilmGrain;
            this.setShotgunAim = setShotgunAim;
            this.isShotgunActive = isShotgunActive;
            this.updateShotgun = updateShotgun;
            this.updateSelfieShortcut = updateSelfieShortcut;
            this.isGameplay = isGameplay;
            this.updateGameplayFrame = updateGameplayFrame;

            this.getActiveRoom = getActiveRoom;
            this.drawWorld = drawWorld;
            this.drawOverlay = drawOverlay;
            this.drawHud = drawHud;
        }

        public void Update(GameTime gameTime)
        {
            updateFilmGrain(gameTime);
            setShotgunAim();

            if (isShotgunActive())
            {
                updateShotgun(gameTime);
                return;
            }

            updateSelfieShortcut();

            if (isGameplay())
            {
                updateGameplayFrame(gameTime);
            }
        }

        public void Draw(SpriteBatch batch)
        {
            Room room = getActiveRoom();

            drawWorld(room);

            batch.Begin(samplerState: SamplerState.PointClamp);
            drawOverlay(batch);
            drawHud(room);
            batch.End();
        }
    }
}
