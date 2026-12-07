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
        {
            return;
        }
        batch.Draw(pixel, view, Color.Black * 0.72f);
        float slide = 1 - MathHelper.SmoothStep(0, 1, MathHelper.Clamp(elapsed / 0.35f, 0, 1));
        var panel = new Rectangle(view.Center.X - 300, view.Center.Y - 185 + (int)(slide * 35), 600, 370);
        batch.Draw(pixel, panel, Color.Goldenrod);
        batch.Draw(pixel, new Rectangle(panel.X + 3, panel.Y + 3, panel.Width - 6, panel.Height - 6), new Color(30, 17, 17));
        for (int i = 0; i < 18; i++)
        {
            float angle = i * MathHelper.TwoPi / 18 + elapsed * 0.2f;
            float radius = 50 + (elapsed * 24 + i * 11) % 90;
            Vector2 point = panel.Center.ToVector2() + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius;
            batch.Draw(pixel, new Rectangle((int)point.X, (int)point.Y - 35, 3, 3), Color.Gold * 0.65f);
        }
        CenterText(batch, "WEAPON UNLOCKED!", panel.Center.X, panel.Y + 28, 0.65f, Color.Gold);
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
        float glow = 0.16f + MathF.Sin(elapsed * 4) * 0.04f;
        batch.Draw(pixel, new Rectangle(panel.Center.X - 40, panel.Y + 82, 80, 64), Color.Gold * glow);
        icon.Draw(batch, new Vector2(panel.Center.X - icon.Width / 2, panel.Y + 98));
        CenterText(batch, headline, panel.Center.X, panel.Y + 160, 0.58f, Color.Wheat);
        CenterText(batch, description, panel.Center.X, panel.Y + 207, 0.37f, Color.Wheat);
        CenterText(batch, equip, panel.Center.X, panel.Y + 238, 0.37f, Color.Gold);
        continueButton = ButtonBounds(view);
        batch.Draw(pixel, continueButton, new Color(105, 65, 35));
        CenterText(batch, "CONTINUE / ENTER", view.Center.X, continueButton.Y + 12, 0.4f, Color.Wheat);
    }

    private void CenterText(SpriteBatch batch, string text, int x, int y, float scale, Color color)
    {
        Vector2 size = font.MeasureString(text) * scale;
        batch.DrawString(font, text, new Vector2(x - size.X / 2, y), color,
            0, Vector2.Zero, scale, SpriteEffects.None, 0);
    }
}
