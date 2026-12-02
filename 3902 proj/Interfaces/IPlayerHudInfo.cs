using ArmadilloGame.Core;

namespace ArmadilloGame.Interfaces
{
    internal interface IPlayerHudInfo
    {
        int Health { get; }
        int MaxHealth { get; }
        int KeyCount { get; }

        bool IsWeaponUnlocked(WeaponKind kind);
    }
}
