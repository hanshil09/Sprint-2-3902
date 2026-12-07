using System;

namespace ArmadilloGame.Entities;

internal sealed class PlayerShield
{
    private const double DurationMilliseconds = 10000;
    private double remainingMilliseconds;

    public bool IsActive => remainingMilliseconds > 0;
    public float RemainingFraction => (float)(remainingMilliseconds / DurationMilliseconds);

    public void Start() => remainingMilliseconds = DurationMilliseconds;
    public void Clear() => remainingMilliseconds = 0;

    public void Update(TimeSpan elapsed)
    {
        remainingMilliseconds = Math.Max(0, remainingMilliseconds - elapsed.TotalMilliseconds);
    }
}
