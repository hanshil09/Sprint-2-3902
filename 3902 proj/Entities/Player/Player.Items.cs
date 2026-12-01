using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal partial class Player
{
    public bool TakeDamage()
    {
        int amount = PlayerHealth.DamageAmount;

        // The shield only helps while rolling: half damage in ball form, no effect otherwise.
        if (IsShieldActive && IsInBallForm)
        {
            amount = (amount + 1) / 2;
        }

        health.TakeDamage(amount);
        movement.ApplyKnockback();

        return true;
    }

    public bool TryAddItem(ItemKind kind) => inventory.TryCollect(kind, health);

    public bool UseMedkit()
    {
        if (!inventory.TryUseMedkit(health))
        {
            return false;
        }

        PlaySound(GameSound.Item);
        return true;
    }

    public bool UseShield()
    {
        if (!inventory.TryUseShield(shield))
        {
            return false;
        }

        PlaySound(GameSound.Item);
        return true;
    }

}
