using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal sealed class AscentPath
{
    private const double RevealInterval = 1.2;
    private readonly IReadOnlyList<AppearingPlatform> platforms;
    private readonly IPlayer player;
    private double timer;
    private int revealed;

    public AscentPath(IReadOnlyList<AppearingPlatform> platforms, IPlayer player)
    {
        this.platforms = platforms;
        this.player = player;
        foreach (AppearingPlatform platform in platforms)
        {
            platform.Protect(player);
        }
    }
    public Vector2 Summit => platforms[platforms.Count - 1].Position;
    public bool AtSummit
    {
        get
        {
            AppearingPlatform last = platforms[platforms.Count - 1];
            Rectangle feet = new Rectangle((int)player.Position.X + 16,
                (int)player.Position.Y + player.Height, player.Width - 32, 3);
            return last.IsSolid && feet.Intersects(last.Bounds);
        }
    }
    public void Update(GameTime time)
    {
        timer -= time.ElapsedGameTime.TotalSeconds;
        if (timer <= 0 && revealed < platforms.Count)
        {
            platforms[revealed].Reveal();
            revealed++;
            timer = RevealInterval;
        }
    }
    public void RevealAll()
    {
        foreach (AppearingPlatform platform in platforms)
        {
            platform.Reveal();
        }
    }
}
