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
    private static void FillRoundedRectangle(
    SpriteBatch spriteBatch,
    Rectangle bounds,
    Color color,
    int radius)
    {
        radius = Math.Clamp(
            radius,
            0,
            Math.Min(bounds.Width, bounds.Height) / 2);

        for (int y = 0; y < bounds.Height; y++)
        {
            int distanceFromCorner = Math.Min(
                y,
                bounds.Height - 1 - y);

            int inset = 0;

            if (distanceFromCorner < radius)
            {
                float dy = radius - distanceFromCorner - 0.5f;

                inset = radius - (int)Math.Floor(
                    Math.Sqrt(radius * radius - dy * dy));
            }

            Fill(
                spriteBatch,
                new Rectangle(
                    bounds.X + inset,
                    bounds.Y + y,
                    bounds.Width - inset * 2,
                    1),
                color);
        }
    }
    private static void Fill(
        SpriteBatch spriteBatch,
        Rectangle bounds,
        Color color)
    {
        spriteBatch.Draw(
            SpriteAtlas.Texture,
            bounds,
            SpriteAtlas.WhitePixel,
            color);
    }
}
