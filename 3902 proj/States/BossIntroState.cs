using System;
using System.Collections.Generic;
using ArmadilloGame.Commands;
using ArmadilloGame.Controllers;
using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using ArmadilloGame.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ArmadilloGame.States;

// Plays over a frozen arena. The gate and falling barrel are presentation props only.
internal sealed class BossIntroState : IGameState
{
    private const double GateSlam = 0.27;
    private const double PosterArrival = 0.42;
    private const double Reveal = 2.05;
    private const double BarrelLanding = 2.64;
    private const double Duration = 3.8;
    private const double PosterGone = Reveal + 0.54;

    private readonly BossIntroPoster poster;
    private readonly SpriteFont font;
    private readonly ISprite gate;
    private readonly ISprite barrel;
    private readonly Action<Point, float, float, Action<SpriteBatch>> drawWorld;
    private readonly Action<GameSound> playSound;
    private readonly Action finish;
    private readonly Action mute;
    private readonly Func<KeyboardState> getKeyboardState;
    private IController controller;
    private Rectangle? gateBounds;
    private Point eagleCenter;
    private Vector2 barrelOrigin;
    private Vector2 barrelDestination;
    private double elapsed;
    private bool active;

    public BossIntroState(Texture2D poster, SpriteFont font, ISprite gate, ISprite barrel,
        Action<Point, float, float, Action<SpriteBatch>> drawWorld, Action<GameSound> playSound, Action finish,
        Action mute, Func<KeyboardState> getKeyboardState = null)
    {
        this.poster = new BossIntroPoster(poster);
        this.font = font;
        this.gate = gate;
        this.barrel = barrel;
        this.drawWorld = drawWorld;
        this.playSound = playSound;
        this.finish = finish;
        this.mute = mute;
        this.getKeyboardState = getKeyboardState;
    }

    public void Open(Rectangle? arrivalDoor, Point eagleCenter, IReadOnlyList<IBlock> blocks, int canyonFloor)
    {
        gateBounds = arrivalDoor;
        this.eagleCenter = eagleCenter;
        barrelOrigin = eagleCenter.ToVector2() + new Vector2(42, 30);
        barrelDestination = FindBarrelLanding(blocks, canyonFloor);
        elapsed = 0;
        active = true;
        var keyboard = new KeyboardController(getKeyboardState);
        keyboard.RegisterSinglePressCommand(new GameActionCommand(Finish), Keys.Enter, Keys.Escape);
        keyboard.RegisterSinglePressCommand(Keys.M, new GameActionCommand(mute));
        controller = keyboard;
    }

    public void Update(GameTime gameTime)
    {
        controller.Update();
        if (!active) return;

        double previous = elapsed;
        elapsed += gameTime.ElapsedGameTime.TotalSeconds;
        if (elapsed >= Duration)
        {
            Finish();
            return;
        }
        if (previous < GateSlam && elapsed >= GateSlam) playSound(GameSound.DoorLocked);
        if (previous < Reveal && elapsed >= Reveal)
        {
            playSound(GameSound.PosterTear);
            playSound(GameSound.EagleIntroCall);
        }
        if (previous < BarrelLanding && elapsed >= BarrelLanding) playSound(GameSound.CrateBreak);
        poster.Update(gameTime);
        if (elapsed >= Reveal) barrel.Update(gameTime);
    }

    public void Draw(SpriteBatch batch)
    {
        float cameraFocus = Progress(1.35, Reveal + 0.32) * (1f - Progress(2.75, Duration));
        float shake = ImpactShake(GateSlam, 4) + ImpactShake(BarrelLanding, 6);
        drawWorld(eagleCenter, cameraFocus, shake, DrawProps);

        int width = batch.GraphicsDevice.Viewport.Width;
        int height = batch.GraphicsDevice.Viewport.Height;
        batch.Begin(samplerState: SamplerState.PointClamp);

        float curtain = 1f - Progress(Duration - 0.38, Duration);
        Fill(batch, new Rectangle(0, 0, width, height), Color.Black * (0.42f * (1f - cameraFocus) * curtain));
        if (elapsed >= PosterArrival && elapsed < Reveal)
        {
            poster.Draw(batch, new Point(width, height), Progress(PosterArrival, 0.68), Progress(1.37, Reveal),
                Progress(Reveal - 0.16, Reveal - 0.025));
        }
        else if (elapsed >= Reveal && elapsed < PosterGone)
        {
            poster.DrawTorn(batch, new Point(width, height), Progress(Reveal, PosterGone));
        }
        int barHeight = (int)(34 * Progress(0, GateSlam) * curtain);
        Fill(batch, new Rectangle(0, 0, width, barHeight), Color.Black);
        Fill(batch, new Rectangle(0, height - barHeight, width, barHeight), Color.Black);
        batch.DrawString(font, "ENTER / ESC  Skip", new Vector2(18, height - 25),
            Color.Wheat * curtain, 0f, Vector2.Zero, 0.56f, SpriteEffects.None, 0f);
        batch.End();
    }

    private void DrawProps(SpriteBatch batch)
    {
        if (gateBounds is Rectangle door && elapsed < 0.65)
        {
            float rise = gate.Height * (1f - Progress(0, GateSlam));
            gate.Draw(batch, new Vector2(door.Center.X - gate.Width / 2f, door.Bottom - gate.Height - rise));
            DrawDust(batch, new Vector2(door.Center.X, door.Bottom), GateSlam);
        }
        if (elapsed >= Reveal && elapsed < BarrelLanding + 0.39)
        {
            float fall = (float)Math.Clamp((elapsed - Reveal) / (BarrelLanding - Reveal), 0, 1);
            float bounce = elapsed < BarrelLanding ? 0f : 8f * MathF.Sin(MathHelper.Pi * Progress(BarrelLanding, BarrelLanding + 0.22));
            Vector2 position = new Vector2(
                MathHelper.Lerp(barrelOrigin.X, barrelDestination.X, fall),
                MathHelper.Lerp(barrelOrigin.Y, barrelDestination.Y, fall * fall) - bounce);
            barrel.Draw(batch, position);
            DrawDust(batch, barrelDestination + new Vector2(barrel.Width / 2f, barrel.Height), BarrelLanding);
        }
    }

    private Vector2 FindBarrelLanding(IReadOnlyList<IBlock> blocks, int canyonFloor)
    {
        Vector2 landing = new Vector2(barrelOrigin.X, canyonFloor - barrel.Height);
        float nearest = float.PositiveInfinity;
        float centerX = barrelOrigin.X + barrel.Width / 2f;
        foreach (IBlock block in blocks)
        {
            Rectangle bounds = block.Bounds;
            if (!block.IsSolid || bounds.Top < barrelOrigin.Y + barrel.Height + 32) continue;

            float edgeClearance = Math.Min(barrel.Width, bounds.Width) / 2f;
            float contactX = MathHelper.Clamp(centerX, bounds.Left + edgeClearance, bounds.Right - edgeClearance);
            float sideways = Math.Abs(contactX - centerX);
            if (sideways > 82) continue;
            float score = bounds.Top - barrelOrigin.Y + sideways * 2;
            if (score >= nearest) continue;

            nearest = score;
            landing = new Vector2(contactX - barrel.Width / 2f, bounds.Top - barrel.Height);
        }
        return landing;
    }

    private void DrawDust(SpriteBatch batch, Vector2 origin, double impact)
    {
        double age = elapsed - impact;
        if (age < 0 || age >= 0.36) return;

        float progress = (float)(age / 0.36);
        Color tint = new Color(208, 157, 102) * (0.65f * (1f - progress));
        for (int i = 0; i < 8; i++)
        {
            float x = origin.X + (i - 3.5f) * (4 + 13 * progress);
            float y = origin.Y - (7 + i % 3 * 5) * MathF.Sin(progress * MathHelper.PiOver2);
            int size = 3 + i % 3;
            Fill(batch, new Rectangle((int)x, (int)y - size, size, size), tint);
        }
    }

    private float ImpactShake(double impact, float strength)
    {
        double age = elapsed - impact;
        if (age < 0 || age >= 0.2) return 0;
        return -strength * (1f - (float)(age / 0.2)) * MathF.Cos((float)age * 72f);
    }

    private float Progress(double from, double to)
    {
        float t = (float)Math.Clamp((elapsed - from) / (to - from), 0, 1);
        return t * t * (3f - 2f * t);
    }

    private static void Fill(SpriteBatch batch, Rectangle bounds, Color color) =>
        batch.Draw(SpriteAtlas.Texture, bounds, SpriteAtlas.WhitePixel, color);

    private void Finish()
    {
        active = false;
        finish();
    }
}
