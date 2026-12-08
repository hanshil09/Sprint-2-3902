using ArmadilloGame.Core;

namespace ArmadilloGame.Interfaces
{
    internal interface IPlayerHudInfo
    {
        int Health { get; }
        int MaxHealth { get; }
        int KeyCount { get; }

        PlayerInventoryView Inventory { get; }
        int WeaponAmmo(WeaponKind kind);
        bool WeaponHasUnlimitedAmmo(WeaponKind kind);
    }
}
