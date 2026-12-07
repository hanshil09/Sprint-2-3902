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
        activeBoomerang = new BoomerangProjectile(player.Center - new Vector2(sprite.Width, sprite.Height) / 2, direction,
            () => player.Center, sprite, () => player.PlaySound(GameSound.BoomerangImpact));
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

}
