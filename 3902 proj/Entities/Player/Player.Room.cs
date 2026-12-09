using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal partial class Player
{
    private readonly ArmadilloGame.Rendering.ShieldAuraRenderer shieldAura = new();
    public void EnterRoom(
        IReadOnlyList<IBlock> blocks,
        IProjectileManager projectiles,
        Vector2 position,
        float gravity = Physics.DefaultGravity)
    {
        movement.Reset();
        movement.SetGravity(gravity);

        collisionManager.SetBlocks(
            this,
            blocks,
            CollisionManager.PlayerFootInset);

        Arsenal.EnterRoom(projectiles, blocks);

        Position = position;
    }

    internal void RestoreAtCamp()
    {
        health.Restore();
        shield.Clear();
        movement.Reset();
        form.Reset();
        MovementLocked = false;
        SpeedScale = 1f;
    }

    internal void RefreshAppearance() => form.RefreshSprite();
    public void SetState(IPlayerState newState) => form.SetState(newState);

    public void Update(GameTime gameTime)
    {
        shield.Update(gameTime.ElapsedGameTime);
        shieldAura.Update(gameTime, IsShieldActive);
        if (movement.BeginFrame())
        {
            form.RefreshSprite();
        }

        movement.Update(gameTime, form.Speed, SpeedScale);

        form.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        form.Draw(spriteBatch);
        shieldAura.Draw(spriteBatch, this, shield.RemainingFraction);
    }
}
