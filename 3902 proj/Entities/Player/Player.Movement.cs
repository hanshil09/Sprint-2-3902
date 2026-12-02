using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal partial class Player
{
    // Sets the aim from a world-space target point relative to the player's center,
    // and turns the player to face the aim's horizontal direction.
    public void SetAimTarget(Vector2 worldTarget)
    {
        aim.SetTarget(Center, worldTarget);
        if (!IsInBallForm)
        {
            Direction facing = Direction.Right;
            if (aim.Direction.X < 0f)
            {
                facing = Direction.Left;
            }
            if (movement.FaceToward(facing))
            {
                form.RefreshSprite();
            }
        }
    }

    public void Move(Direction direction)
    {
        if (MovementLocked)
        {
            return;
        }
        bool changed = movement.Move(direction);
        // In ball form there is no aiming, so the ball faces the way it rolls.
        if (IsInBallForm && (direction == Direction.Left || direction == Direction.Right))
        {
            changed |= movement.FaceToward(direction);
        }
        if (changed)
        {
            form.RefreshSprite();
        }
    }

    public void Jump()
    {
        if (movement.TryJump())
        {
            PlaySound(GameSound.Jump);
        }
    }

    public event System.Action<GameSound> SoundRequested;

    internal void PlaySound(GameSound sound) => SoundRequested?.Invoke(sound);

    public void Bounce(float speed) => movement.Bounce(speed);

    public void Shoot(bool angled) => form.Shoot(angled);

    public void UseItem(int itemNumber, bool angled = false) => form.UseItem(itemNumber, angled);

    public void Transform()
    {
        if (form.TryTransform(Height, Width))
        {
            PlaySound(GameSound.Transform);
        }
    }

}
