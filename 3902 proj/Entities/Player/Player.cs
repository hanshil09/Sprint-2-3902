using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal partial class Player : IPlayer
{

    public const float FootInset = 16f;

    private readonly CollisionManager collisionManager;
    private readonly PlayerMovement movement;
    private readonly PlayerInventory inventory = new PlayerInventory();
    private readonly PlayerHealth health = new PlayerHealth();
    private readonly PlayerShield shield = new PlayerShield();
    private readonly WeaponLoadout weapons = new WeaponLoadout();
    private readonly PlayerAim aim = new PlayerAim();

    private readonly PlayerForm form;

    public Player(
        Vector2 position,
        IReadOnlyList<IBlock> blocks,
        IProjectileManager projectiles,
        float gravity = Physics.DefaultGravity,
        CollisionManager collisionManager = null)
    {
        Position = position;

        if (collisionManager == null)
        {
            collisionManager = new CollisionManager(960, 540);
        }

        this.collisionManager = collisionManager;
        movement = new PlayerMovement(this, this.collisionManager, gravity);

        this.collisionManager.SetBlocks(
            this,
            blocks,
            CollisionManager.PlayerFootInset);

        Arsenal = new PlayerArsenal(
            this,
            projectiles,
            this.collisionManager,
            blocks);

        SpeedScale = 1f;

        form = new PlayerForm(this, this.collisionManager);
    }

    public Vector2 Position { get; set; }
    public Direction Facing => movement.Facing;
    public bool FacingLeft => Facing == Direction.Left;
    public bool IsMoving => movement.IsMoving;
    public bool IsInBallForm => form.IsVehicle;

    // Unit vector toward the aim point (the mouse) in world space, refreshed each frame.
    public Vector2 AimDirection => aim.Direction;

    public PlayerArsenal Arsenal { get; }

    // Current fall gravity, used by thrown weapons (bomb, molotov) for their arc.
    public float Gravity => movement.Gravity;

    // While charging a throw the player is rooted; Move is ignored.
    public bool MovementLocked { get; set; }

    public int Health => health.Current;

    public int MaxHealth => health.Maximum;


    public PlayerInventoryView Inventory => inventory.View;
    public int KeyCount => inventory.KeyCount;
    public bool IsShieldActive => shield.IsActive;
    public bool IsInvincible => false;

    public float SpeedScale { get; set; }
    public bool IsOnGround => collisionManager.IsOnGround(this);

    public int Width => form.Width;
    public int Height => form.Height;

    public Vector2 Center =>
        new Vector2(
            Position.X + Width / 2f,
            Position.Y + Height / 2f);

    internal void Defeat() => health.TakeDamage(Health);
}
