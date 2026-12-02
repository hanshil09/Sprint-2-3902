using System;

namespace ArmadilloGame.Core
{
    internal sealed class LockedDoorSoundCooldown
    {
        private const double DurationMilliseconds = 1200;
        private double remainingMilliseconds;

        public bool TryStart()
        {
            if (remainingMilliseconds > 0)
            {
                return false;
            }

            remainingMilliseconds = DurationMilliseconds;
            return true;
        }

        public void Update(TimeSpan elapsed)
        {
            remainingMilliseconds = Math.Max(0, remainingMilliseconds - elapsed.TotalMilliseconds);
        }

        public void Reset()
        {
            remainingMilliseconds = 0;
        }
    }
}
