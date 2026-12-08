using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using ArmadilloGame.UI;

namespace ArmadilloGame.Core;

// Room-specific rules: a lethal floor and one boost per landing. Other rooms are unaffected.
internal sealed class BurningArena
{
    private readonly Player player;
    private readonly GameObjectCycler enemies;
    private readonly EagleEncounter encounter;
    private readonly ArenaFire fire;
    private readonly AirBoost boost = new AirBoost();
    private readonly RoomProgress progress;

    public BurningArena(Level level, IPlayer target, GameObjectCycler enemies, IProjectileManager projectiles)
    {
        this.enemies = enemies;
        while (target is PlayerDecorator decorator)
        {
            target = decorator.Inner;
        }
        player = target as Player;
        Boss boss = enemies.Objects.OfType<Boss>().FirstOrDefault();
        if (boss != null && level.ArenaPlatforms.Count > 0)
        {
            encounter = new EagleEncounter(boss, level, target, projectiles);
        }
        else
        {
            foreach (AppearingPlatform platform in level.ArenaPlatforms)
            {
                platform.Protect(target);
                platform.Reveal();
            }
            if (level.ArenaPlatforms.Count > 0 && level.Goal != null)
            {
                level.Goal.Position = level.ArenaPlatforms[level.ArenaPlatforms.Count - 1].Position
                    + new Vector2(220, -64);
            }
        }
        progress = level.Progress;
        Rectangle world = level.WorldBounds;
        fire = new ArenaFire(new Rectangle(world.Left, world.Bottom - ArenaFire.Height,
            world.Width, ArenaFire.Height));
        fire.IsActive = !progress.BossDefeated;
    }
    public IGameObject Fire => fire;
    public void AddCollisionObjects(List<IGameObject> objects)
    {
        objects.Add(fire);
        encounter?.AddCollisionObjects(objects);
    }
    public void Update(GameTime time)
    {
        fire.IsActive = !progress.BossDefeated;
        fire.Update(time);
        encounter?.Update(time);
        if (progress.BossDefeated)
        {
            ArenaResidents.Clear(enemies.Objects);
        }
        if (player == null || player.Health <= 0)
        {
            return;
        }
        bool thrust = boost.Update(time.ElapsedGameTime.TotalSeconds,
            player.IsOnGround, Keyboard.GetState().IsKeyDown(Keys.J));
        if (thrust)
        {
            player.Bounce(AirBoost.LiftSpeed);
        }
    }
    public void Draw(SpriteBatch batch, bool showHud)
    {
        fire.Draw(batch);
        encounter?.Draw(batch);
        if (!showHud) return;

        Vector2 position = new Vector2(16, 108);
        if (player != null && player.Position.Y < 0)
        {
            position.Y = player.Position.Y + player.Height + 44;
        }
        ArenaHud.Draw(batch, boost, fire.IsActive, position, encounter?.Instruction);
    }
}
