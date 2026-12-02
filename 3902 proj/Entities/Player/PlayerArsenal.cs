using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities
{
  
    internal sealed class PlayerArsenal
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
                float t = ShotgunPelletCount == 1 ? 0.5f : i / (float)(ShotgunPelletCount - 1);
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

        public void FireOrb(bool angled = false)
        {
            player.PlaySound(GameSound.Shoot);
            ISprite orb = ProjectileSpriteFactory.Instance.CreateOrbSprite(player.FacingLeft);
            projectiles.Add(new EnergyProjectile(MuzzlePosition(orb), Forward(OrbSpeed), angled, player.FacingLeft, orb));
        }

        public void FirePiercing(bool angled = false)
        {
            player.PlaySound(GameSound.Shoot);
            ISprite orb = ProjectileSpriteFactory.Instance.CreateOrbSprite(player.FacingLeft);
            projectiles.Add(new PiercingProjectile(MuzzlePosition(orb), Forward(PiercingSpeed), orb, angled));
        }

        public void FireIce(bool angled)
        {
            player.PlaySound(GameSound.Shoot);
            ISprite ice = ProjectileSpriteFactory.Instance.CreateIceSprite(player.FacingLeft);
            projectiles.Add(new IceProjectile(MuzzlePosition(ice), Forward(OrbSpeed), angled, player.FacingLeft, ice));
        }

        public void FireSpread()
        {
            player.PlaySound(GameSound.Shoot);
            foreach (float degrees in new[] { -SpreadAngleDegrees, 0f, SpreadAngleDegrees })
            {
                ISprite pellet = ProjectileSpriteFactory.Instance.CreateSpreadPelletSprite();
                float radians = MathHelper.ToRadians(degrees);
                Vector2 velocity = new Vector2(MathF.Cos(radians) * Direction, MathF.Sin(radians)) * SpreadSpeed;
                projectiles.Add(new EnergyProjectile(MuzzlePosition(pellet), velocity, false, player.FacingLeft, pellet));
            }
        }

        // Only one boomerang can be out at a time, like the boomerang in Zelda. It flies along the
        // aim snapped to the nearest 45 degrees.
        public void ThrowBoomerang()
        {
            if (activeBoomerang != null && activeBoomerang.IsActive)
            {
                return;
            }
            Vector2 direction = PlayerAim.SnapToOctant(player.AimDirection);
            ISprite sprite = ProjectileSpriteFactory.Instance.CreateBoomerangSprite();
            player.PlaySound(GameSound.BoomerangThrow);
            activeBoomerang = new BoomerangProjectile(AimedMuzzlePosition(sprite, direction), direction,
                () => player.Center, sprite);
            projectiles.Add(activeBoomerang);
        }

        public void DropBomb(float gravity, int blastLevel)
        {
            ISprite bomb = ProjectileSpriteFactory.Instance.CreateBombSprite();
            float x = player.Position.X + (player.Width - bomb.Width) / 2f;
            float y = player.Position.Y + player.Height - bomb.Height;
            projectiles.Add(new Bomb(new Vector2(x, y), bomb, blocks, gravity,
                () => ProjectileSpriteFactory.Instance.CreateExplosionSprite(blastLevel), collisionManager,
                player.IsInBallForm, () => player.PlaySound(GameSound.Explosion)));
        }

        public void ThrowMolotov(float charge)
        {
            ISprite sprite = ProjectileSpriteFactory.Instance.CreateBombSprite();
            player.PlaySound(GameSound.MolotovThrow);
            Vector2 aim = player.AimDirection;
            float speed = WeaponTuning.MolotovSpeed(charge);
            Vector2 launch = aim * speed;
            projectiles.Add(new MolotovProjectile(AimedMuzzlePosition(sprite, aim), launch, sprite,
                blocks, player.Gravity, collisionManager, () => player.PlaySound(GameSound.MolotovBurst)));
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
}
