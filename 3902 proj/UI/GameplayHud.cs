using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

internal sealed class GameplayHud
{
    private readonly PlayerHud playerHud;
    private readonly ControlsOverlay controls;
    private readonly ObjectShowcase showcase;
    private readonly WeaponSelection weapons;
    private readonly CheckpointManager checkpoints;
    private readonly EnergonAutopilot autopilot;

    public GameplayHud(PlayerHud playerHud, ControlsOverlay controls, ObjectShowcase showcase,
        WeaponSelection weapons, CheckpointManager checkpoints, EnergonAutopilot autopilot)
    {
        this.playerHud = playerHud;
        this.controls = controls;
        this.showcase = showcase;
        this.weapons = weapons;
        this.checkpoints = checkpoints;
        this.autopilot = autopilot;
    }

    public void Draw(SpriteBatch batch, Room room, IPlayer player, bool isStartingRoom, bool selfieNeedsSpace,
        bool isMuted, bool devMode)
    {
        playerHud.Draw(batch, player, weapons);
        foreach (IProjectile projectile in room.Projectiles.Projectiles)
        {
            if (projectile is BoomerangProjectile { IsActive: true, IsStuck: true })
            {
                controls.DrawSmallText(batch, "X: Recall boomerang", 350, 110, true);
            }
        }

        if (checkpoints.Camp?.CanInteract(player) == true)
        {
            string prompt = checkpoints.IsActive ? "Checkpoint set" : "F: Light / activate camp";
            controls.DrawSmallText(batch, prompt, 26, 119, true);
        }

        playerHud.DrawEquipmentHints(batch, selfieNeedsSpace, isMuted, autopilot.Status, autopilot.Active);
        if (isStartingRoom && room.Level.HasIntactReinforcedCrate)
        {
            controls.DrawSmallText(batch, "SHIFT to transform. Roll into the blue crate.", 26, 98, false);
        }

        showcase.Draw(batch, controls);
        controls.DrawGameplayHelp(batch, player, room.Objective);
        if (devMode)
        {
            controls.DrawDevControls(batch, batch.GraphicsDevice.Viewport);
        }
    }
}
