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
    private static void DrawPanel(
    SpriteBatch spriteBatch,
    Rectangle bounds)
    {
        const int cornerRadius = 5;
        const int borderThickness = 2;

        FillRoundedRectangle(
            spriteBatch,
            bounds,
            AccentColor,
            cornerRadius);

        Rectangle innerBounds = new Rectangle(
            bounds.X + borderThickness,
            bounds.Y + borderThickness,
            bounds.Width - borderThickness * 2,
            bounds.Height - borderThickness * 2);

        FillRoundedRectangle(
            spriteBatch,
            innerBounds,
            PanelColor,
            cornerRadius - borderThickness);
    }

    private static void DrawSlot(
    SpriteBatch spriteBatch,
    Rectangle bounds,
    Color background,
    Color border,
    bool selected)
    {
        int thickness = selected ? 2 : 1;
        const int cornerRadius = 4;

        FillRoundedRectangle(
            spriteBatch,
            bounds,
            border,
            cornerRadius);

        Rectangle innerBounds = new Rectangle(
            bounds.X + thickness,
            bounds.Y + thickness,
            bounds.Width - thickness * 2,
            bounds.Height - thickness * 2);

        FillRoundedRectangle(
            spriteBatch,
            innerBounds,
            background,
            Math.Max(1, cornerRadius - thickness));
    }

}
