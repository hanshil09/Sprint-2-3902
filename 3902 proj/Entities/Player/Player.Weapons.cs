using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal partial class Player
{
    public void DropBomb() => Arsenal.DropBomb(movement.Gravity, Inventory.BombLevel);
    public bool TryUseKey() => inventory.TryUseKey();

    public bool IsWeaponUnlocked(WeaponKind kind) => weapons.IsUnlocked(kind);
    public int WeaponAmmo(WeaponKind kind) => weapons.Ammo(kind);
    public bool WeaponHasUnlimitedAmmo(WeaponKind kind) => weapons.IsAmmoFree(kind);
    public void UnlockWeapon(WeaponKind kind) => weapons.Unlock(kind);
    public void AddWeaponAmmo(WeaponKind kind, int amount) => weapons.AddAmmo(kind, amount);

    // Unlocks every weapon and removes ammo limits. Used by dev mode for testing.
    public void UnlockAllWeapons()
    {
        foreach (WeaponKind kind in System.Enum.GetValues<WeaponKind>())
        {
            weapons.Unlock(kind);
        }
        weapons.UnlimitedAmmo = true;
    }

    // Fires the given weapon when it is unlocked and loaded, spending one shot.
    public bool FireWeapon(WeaponKind kind)
    {
        if (!TrySpendShot(kind))
        {
            return false;
        }
        switch (kind)
        {
            case WeaponKind.Boomerang:
                Arsenal.ThrowBoomerang();
                break;
            case WeaponKind.Pistol:
                Arsenal.FirePistol();
                break;
            case WeaponKind.Shotgun:
                Arsenal.FireShotgunSpread();
                break;
            case WeaponKind.Molotov:
                // Molotovs are thrown with a charge; default to a full throw here.
                Arsenal.ThrowMolotov(1f);
                break;
        }
        return true;
    }

    // Throws a molotov with a charge fraction (0..1): longer charge = farther. Spends one molotov.
    public bool FireMolotov(float charge)
    {
        if (!TrySpendShot(WeaponKind.Molotov))
        {
            return false;
        }
        Arsenal.ThrowMolotov(charge);
        return true;
    }

    private bool TrySpendShot(WeaponKind kind)
    {
        if (IsInBallForm || !weapons.IsUnlocked(kind)) return false;
        if (weapons.TryConsume(kind)) return true;

        PlaySound(GameSound.EmptyTrigger);
        return false;
    }

    public bool UseShotgunCall() => inventory.TryUseShotgunCall();

    public bool FireShotgun(bool aimUp = false)
    {
        if (IsInBallForm || !inventory.TryFireShotgun())
        {
            return false;
        }
        Arsenal.FireShotgun(aimUp);
        return true;
    }

}
