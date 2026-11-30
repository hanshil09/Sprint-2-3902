using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Core;

namespace ArmadilloGame.Interfaces
{
    internal interface IPlayer : IGameObject
    {
        int Width { get; }

        int Height { get; }
        bool IsInBallForm { get; }

        Direction Facing { get; }

        // Unit vector toward the aim point (mouse) in world space.
        Vector2 AimDirection { get; }

        // Updates the aim from a world-space target point.
        void SetAimTarget(Vector2 worldTarget);

        // Center of the player in world space.
        Vector2 Center { get; }

        // Current fall gravity, used by thrown-weapon arcs.
        float Gravity { get; }

        int Health { get; }

        int MaxHealth { get; }





        PlayerInventoryView Inventory { get; }
        int KeyCount { get; }
        bool IsShieldActive { get; }

        // True while a power-up makes the player immune to damage; contact then damages enemies instead.
        bool IsInvincible { get; }

        // Multiplier applied to the current form's movement speed (Turbo Boost raises it temporarily).
        float SpeedScale { get; set; }

        void Move(Direction direction);

        void Jump();

        // Launches the player upward even when airborne (spring pads).
        void Bounce(float speed);

        void Shoot(bool angled);

        void UseItem(int itemNumber, bool angled = false);

        void Transform();

        bool TakeDamage();

        bool TryAddItem(ItemKind kind);

        bool UseMedkit();

        bool UseShield();

        bool UseShotgunCall();

        bool FireShotgun(bool aimUp = false);
        bool FirePistol();

        // Weapon loadout: unlock state, ammo, and firing the selected weapon.
        bool IsWeaponUnlocked(WeaponKind kind);
        int WeaponAmmo(WeaponKind kind);
        bool WeaponHasUnlimitedAmmo(WeaponKind kind);
        void UnlockWeapon(WeaponKind kind);
        void AddWeaponAmmo(WeaponKind kind, int amount);
        void UnlockAllWeapons();
        bool FireWeapon(WeaponKind kind);

        // Throws a molotov with a charge fraction (0..1); longer charge throws farther.
        bool FireMolotov(float charge);

        // When true the player is rooted (used while charging a throw).
        bool MovementLocked { get; set; }

        // Spends one key to open a locked door; returns false when the player has none.
        bool TryUseKey();

        void EnterRoom(IReadOnlyList<IBlock> blocks, IProjectileManager projectiles, Vector2 position, float gravity = Physics.DefaultGravity);
    }
}
