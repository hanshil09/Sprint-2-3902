using System.Globalization;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

internal sealed partial class PlayerHud
{
    private void DrawEquipment(SpriteBatch spriteBatch, IPlayerHudInfo player, WeaponSelection weapons)
    {
        DrawPanel(spriteBatch, new Rectangle(EquipmentLeft, PanelTop, EquipmentWidth, EquipmentHeight));

        Rectangle equipped = EquipmentSlot(0);
        DrawSlot(spriteBatch, equipped, new Color(45, 45, 45), SelectedColor, true);
        DrawSlotIcon(spriteBatch, equipped, weapons.SelectedPreview);
        DrawSlotKey(spriteBatch, equipped, (weapons.SelectedIndex + 1).ToString(CultureInfo.InvariantCulture), SelectedColor);
        WeaponKind equippedWeapon = weapons.SelectedKind;
        string ammo = player.WeaponHasUnlimitedAmmo(equippedWeapon)
            ? "INF"
            : player.WeaponAmmo(equippedWeapon).ToString(CultureInfo.InvariantCulture);
        DrawSlotCount(spriteBatch, equipped, ammo);

        PlayerInventoryView inventory = player.Inventory;
        DrawInventorySlot(spriteBatch, EquipmentSlot(1), medkitIcon, inventory.MedkitCount, "MEDKIT", "C");
        DrawInventorySlot(spriteBatch, EquipmentSlot(2), shieldIcon, inventory.ShieldCount, "SHIELD", "V");
        DrawInventorySlot(spriteBatch, EquipmentSlot(3), energonIcon, inventory.EnergonCount, "ENERGON", "G");
    }

    private static Rectangle EquipmentSlot(int index) =>
        new Rectangle(SlotStartX + index * (SlotSize + SlotGap), SlotTop, SlotSize, SlotSize);

    private void DrawInventorySlot(SpriteBatch spriteBatch, Rectangle slot, ISprite icon,
        int count, string label, string key = "")
    {
        DrawSlot(spriteBatch, slot, new Color(15, 15, 15), new Color(100, 85, 70), false);

        if (count > 0)
        {
            DrawSlotIcon(spriteBatch, slot, icon);
            DrawSlotCount(spriteBatch, slot, count.ToString(CultureInfo.InvariantCulture));
        }
        else
        {
            DrawCenteredText(spriteBatch, label, slot, EmptySlotColor, 0.38f);
        }

        if (key.Length > 0) DrawSlotKey(spriteBatch, slot, key, TextColor);
    }

    private static void DrawSlotIcon(SpriteBatch spriteBatch, Rectangle slot, ISprite icon)
    {
        Vector2 position = new Vector2(
            slot.X + (slot.Width - icon.Width) / 2,
            slot.Y + (slot.Height - icon.Height) / 2);
        icon.Draw(spriteBatch, position);
    }

    private void DrawSlotKey(SpriteBatch spriteBatch, Rectangle slot, string key, Color color) =>
        DrawText(spriteBatch, key, slot.Right - 10, slot.Y + 2, color, 0.32f);

    private void DrawSlotCount(SpriteBatch spriteBatch, Rectangle slot, string text)
    {
        const float scale = 0.46f;
        Vector2 size = font.MeasureString(text) * (scale * FontSupersample);
        int x = slot.Right - (int)System.MathF.Ceiling(size.X) - 4;
        int y = slot.Bottom - (int)System.MathF.Ceiling(size.Y) - 3;
        Fill(spriteBatch, new Rectangle(x - 2, y, slot.Right - x, slot.Bottom - y - 2), PanelColor);
        DrawText(spriteBatch, text, x, y, TextColor, scale);
    }
}
