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

        // Dim the gameplay behind the popup.
        batch.Draw(pixel, view, new Color(0, 0, 0) * 0.72f);

        Rectangle panel = PanelBounds(view);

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

        DrawAnimation(batch, showcase);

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

        DrawContinue(batch, view, border, textColor);
    }

}
