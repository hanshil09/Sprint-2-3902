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
    private void DrawEquipment(
        SpriteBatch spriteBatch,
        IPlayerHudInfo player,
        WeaponSelection weapons)
    {
        Rectangle panel = new Rectangle(
            EquipmentLeft,
            PanelTop,
            EquipmentWidth,
            EquipmentHeight);

        DrawPanel(spriteBatch, panel);


        for (int i = 0; i < WeaponSelection.Count; i++)
        {
            Rectangle slot = new Rectangle(
                SlotStartX + i * (SlotSize + SlotGap),
                SlotTop,
                SlotSize,
                SlotSize);

            bool selected = weapons.SelectedIndex == i;

            bool unlocked = player.IsWeaponUnlocked(
                WeaponSelection.KindAt(i));

            Color background = selected
                ? new Color(45, 45, 45)
                : new Color(15, 15, 15);

            Color border = selected
                ? SelectedColor
                : new Color(100, 85, 70);

            DrawSlot(
                spriteBatch,
                slot,
                background,
                border,
                selected);

            if (unlocked)
            {
                ISprite preview = weapons.PreviewAt(i);

                int previewX = slot.X +
                    (slot.Width - preview.Width) / 2;

                int previewY = slot.Y +
                    (slot.Height - preview.Height) / 2;

                preview.Draw(
                    spriteBatch,
                    new Vector2(previewX, previewY));
            }
            else
            {
                DrawCenteredText(
                    spriteBatch,
                    "LOCK",
                    slot,
                    LockedColor,
                    0.30f);
            }

            // Small slot number in the upper-right corner.
            DrawText(
                spriteBatch,
                (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), //weird warning had to ask ai :(
                slot.Right - 9,
                slot.Y + 2,
                selected ? SelectedColor : TextColor,
                0.22f);
        }
    }

}
