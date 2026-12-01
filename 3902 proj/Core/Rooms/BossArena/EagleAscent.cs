using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using ArmadilloGame.States;

namespace ArmadilloGame.Core;

internal sealed class EagleAscent
{
    private readonly Boss boss;
    private readonly Level level;
    private readonly AscentPath path;
    public EagleAscent(Boss boss, Level level, IPlayer player)
    {
        this.boss = boss;
        this.level = level;
        path = new AscentPath(level.ArenaPlatforms, player);
        boss.MinimumHealth = boss.Configuration.MaximumHealth / 2;
    }
    public bool HasStarted { get; private set; }
    public bool ReachedSummit { get; private set; }
    public void Update(GameTime time, bool allowStart = true)
    {
        if (!HasStarted && allowStart && boss.IsEnraged)
        {
            HasStarted = true;
            boss.IsHidden = true;
            boss.State = new EagleGuardState(boss);
            level.Goal.Position = path.Summit + new Vector2(220, -64);
        }
        if (!HasStarted || ReachedSummit)
        {
            return;
        }
        path.Update(time);
        if (path.AtSummit)
        {
            ReachedSummit = true;
            boss.IsHidden = false;
            boss.MinimumHealth = 0;
            boss.HealthDisplayPosition = boss.Configuration.HealthHeartsPosition
                + new Vector2(0, level.WorldBounds.Top);
            boss.FlightTop = path.Summit.Y - 160;
            boss.FlightBottom = path.Summit.Y + 32;
            boss.Position = new Vector2(580, boss.FlightTop);
            boss.State = new EaglePatrolState(boss);
        }
    }
    public void Finish()
    {
        boss.IsHidden = false;
        boss.MinimumHealth = 0;
        path.RevealAll();
    }
}
