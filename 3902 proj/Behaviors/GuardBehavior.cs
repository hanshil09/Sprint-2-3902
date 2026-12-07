using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Behaviors
{
    internal sealed class GuardBehavior : IEnemyBehavior
    {
        private readonly bool airborne;
        private double shotTimer;
        private readonly SentinelFlight flight = new SentinelFlight();
        private int burstRemaining = 3;

        public GuardBehavior(bool airborne) => this.airborne = airborne;

        public void Update(Enemy enemy, GameTime gameTime)
        {
            double elapsed = gameTime.ElapsedGameTime.TotalSeconds;
            enemy.Face(enemy.DirectionToTarget);
            if (airborne)
            {
                flight.Update(enemy, (float)elapsed);
            }
            else
            {
                enemy.ApplyGravity(gameTime);
            }
            shotTimer -= elapsed;
            if (shotTimer <= 0 && enemy.CanSeeTarget(enemy.Stats.SightRange, 540))
            {
                enemy.LaunchProjectile();
                burstRemaining--;
                shotTimer = burstRemaining > 0 ? .25 : 2.5;
                if (burstRemaining == 0) burstRemaining = 3;
            }
        }
    }
}
