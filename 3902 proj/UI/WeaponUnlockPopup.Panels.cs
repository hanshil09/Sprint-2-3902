using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

internal sealed partial class WeaponUnlockPopup
{
    private Rectangle PanelBounds(Rectangle view)
    {
        float slide = 1 - MathHelper.SmoothStep(0, 1, MathHelper.Clamp(elapsed / 0.35f, 0, 1));
        return new Rectangle(view.Center.X - 300, view.Center.Y - 185 + (int)(slide * 25), 600, 370);
    }

    private void DrawContinue(SpriteBatch batch, Rectangle view, Color border, Color textColor)
    {
        // Continue button, styled like an inventory slot.
        continueButton = ButtonBounds(view);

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
