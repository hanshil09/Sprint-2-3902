using System;
using System.Globalization;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

internal sealed partial class PlayerHud
{
    private static readonly Color EquipmentFrame = new Color(144, 91, 53);
    private static readonly Color SlotBorder = new Color(101, 74, 52);
    private static readonly Color ItemBackground = new Color(29, 22, 20);
    private static readonly Color WeaponBackground = new Color(57, 34, 25);
    private static readonly Color BadgeBackground = new Color(13, 10, 9);

    private void DrawEquipment(SpriteBatch spriteBatch, IPlayerHudInfo player, WeaponSelection weapons)
    {
        var panel = new Rectangle(EquipmentLeft, PanelTop, EquipmentWidth, EquipmentHeight);
        FillRoundedRectangle(spriteBatch, new Rectangle(panel.X + 2, panel.Y + 3, panel.Width, panel.Height),
            Color.Black * 0.65f, 5);
        DrawSlot(spriteBatch, panel, new Color(21, 14, 12, 248), EquipmentFrame, true);

        WeaponKind equipped = weapons.SelectedKind;
        string ammo = player.WeaponHasUnlimitedAmmo(equipped) ? "INF" : CountText(player.WeaponAmmo(equipped));
        ISprite weaponIcon = equipped == WeaponKind.Shotgun ? shotgunIcon : weapons.SelectedPreview;
        DrawEquipmentSlot(spriteBatch, 0, weaponIcon, weapons.SelectedName, CountText(weapons.SelectedIndex + 1),
            ammo, selected: true, empty: ammo == "0");

        PlayerInventoryView inventory = player.Inventory;
        DrawItemSlot(spriteBatch, 1, medkitIcon, inventory.MedkitCount, "Med Worm", "C");
        DrawItemSlot(spriteBatch, 2, shieldIcon, inventory.ShieldCount, "Bug Shield", "V");
        DrawItemSlot(spriteBatch, 3, energonIcon, inventory.EnergonCount, "Magic", "G");
    }

    private void DrawItemSlot(SpriteBatch spriteBatch, int index, ISprite icon, int count, string label, string key) =>
        DrawEquipmentSlot(spriteBatch, index, icon, label, key, CountText(count), selected: false, empty: count == 0);

    private void DrawEquipmentSlot(SpriteBatch spriteBatch, int index, ISprite icon, string label,
        string key, string count, bool selected, bool empty)
    {
        var slot = new Rectangle(SlotStartX + index * (SlotWidth + SlotGap), SlotTop, SlotWidth, SlotHeight);
        Color border = selected ? SelectedColor : SlotBorder;
        DrawSlot(spriteBatch, slot, selected ? WeaponBackground : ItemBackground, border, selected);

        var iconArea = new Rectangle(slot.X + 2, slot.Top + 15, slot.Width - 4, 34);
        icon.Draw(spriteBatch, new Vector2(iconArea.Center.X - icon.Width / 2, iconArea.Center.Y - icon.Height / 2));
        if (empty && !selected) Fill(spriteBatch, iconArea, Color.Black * 0.65f);

        var nameBand = new Rectangle(slot.X + 3, slot.Bottom - 17, slot.Width - 6, 14);
        Fill(spriteBatch, new Rectangle(nameBand.X, nameBand.Y, nameBand.Width, 1), border);
        DrawCenteredText(spriteBatch, label, nameBand, selected ? SelectedColor : TextColor);

        var keyBadge = new Rectangle(slot.X + 4, slot.Y + 4, 14, 13);
        int countWidth = Math.Clamp((int)MathF.Ceiling(font.MeasureString(count).X) + 6, 18, slot.Width - 24);
        var countBadge = new Rectangle(slot.Right - countWidth - 4, slot.Y + 4, countWidth, 13);
        Fill(spriteBatch, keyBadge, selected ? EquipmentFrame : SlotBorder);
        Fill(spriteBatch, countBadge, BadgeBackground);
        DrawCenteredText(spriteBatch, key, keyBadge, TextColor);
        DrawCenteredText(spriteBatch, count, countBadge, empty ? EmptySlotColor : selected ? SelectedColor : TextColor);
    }

    public void DrawEquipmentHints(SpriteBatch spriteBatch, bool selfieNeedsSpace, bool muted, string energon, bool autopilot)
    {
        int top = PanelTop + EquipmentHeight + 5;
        var panel = new Rectangle(EquipmentLeft, top, EquipmentWidth, 33);
        FillRoundedRectangle(spriteBatch, panel, new Color(20, 13, 11, 220), 4);
        int x = panel.Left + 8;
        DrawText(spriteBatch, selfieNeedsSpace ? "F2 Needs space" : "F2 Selfie", x, top + 2, TextColor);
        DrawText(spriteBatch, "F3 Gallery", x + 105, top + 2, TextColor);
        DrawText(spriteBatch, muted ? "M Sound off" : "M Sound on", x + 197, top + 2, TextColor);
        DrawText(spriteBatch, energon, x, top + 17, autopilot ? SelectedColor : TextColor);
    }

    private static string CountText(int count) => count.ToString(CultureInfo.InvariantCulture);
}
