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
        if (IsShieldActive)
        {
            return false;
        }
        health.TakeDamage(PlayerHealth.DamageAmount);
        movement.ApplyKnockback();

        return true;
    }

    public bool TryAddItem(ItemKind kind) => inventory.TryCollect(kind, health);
    public bool TryUseEnergon() => inventory.TryUseEnergon();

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
