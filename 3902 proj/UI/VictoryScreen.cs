using System;
using ArmadilloGame.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

internal sealed class VictoryScreen
{
    private const float StampAngle = -0.16f;
    private static readonly Rectangle PhotoButton = new Rectangle(34, 448, 286, 51);
    private static readonly Color Parchment = new Color(255, 227, 178);
    private static readonly Color Ink = new Color(132, 30, 23);
    private readonly Texture2D poster;
    private readonly SpriteFont font;
    private readonly Rectangle screenBounds;
    private Rectangle paper;
    private string summary;

    public VictoryScreen(Texture2D poster, SpriteFont font, Point size)
    {
        this.poster = poster;
        this.font = font;
        screenBounds = new Rectangle(Point.Zero, size);
    }

    public void Layout(int energon, int playerScreenX)
    {
        summary = FormattableString.Invariant($"ENERGON COLLECTED: {energon}");
        const int height = 354;
        int width = height * poster.Width / poster.Height;
        int left = playerScreenX >= screenBounds.Width / 2 ? 48 : screenBounds.Width - width - 48;
        paper = new Rectangle(left, 46, width, height);
    }

    public static bool IsPhotoButtonAt(Point point) => PhotoButton.Contains(point);

    public void DrawPortrait(SpriteBatch batch, float stampProgress)
    {
        batch.Begin(samplerState: SamplerState.PointClamp);
        Fill(batch, screenBounds, Color.Black * 0.16f);
        Fill(batch, new Rectangle(paper.X + 6, paper.Y + 8, paper.Width, paper.Height), Color.Black * 0.65f);
        batch.Draw(poster, paper, Color.White);
        if (stampProgress > 0) DrawStamp(batch, stampProgress);

        const float size = 0.27f;
        Vector2 textSize = font.MeasureString(summary) * size;
        Vector2 position = new Vector2(paper.Center.X - textSize.X / 2, paper.Bottom + 9);
        Fill(batch, new Rectangle(paper.X, paper.Bottom + 3, paper.Width, 31), Color.Black * 0.80f);
        DrawLabel(batch, summary, position, size);
        batch.End();
    }

    public void DrawControls(SpriteBatch batch, string photoLabel, bool photoButtonDisabled, string folder,
        float flashOpacity)
    {
        batch.Begin(samplerState: SamplerState.PointClamp);
        Fill(batch, new Rectangle(0, 438, screenBounds.Width, 102), new Color(19, 12, 10, 244));
        Fill(batch, new Rectangle(0, 438, screenBounds.Width, 2), new Color(191, 119, 56));
        Fill(batch, PhotoButton, photoButtonDisabled ? new Color(64, 43, 30) : Ink);
        DrawLabel(batch, photoLabel, new Vector2(49, 460), 0.37f);
        DrawLabel(batch, "F3  Photo gallery    R  New run    Q  Quit", new Vector2(350, 462), 0.33f);
        if (folder != null) DrawLabel(batch, folder, new Vector2(34, 507), 0.25f);
        if (flashOpacity > 0) Fill(batch, screenBounds, Color.White * flashOpacity);
        batch.End();
    }

    private void DrawStamp(SpriteBatch batch, float progress)
    {
        const string text = "BOUNTY CLAIMED";
        const float baseScale = 0.36f;
        float scale = baseScale * MathHelper.Lerp(1.36f, 1f, progress);
        Vector2 size = font.MeasureString(text);
        Vector2 stampSize = size * scale + new Vector2(21, 8);
        Vector2 center = new Vector2(paper.Center.X, paper.Bottom - 81 - (1f - progress) * 18);
        Rectangle source = SpriteAtlas.WhitePixel;
        Vector2 origin = source.Size.ToVector2() / 2;
        float opacity = Math.Min(1f, progress * 2f);
        batch.Draw(SpriteAtlas.Texture, center, source, Ink * opacity, StampAngle, origin,
            stampSize / source.Size.ToVector2(), SpriteEffects.None, 0f);
        batch.DrawString(font, text, center, Parchment * opacity, StampAngle, size / 2,
            scale, SpriteEffects.None, 0f);
    }

    private void DrawLabel(SpriteBatch batch, string text, Vector2 position, float scale) =>
        batch.DrawString(font, text, position, Parchment, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

    private static void Fill(SpriteBatch batch, Rectangle area, Color color) =>
        batch.Draw(SpriteAtlas.Texture, area, SpriteAtlas.WhitePixel, color);
}
