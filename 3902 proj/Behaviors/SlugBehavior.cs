using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;

namespace ArmadilloGame.Behaviors;

// Reuses ledge-aware patrol movement rather than adding another collision algorithm.
internal sealed class SlugBehavior : GroundBehavior
{
    public override void Update(Enemy enemy, GameTime gameTime)
    {
        Patrol(enemy, gameTime);
        enemy.ApplyGravity(gameTime);
    }
}
