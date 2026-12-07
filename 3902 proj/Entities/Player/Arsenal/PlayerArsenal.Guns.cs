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
    public void FireShot(bool angled)
    {
        player.PlaySound(GameSound.Shoot);

        ISprite shot = ProjectileSpriteFactory.Instance.CreateShotSprite(
            player.FacingLeft,
            angled);

        projectiles.Add(new EnergyProjectile(
            MuzzlePosition(shot),
            Forward(ShotSpeed),
            angled,
            player.FacingLeft,
            shot));

        // Recoil always pushes the player in the direction opposite of the shot.
        float recoil = player.FacingLeft ? ShotRecoilDistance : -ShotRecoilDistance;
        collisionManager.MovePlayerRecoil(player, recoil);
    }

    // Fires the pistol along the player's aim (free angle). The shot leaves from a muzzle offset
    // toward the aim and travels in a straight line; recoil pushes opposite the shot.
    public void FirePistol()
    {
        player.PlaySound(GameSound.PistolFire);

        Vector2 aim = player.AimDirection;
        ISprite shot = ProjectileSpriteFactory.Instance.CreateShotSprite(aim.X < 0f);
        Vector2 velocity = aim * ShotSpeed;

        projectiles.Add(new EnergyProjectile(AimedMuzzlePosition(shot, aim), velocity, false, aim.X < 0f, shot, PistolDamage));

        collisionManager.MovePlayerRecoil(player, -aim.X * ShotRecoilDistance);
    }

    // Fires a spread of pellets toward the aim: full damage point-blank, naturally less at range
    // as the pellets diverge. Short range, and recoil shoves the player opposite the shot.
    public void FireShotgunSpread()
    {
        player.PlaySound(GameSound.ShotgunFire);

        Vector2 aim = player.AimDirection;
        float baseAngle = MathF.Atan2(aim.Y, aim.X);
        float spread = MathHelper.ToRadians(ShotgunSpreadHalfAngleDegrees);

        for (int i = 0; i < ShotgunPelletCount; i++)
        {
            // Evenly spaced angles from -spread to +spread across the pellet count.
            float t = i / (float)(ShotgunPelletCount - 1);
            float angle = baseAngle + MathHelper.Lerp(-spread, spread, t);
            Vector2 direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            ISprite pellet = ProjectileSpriteFactory.Instance.CreateSpreadPelletSprite();
            projectiles.Add(new EnergyProjectile(AimedMuzzlePosition(pellet, direction),
                direction * ShotgunPelletSpeed, false, direction.X < 0f, pellet, ShotgunPelletDamage, ShotgunRange));
        }

        collisionManager.MovePlayerRecoil(player, -aim.X * ShotgunRecoilDistance);
    }

    public void FireShotgun(bool aimUp)
    {
        ISprite shot = ProjectileSpriteFactory.Instance.CreateShotSprite(player.FacingLeft);
        Vector2 position = aimUp
            ? new Vector2(player.Center.X - shot.Width / 2f, player.Position.Y - shot.Height)
            : MuzzlePosition(shot);
        Vector2 velocity = aimUp ? new Vector2(0, -ShotSpeed) : Forward(ShotSpeed);
        projectiles.Add(new ShotgunProjectile(position, velocity, shot));
        player.PlaySound(GameSound.ShotgunFire);
    }

}
