using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;

namespace ArmadilloGame.UI;

internal sealed partial class WeaponUnlockPopup
{

    public void Draw(SpriteBatch batch, Rectangle view)
    {
        if (!IsOpen)
            return;

        // Dim the gameplay behind the popup.
        batch.Draw(pixel, view, new Color(0, 0, 0) * 0.72f);

        float slide = 1 - MathHelper.SmoothStep(
            0, 1, MathHelper.Clamp(elapsed / 0.35f, 0, 1));

        Rectangle panel = new Rectangle(
            view.Center.X - 300,
            view.Center.Y - 185 + (int)(slide * 25),
            600,
            370);

        Color background = new Color(25, 15, 14);
        Color border = new Color(145, 94, 53);
        Color innerBorder = new Color(83, 53, 35);
        Color textColor = new Color(225, 196, 151);
        Color mutedText = new Color(168, 139, 105);

        // Main panel and double border.
        batch.Draw(pixel, panel, border);

        batch.Draw(pixel,
            new Rectangle(panel.X + 2, panel.Y + 2,
                panel.Width - 4, panel.Height - 4),
            background);

        batch.Draw(pixel,
            new Rectangle(panel.X + 7, panel.Y + 7,
                panel.Width - 14, panel.Height - 14),
            innerBorder);

        batch.Draw(pixel,
            new Rectangle(panel.X + 9, panel.Y + 9,
                panel.Width - 18, panel.Height - 18),
            background);

        // Header.
        CenterText(
            batch, "WEAPON UNLOCKED",
            panel.Center.X, panel.Y + 20,
            0.43f, textColor);

        batch.Draw(pixel,
            new Rectangle(panel.X + 25, panel.Y + 53,
                panel.Width - 50, 2),
            innerBorder);

        // Animation viewport.
        Rectangle showcase = new Rectangle(
            panel.Center.X - 175,
            panel.Y + 67,
            350,
            145);

        DrawRoundedPanel(batch, showcase, border, 7);

        DrawRoundedPanel(batch,
            new Rectangle(showcase.X + 2, showcase.Y + 2,
                showcase.Width - 4, showcase.Height - 4),
            new Color(13, 10, 11), 5);

        if (animationFrames.Length > 0)
        {
            int frameIndex = (int)(elapsed / AnimationFrameDuration)
                % animationFrames.Length;

            Texture2D frame = animationFrames[frameIndex];

            float scale = Math.Min(
                330f / frame.Width,
                130f / frame.Height);

            int width = (int)(frame.Width * scale);
            int height = (int)(frame.Height * scale);

            Rectangle destination = new Rectangle(
                showcase.Center.X - width / 2,
                showcase.Center.Y - height / 2,
                width,
                height);

            batch.Draw(frame, destination, Color.White);
        }
        else
        {
            icon.Draw(batch, new Vector2(
                showcase.Center.X - icon.Width / 2,
                showcase.Center.Y - icon.Height / 2));
        }

        // Weapon information.
        string headline = "QUICK DRAW!";
        string description = "Aim with the mouse and click to fire.";
        string equip = "Press 2 to equip your Pistol.";

        if (weapon == WeaponKind.Shotgun)
        {
            headline = "PACK A PUNCH!";
            description = "Hit enemies with a spread of pellets.";
            equip = "Press 3 to equip your Shotgun.";
        }
        else if (weapon == WeaponKind.Molotov)
        {
            headline = "BRING THE HEAT!";
            description = "Throw fire into the fight.";
            equip = "Press 4 to equip your Molotov.";
        }

        CenterText(batch, headline,
            panel.Center.X, panel.Y + 222,
            0.53f, textColor);

        CenterText(batch, description,
            panel.Center.X, panel.Y + 257,
            0.34f, mutedText);

        CenterText(batch, equip,
            panel.Center.X, panel.Y + 284,
            0.34f, textColor);

        // Continue button, styled like an inventory slot.
        continueButton = new Rectangle(
            panel.Center.X - 75,
            panel.Y + 320,
            150,
            34);

                DrawRoundedPanel(batch, continueButton, border, 6);

                DrawRoundedPanel(batch,
                    new Rectangle(continueButton.X + 2,
                        continueButton.Y + 2,
                        continueButton.Width - 4,
                        continueButton.Height - 4),
                    new Color(43, 27, 21), 4);

                CenterText(batch, "CONTINUE",
                    continueButton.Center.X,
                    continueButton.Y + 8,
                    0.22f, textColor);
    }


    private void DrawRoundedPanel(
        SpriteBatch batch,
        Rectangle rect,
        Color color,
        int radius = 8)
    {
        // Center
        batch.Draw(pixel,
            new Rectangle(rect.X + radius, rect.Y,
                rect.Width - radius * 2, rect.Height),
            color);

        batch.Draw(pixel,
            new Rectangle(rect.X, rect.Y + radius,
                rect.Width, rect.Height - radius * 2),
            color);

        // Rounded corners
        for (int y = 0; y < radius; y++)
        {
            for (int x = 0; x < radius; x++)
            {
                float dx = radius - x - 0.5f;
                float dy = radius - y - 0.5f;

                if (dx * dx + dy * dy <= radius * radius)
                {
                    batch.Draw(pixel,
                        new Rectangle(rect.X + x, rect.Y + y, 1, 1),
                        color);

                    batch.Draw(pixel,
                        new Rectangle(rect.Right - 1 - x, rect.Y + y, 1, 1),
                        color);

                    batch.Draw(pixel,
                        new Rectangle(rect.X + x, rect.Bottom - 1 - y, 1, 1),
                        color);

                    batch.Draw(pixel,
                        new Rectangle(rect.Right - 1 - x,
                            rect.Bottom - 1 - y, 1, 1),
                        color);
                }
            }
        }
    }


    private void CenterText(SpriteBatch batch, string text, int x, int y, float scale, Color color)
    {
        Vector2 size = font.MeasureString(text) * scale;
        batch.DrawString(font, text, new Vector2(x - size.X / 2, y), color,
            0, Vector2.Zero, scale, SpriteEffects.None, 0);
    }
}
