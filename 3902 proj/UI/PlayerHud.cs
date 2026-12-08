using ArmadilloGame.Entities;
using ArmadilloGame.Core;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using ArmadilloGame.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ArmadilloGame.UI;

internal sealed partial class PlayerHud
{

    private const int PanelTop = 8;

    // Player status panel.
    private const int StatusLeft = 12;
    private const int StatusWidth = 210;
    private const int StatusHeight = 76;

    private const int PortraitX = 24;
    private const int PortraitY = 16;
    private const int PortraitSize = 52;

    private static readonly Rectangle PortraitSource =
        new Rectangle(878, 78, 78, 78);

    private const int HealthLeft = 88;
    private const int HeartsTop = 16;
    private const int KeyTop = 39;
    private const int HealthHeartCount = 5;

    // Horizontal equipment panel.
    private const int EquipmentLeft = 730;
    private const int EquipmentWidth = 207;
    private const int EquipmentHeight = 68;

    private const int SlotSize = 44;
    private const int SlotGap = 5;
    private const int SlotStartX = EquipmentLeft + 8;
    private const int SlotTop = PanelTop + 12;

    private const float FontSupersample = 20f / 48f;

    private static readonly Color PanelColor =
        new Color(0, 0, 0, 220);

    private static readonly Color TextColor =
        new Color(226, 201, 164);

    // Muted red used for HUD borders.
    private static readonly Color AccentColor =
        new Color(170, 55, 60);

    // Brighter red for the selected weapon.
    private static readonly Color SelectedColor =
        new Color(220, 75, 80);

    private static readonly Color EmptySlotColor =
        new Color(155, 134, 113);

    private static readonly Color KeyOffColor =
        new Color(75, 75, 75);

    private static readonly Color KeyOnColor =
        new Color(235, 181, 65);

    private static readonly string[] KeyIcon =
    {
        ".XXXX......",
        "XX...XXXXXX",
        "XX...XXXXXX",
        ".XXXX......"
    };

    private readonly SpriteFont font;
    private readonly Texture2D portraitTexture;
    private readonly ISprite medkitIcon;
    private readonly ISprite shieldIcon;
    private readonly ISprite energonIcon;

    public PlayerHud(SpriteFont font, Texture2D portraitTexture)
    {
        this.font = font;
        this.portraitTexture = portraitTexture;
        ItemSpriteFactory itemSprites = ItemSpriteFactory.Instance;
        medkitIcon = itemSprites.CreateItemSprite(ItemKind.Medkit);
        shieldIcon = itemSprites.CreateItemSprite(ItemKind.Shield);
        energonIcon = itemSprites.CreateItemSprite(ItemKind.Energon);
    }

    public void Draw(
        SpriteBatch spriteBatch,
        IPlayerHudInfo player,
        WeaponSelection weapons)
    {
        DrawPlayerStatus(spriteBatch, player);
        DrawEquipment(spriteBatch, player, weapons);
    }

}
