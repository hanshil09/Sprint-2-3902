using System;
using System.Threading.Tasks;
using ArmadilloGame.Commands;
using ArmadilloGame.Controllers;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ArmadilloGame.States;

internal sealed class VictoryState : IGameState, IDisposable
{
    private const double StampTime = 0.5;
    private const double FlashSeconds = 0.18;
    private const float StampAngle = -0.16f;
    private static readonly Rectangle PhotoButton = new Rectangle(34, 448, 286, 51);
    private static readonly Color Parchment = new Color(255, 227, 178);
    private static readonly Color Ink = new Color(132, 30, 23);
    private readonly GraphicsDevice graphics;
    private readonly Texture2D poster;
    private readonly SpriteFont font;
    private readonly RenderTarget2D photo;
    private readonly Action drawWorld;
    private readonly Action reset;
    private readonly Action quit;
    private readonly Action mute;
    private readonly Action openGallery;
    private readonly Action playVictory;
    private readonly Action playShutter;
    private IController controller;
    private Task<bool> save;
    private ButtonState previousClick;
    private Rectangle paper;
    private string summary;
    private double elapsed;
    private double flash;
    private bool captureRequested;

    public VictoryState(GraphicsDevice graphics, Texture2D poster, SpriteFont font, Point size,
        Action drawWorld, Action reset, Action quit, Action mute, Action openGallery,
        Action playVictory, Action playShutter)
    {
        this.graphics = graphics;
        this.poster = poster;
        this.font = font;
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

    public void Open(int energon, int playerScreenX)
    {
        elapsed = 0;
        flash = 0;
        save = null;
        captureRequested = false;
        summary = FormattableString.Invariant($"ENERGON COLLECTED: {energon}");
        const int height = 354;
        int width = height * poster.Width / poster.Height;
        int left = playerScreenX >= photo.Width / 2 ? 48 : photo.Width - width - 48;
        paper = new Rectangle(left, 46, width, height);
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
            && PhotoButton.Contains(ScreenScale.ToVirtual(mouse.Position)))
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
        DrawPortrait(batch, elapsed);

        batch.Begin(samplerState: SamplerState.PointClamp);
        DrawControls(batch);
        if (flash > 0) Fill(batch, photo.Bounds, Color.White * (0.52f * (float)(flash / FlashSeconds)));
        batch.End();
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
            DrawPortrait(batch, StampTime);
        }
        finally
        {
            graphics.SetRenderTargets(targets);
        }

        save = SelfiePhoto.SaveAsync(photo, victory: true);
        flash = FlashSeconds;
        playShutter();
    }

    private void DrawPortrait(SpriteBatch batch, double time)
    {
        drawWorld();
        batch.Begin(samplerState: SamplerState.PointClamp);
        Fill(batch, photo.Bounds, Color.Black * 0.16f);
        Fill(batch, new Rectangle(paper.X + 6, paper.Y + 8, paper.Width, paper.Height), Color.Black * 0.65f);
        batch.Draw(poster, paper, Color.White);

        float slam = MathHelper.Clamp((float)((time - 0.20) / (StampTime - 0.20)), 0f, 1f);
        if (slam > 0) DrawStamp(batch, slam);

        const float size = 0.27f;
        Vector2 textSize = font.MeasureString(summary) * size;
        Vector2 position = new Vector2(paper.Center.X - textSize.X / 2, paper.Bottom + 9);
        Fill(batch, new Rectangle(paper.X, paper.Bottom + 3, paper.Width, 31), Color.Black * 0.80f);
        batch.DrawString(font, summary, position, Parchment, 0f, Vector2.Zero, size, SpriteEffects.None, 0f);
        batch.End();
    }

    private void DrawStamp(SpriteBatch batch, float slam)
    {
        const string text = "BOUNTY CLAIMED";
        const float baseScale = 0.36f;
        float scale = baseScale * MathHelper.Lerp(1.36f, 1f, slam);
        Vector2 size = font.MeasureString(text);
        Vector2 stampSize = size * scale + new Vector2(21, 8);
        Vector2 center = new Vector2(paper.Center.X, paper.Bottom - 81 - (1f - slam) * 18);
        Rectangle source = SpriteAtlas.WhitePixel;
        Vector2 origin = source.Size.ToVector2() / 2;
        float opacity = Math.Min(1f, slam * 2f);
        batch.Draw(SpriteAtlas.Texture, center, source, Ink * opacity, StampAngle, origin,
            stampSize / source.Size.ToVector2(), SpriteEffects.None, 0f);
        batch.DrawString(font, text, center, Parchment * opacity, StampAngle, size / 2,
            scale, SpriteEffects.None, 0f);
    }

    private void DrawControls(SpriteBatch batch)
    {
        Fill(batch, new Rectangle(0, 438, photo.Width, 102), new Color(19, 12, 10, 244));
        Fill(batch, new Rectangle(0, 438, photo.Width, 2), new Color(191, 119, 56));
        Fill(batch, PhotoButton, IsSaving || IsSaved ? new Color(64, 43, 30) : Ink);
        string label = IsSaved ? "Victory photo saved" : IsSaving ? "Saving photo..." : "P  Take victory photo";
        if (save?.IsCompleted == true && !IsSaved && !IsSaving) label = "P  Retry saving photo";
        DrawLabel(batch, label, new Vector2(49, 460), 0.37f);
        DrawLabel(batch, "F3  Photo gallery    R  New run    Q  Quit", new Vector2(350, 462), 0.33f);
        if (IsSaved) DrawLabel(batch, SelfiePhoto.FolderName, new Vector2(34, 507), 0.25f);
    }

    private void DrawLabel(SpriteBatch batch, string text, Vector2 position, float scale) =>
        batch.DrawString(font, text, position, Parchment, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

    private static void Fill(SpriteBatch batch, Rectangle area, Color color) =>
        batch.Draw(SpriteAtlas.Texture, area, SpriteAtlas.WhitePixel, color);
}
