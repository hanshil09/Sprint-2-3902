using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using ArmadilloGame.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ArmadilloGame.UI;

internal sealed partial class PlayerHud
{
    private void DrawText(
        SpriteBatch spriteBatch,
        string text,
        int x,
        int y,
        Color color,
        float scale = 1f)
    {
        spriteBatch.DrawString(
            font,
            text,
            new Vector2(x, y),
            color,
            0f,
            Vector2.Zero,
            scale,
            SpriteEffects.None,
            0f);
    }

    private void DrawCenteredText(
        SpriteBatch spriteBatch,
        string text,
        Rectangle bounds,
        Color color)
    {
        Vector2 size = font.MeasureString(text);
        float scale = Math.Min(1f, (bounds.Width - 2f) / size.X);
        size *= scale;

        int x = (int)(bounds.X + (bounds.Width - size.X) / 2f);
        int y = (int)(bounds.Y + (bounds.Height - size.Y) / 2f);

        DrawText(spriteBatch, text, x, y, color, scale);
    }

}
