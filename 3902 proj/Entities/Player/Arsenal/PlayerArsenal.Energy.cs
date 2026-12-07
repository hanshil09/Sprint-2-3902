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

}
