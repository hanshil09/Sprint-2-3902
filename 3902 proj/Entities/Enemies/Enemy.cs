using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;
using ArmadilloGame.States;

namespace ArmadilloGame.Entities
{
    internal class Enemy : IEnemy
    {
        private const int ScreenWidth = 960;
        private const int ScreenHeight = 540;
        private readonly CollisionManager collisionManager;
        private readonly Physics physics;
        private readonly IProjectileManager projectiles;
        private readonly Dictionary<Direction, ISprite> directionalSprites;
        private int health;
        private readonly EnemyFreeze freeze = new EnemyFreeze();

        public Enemy(Vector2 position, IReadOnlyList<IBlock> blocks, EnemyConfiguration configuration, IPlayer target,
            IProjectileManager projectiles, float gravity = Physics.DefaultGravity, CollisionManager collisionManager = null)
        {
            Position = position;
            Home = position;
            Kind = configuration.Kind;
            Tint = Color.White;
            Stats = configuration.Stats;
            Behavior = configuration.Behavior;
            Target = target;
            this.collisionManager = collisionManager ?? new CollisionManager(ScreenWidth, ScreenHeight);
            this.collisionManager.SetBlocks(this, blocks);
            this.projectiles = projectiles;
            physics = new Physics(gravity);
            health = configuration.StartingHealth;
            directionalSprites = new Dictionary<Direction, ISprite>
            {
                [Direction.Left] = EnemySpriteFactory.Instance.CreateEnemySprite(Kind, Tint, true),
                [Direction.Right] = EnemySpriteFactory.Instance.CreateEnemySprite(Kind, Tint, false)
            };
            State = new LeftWalkingEnemyState(this);
        }

        public ISprite Sprite { get; set; }

        public ISprite GetDirectionalSprite(Direction direction) => directionalSprites[direction];

        public IEnemyState State { get; set; }

        public IEnemyBehavior Behavior { get; }

        public EnemyStats Stats { get; }

        public IPlayer Target { get; }

        public EnemyKind Kind { get; }

        public Color Tint { get; }

        public Vector2 Position { get; set; }

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

        public bool IsDestroyed => State is DestroyedEnemyState;

        public Vector2 Home { get; }
        public Rectangle WorldBounds => collisionManager.WorldBounds;

        public int Facing
        {
            get
            {
                return State.Facing;
            }
        }

        public bool IsOnGround
        {
            get => collisionManager.IsOnGround(this);
        }

        public int Width
        {
            get
            {
                return Sprite.Width;
            }
        }

        public int Height
        {
            get
            {
                return Sprite.Height;
            }
        }

        public Vector2 Center
        {
            get
            {
                return new Vector2(Position.X + Width / 2f, Position.Y + Height / 2f);
            }
        }

        public Vector2 TargetCenter
        {
            get
            {
                return new Vector2(Target.Position.X + Target.Width / 2f, Target.Position.Y + Target.Height / 2f);
            }
        }

        public int DirectionToTarget
        {
            get
            {
                return TargetCenter.X >= Center.X ? 1 : -1;
            }
        }

        public float HorizontalDistanceToTarget
        {
            get
            {
                return System.Math.Abs(TargetCenter.X - Center.X);
            }
        }

        public bool CanSeeTarget(float range, float verticalTolerance)
        {
            Vector2 offset = TargetCenter - Center;
            return System.Math.Abs(offset.X) <= range && System.Math.Abs(offset.Y) <= verticalTolerance;
        }

        public void Face(int direction)
        {
            if (direction != 0 && direction != State.Facing)
            {
                State.ChangeDirection();
            }
        }

        public void MoveBy(float distance)
        {
            Position = collisionManager.MoveHorizontally(this, Position, Width, Height, distance,
                WorldBounds.Left, WorldBounds.Right - Width);
        }

        public bool FlyHorizontally(float distance)
        {
            // flying enemies do not use gravity so their movement checks solid blocks directly
            if (distance == 0)
            {
                return false;
            }
            float desired = Position.X + distance;
            float x = collisionManager.MoveHorizontally(this, Position, Width, Height, distance,
                WorldBounds.Left, WorldBounds.Right - Width).X;
            bool blocked = x != desired;
            Position = new Vector2(x, Position.Y);
            return blocked;
        }

        public bool FlyVertically(float distance)
        {
            if (distance == 0)
            {
                return false;
            }
            float desired = Position.Y + distance;
            float y = collisionManager.MoveVertically(this, Position, Width, Height, distance,
                WorldBounds.Top, WorldBounds.Bottom - Height).Y;
            bool blocked = y != desired;
            Position = new Vector2(Position.X, y);
            return blocked;
        }

        public bool Fly(Vector2 movement)
        {
            bool blockedHorizontally = FlyHorizontally(movement.X);
            bool blockedVertically = FlyVertically(movement.Y);
            return blockedHorizontally || blockedVertically;
        }

        public bool HasGroundAhead(int direction, float distance)
        {
            return collisionManager.HasGroundAhead(this, direction, distance, Position, Width, Height);
        }

        public void Jump(float speed)
        {
            collisionManager.TryGroundedJump(this, physics, speed);
        }

        public void ApplyGravity(GameTime gameTime)
        {
            Position = collisionManager.ApplyGravityAndResolveVerticalCollisions(this, physics, Position,
                Width, Height, gameTime);
        }

        public void TakeDamage(int amount)
        {
            if (IsDestroyed || amount <= 0)
            {
                return;
            }
            health -= amount;
            if (health <= 0)
            {
                State.BeDestroyed();
            }
        }

        // Collisions stop the shove at walls.
        public void ApplyKnockback(int direction, float distance)
        {
            if (IsDestroyed || direction == 0 || distance <= 0)
            {
                return;
            }
            MoveBy(System.Math.Sign(direction) * distance);
        }

        public void LaunchProjectile()
        {
            Vector2 center = Center;
            ISprite sprite = ProjectileSpriteFactory.Instance.CreateOrbSprite(TargetCenter.X < center.X);
            projectiles.Add(new EnemyProjectile(center, TargetCenter, sprite));
        }

        public void Freeze()
        {
            if (!IsDestroyed)
            {
                freeze.Start();
            }
        }

        public void Update(GameTime gameTime)
        {
            if (!IsDestroyed && freeze.Update(gameTime))
            {
                return;
            }

            State.Update(gameTime);
            Sprite.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Sprite.Draw(spriteBatch, Position);
            if (!IsDestroyed)
            {
                freeze.Draw(spriteBatch, Bounds);
            }
        }
    }
}
