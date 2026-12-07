using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal sealed partial class PlayerArsenal
{
    private const float ShotSpeed = 520f;
    private const float ShotRecoilDistance = 10f;
    private const int PistolDamage = 3;
    private const float OrbSpeed = 300f;
    private const float PiercingSpeed = 420f;
    private const float SpreadSpeed = 420f;
    private const float SpreadAngleDegrees = 18f;
    private const float MuzzleHeight = 0.3f;

    // Shotgun: a tight spread of pellets fired toward the aim, short range, with recoil.
    private const int ShotgunPelletCount = 5;
    private const int ShotgunPelletDamage = 2;      // 5 pellets x 2 = 10 at point blank; less as they spread.
    private const float ShotgunPelletSpeed = 600f;
    private const float ShotgunSpreadHalfAngleDegrees = 11f;
    private const float ShotgunRange = WeaponTuning.ShotgunRange;
    private const float ShotgunRecoilDistance = 22f;

    private readonly Player player;
    private readonly CollisionManager collisionManager;
    private IProjectileManager projectiles;
    private IReadOnlyList<IBlock> blocks;
    private BoomerangProjectile activeBoomerang;

    public PlayerArsenal(Player player, IProjectileManager projectiles, CollisionManager collisionManager,
        IReadOnlyList<IBlock> blocks)
    {
        this.player = player;
        this.projectiles = projectiles;
        this.collisionManager = collisionManager;
        this.blocks = blocks;
    }

    public void EnterRoom(IProjectileManager roomProjectiles, IReadOnlyList<IBlock> roomBlocks)
    {
        projectiles = roomProjectiles;
        blocks = roomBlocks;
        activeBoomerang = null;
    }

    private float Direction => player.FacingLeft ? -1f : 1f;

    private Vector2 Forward(float speed) => new Vector2(Direction * speed, 0);

    private Vector2 MuzzlePosition(ISprite projectileSprite)
    {
        float x = player.FacingLeft ? player.Position.X - projectileSprite.Width : player.Position.X + player.Width;
        float y = player.Position.Y + player.Height * MuzzleHeight;
        return new Vector2(x, y);
    }

    // Spawns a projectile just outside the player's body along the aim direction, centered on the
    // player, so aimed shots leave from the muzzle regardless of angle.
    private Vector2 AimedMuzzlePosition(ISprite projectileSprite, Vector2 aim)
    {
        float radius = MathF.Max(player.Width, player.Height) * 0.5f;
        Vector2 muzzle = player.Center + aim * radius;
        return new Vector2(muzzle.X - projectileSprite.Width / 2f, muzzle.Y - projectileSprite.Height / 2f);
    }
}
