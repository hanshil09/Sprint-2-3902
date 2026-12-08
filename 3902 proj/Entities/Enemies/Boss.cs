using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.States;

namespace ArmadilloGame.Entities;

internal sealed class Boss : IEnemy
{
    private readonly BossCombat combat;
    private readonly BossPresentation presentation;

    public Boss(Vector2 position, IPlayer target, IProjectileManager projectiles,
        BossConfiguration configuration = null)
    {
        Configuration = configuration ?? BossConfiguration.Eagle;
        Position = position;
        Target = target;
        HealthDisplayPosition = Configuration.HealthHeartsPosition;
        FlightTop = Configuration.HoverY;
        FlightBottom = Configuration.FloorY;
        combat = new BossCombat(this, projectiles);
        presentation = new BossPresentation(this);
        SetPose(BossPose.Idle);
        if (Configuration.IsEagle)
        {
            State = new EaglePatrolState(this);
        }
        else
        {
            State = new BossHoverState(this);
        }
    }

    public BossConfiguration Configuration { get; }
    public IBossState State { get; set; }
    public IPlayer Target { get; }
    public Vector2 Position { get; set; }
    public int Health => combat.Health;
    public EnemyKind Kind => Configuration.Kind;
    public bool IsDefeated => Health <= 0;
    public bool IsDestroyed { get; private set; }
    public Vector2 HealthDisplayPosition { get; set; }
    public bool IsHidden { get; set; }
    public int MinimumHealth { get; set; }
    public float FlightTop { get; set; }
    public float FlightBottom { get; set; }
    public bool IsFrozen => combat.IsFrozen;
    public bool IsEnraged => Health * 2 <= Configuration.MaximumHealth;
    public int Phase => Configuration.PhaseForHealth(Health);

    public Rectangle Bounds
    {
        get
        {
            if (IsDefeated || IsHidden)
            {
                return Rectangle.Empty;
            }
            int inset = Configuration.HitboxInset;
            return new Rectangle((int)Position.X + inset, (int)Position.Y + inset,
                Configuration.Size - 2 * inset, Configuration.Size - inset - Configuration.HitboxBottomInset);
        }
    }
    public Vector2 Center => Position + new Vector2(Configuration.Size / 2f);
    public Vector2 TargetCenter => Target.Center;
    public void SetPose(BossPose pose) => presentation.SetPose(pose);
    public void TakeDamage(int amount)
    {
        if (combat.TakeDamage(amount) && IsDefeated)
        {
            State = new BossDefeatedState(this);
        }
    }
    public void ApplyKnockback(int direction, float distance) { }
    public bool MoveToward(Vector2 destination, float speed, float elapsed)
    {
        Vector2 offset = destination - Position;
        float distance = offset.Length();
        float step = speed * elapsed;
        if (distance <= step)
        {
            Position = destination;
            return true;
        }
        Position += offset / distance * step;
        return false;
    }
    public void FireAtTarget(params float[] angles) => combat.FireAtTarget(angles);
    public void FireRing(int count, float rotationDegrees) => combat.FireRing(count, rotationDegrees);
    public void Finish() => IsDestroyed = true;
    public void Freeze() => combat.Freeze();
    public void Update(GameTime gameTime)
    {
        if (!combat.Update(gameTime) || IsDefeated)
        {
            State.Update(gameTime);
        }
        presentation.Update(gameTime);
    }
    public void Draw(SpriteBatch batch) => Draw(batch, true);

    public void Draw(SpriteBatch batch, bool showHealth)
    {
        presentation.Draw(batch, showHealth);
        combat.DrawFreeze(batch);
    }
}
