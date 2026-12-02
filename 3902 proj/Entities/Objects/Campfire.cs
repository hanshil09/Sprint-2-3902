using System;
using Microsoft.Xna.Framework;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal enum CampPhase { Unlit, Lighting, Lit }

internal sealed class Campfire
{
    private const double LightingSeconds = 0.6;
    private const int InteractionRadius = 48;
    private double lightingTime;

    public Campfire(Vector2 position, Vector2 respawn)
    {
        Position = position;
        Respawn = respawn;
    }

    public Vector2 Position { get; }
    public Vector2 Respawn { get; }
    public CampPhase Phase { get; private set; }
    public double AnimationTime { get; private set; }

    public bool TryLight(IPlayer player)
    {
        if (Phase != CampPhase.Unlit || !CanInteract(player)) return false;

        Phase = CampPhase.Lighting;
        return true;
    }

    public bool Update(GameTime time)
    {
        AnimationTime += time.ElapsedGameTime.TotalSeconds;
        if (Phase != CampPhase.Lighting) return false;
        lightingTime += time.ElapsedGameTime.TotalSeconds;
        if (lightingTime < LightingSeconds) return false;

        Phase = CampPhase.Lit;
        return true;
    }

    public void MarkLit() => Phase = CampPhase.Lit;

    public bool CanInteract(IPlayer player)
    {
        Rectangle range = new Rectangle((int)Position.X - InteractionRadius,
            (int)Position.Y - InteractionRadius, 48 + 2 * InteractionRadius, 64 + InteractionRadius);
        Rectangle body = new Rectangle((int)player.Position.X, (int)player.Position.Y, player.Width, player.Height);
        return range.Intersects(body) && Math.Abs(body.Bottom - (Position.Y + 64)) <= 4;
    }
}
