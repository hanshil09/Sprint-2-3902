using System;
using System.Threading.Tasks;
using ArmadilloGame.Commands;
using ArmadilloGame.Controllers;
using ArmadilloGame.Core;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using ArmadilloGame.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ArmadilloGame.States;

internal sealed class VictoryState : IGameState, IDisposable
{
    private const double StampTime = 0.5;
    private const double StampStartTime = 0.20;
    private const double FlashSeconds = 0.18;
    private readonly GraphicsDevice graphics;
    private readonly VictoryScreen screen;
    private readonly RenderTarget2D photo;
    private readonly Action<SelfiePose> drawWorld;
    private readonly Action reset;
    private readonly Action quit;
    private readonly Action mute;
    private readonly Action openGallery;
    private readonly Action playVictory;
    private readonly Action playShutter;
    private IController controller;
    private Task<bool> save;
    private ButtonState previousClick;
    private SelfiePose pose;
    private double elapsed;
    private double flash;
    private bool captureRequested;

    public VictoryState(GraphicsDevice graphics, Texture2D poster, SpriteFont font, Point size,
        Action<SelfiePose> drawWorld, Action reset, Action quit, Action mute, Action openGallery,
        Action playVictory, Action playShutter)
    {
        this.graphics = graphics;
        screen = new VictoryScreen(poster, font, size);
        this.drawWorld = drawWorld;
        this.reset = reset;
        this.quit = quit;
        this.mute = mute;
        this.openGallery = openGallery;
        this.playVictory = playVictory;
        this.playShutter = playShutter;
        photo = new RenderTarget2D(graphics, size.X, size.Y, false, SurfaceFormat.Color,
            DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
    }

    public void Open(IPlayer player, int playerScreenX)
    {
        elapsed = 0;
        flash = 0;
        save = null;
        captureRequested = false;
        pose = SelfieSpriteFactory.CreatePlayer(player.IsInBallForm, player.Facing == Direction.Left);
        screen.Layout(player.Inventory.EnergonCollected, playerScreenX);
        Resume();
    }

    public void Resume()
    {
        var keyboard = new KeyboardController();
        keyboard.RegisterSinglePressCommand(Keys.P, new GameActionCommand(RequestPhoto));
        keyboard.RegisterSinglePressCommand(Keys.F3, new GameActionCommand(ShowGallery));
        keyboard.RegisterSinglePressCommand(Keys.R, new GameActionCommand(reset));
        keyboard.RegisterSinglePressCommand(Keys.M, new GameActionCommand(mute));
        keyboard.RegisterSinglePressCommand(new GameActionCommand(quit), Keys.Q, Keys.Escape);
        controller = keyboard;
        previousClick = Mouse.GetState().LeftButton;
    }

    public void Update(GameTime gameTime)
    {
        controller.Update();
        MouseState mouse = Mouse.GetState();
        if (mouse.LeftButton == ButtonState.Pressed && previousClick == ButtonState.Released
            && VictoryScreen.IsPhotoButtonAt(ScreenScale.ToVirtual(mouse.Position)))
        {
            RequestPhoto();
        }
        previousClick = mouse.LeftButton;

        double previous = elapsed;
        elapsed += gameTime.ElapsedGameTime.TotalSeconds;
        if (previous < StampTime && elapsed >= StampTime) playVictory();
        flash = Math.Max(0, flash - gameTime.ElapsedGameTime.TotalSeconds);
    }

    public void Draw(SpriteBatch batch)
    {
        if (captureRequested && elapsed >= StampTime) Capture(batch);
        float stampProgress = MathHelper.Clamp((float)((elapsed - StampStartTime) / (StampTime - StampStartTime)), 0f, 1f);
        drawWorld(pose);
        screen.DrawPortrait(batch, stampProgress);
        bool saving = IsSaving;
        bool saved = !saving && IsSaved;
        screen.DrawControls(batch, PhotoLabel(saving, saved), saving || saved, saved ? SelfiePhoto.FolderName : null,
            0.52f * (float)(flash / FlashSeconds));
    }

    public void Dispose() => photo.Dispose();

    private bool IsSaving => captureRequested || (save != null && !save.IsCompleted);
    private bool IsSaved => save?.IsCompletedSuccessfully == true && save.Result;

    private void RequestPhoto()
    {
        if (!IsSaving && !IsSaved) captureRequested = true;
    }

    private void ShowGallery()
    {
        if (!IsSaving) openGallery();
    }

    private void Capture(SpriteBatch batch)
    {
        captureRequested = false;
        RenderTargetBinding[] targets = graphics.GetRenderTargets();
        graphics.SetRenderTarget(photo);
        try
        {
            drawWorld(pose);
            screen.DrawPortrait(batch, stampProgress: 1f);
        }
        finally
        {
            graphics.SetRenderTargets(targets);
        }

        save = SelfiePhoto.SaveAsync(photo, victory: true);
        flash = FlashSeconds;
        playShutter();
    }

    private string PhotoLabel(bool saving, bool saved)
    {
        if (saved) return "Victory photo saved";
        if (saving) return "Saving photo...";
        if (save != null) return "P  Retry saving photo";
        return "P  Take victory photo";
    }
}
