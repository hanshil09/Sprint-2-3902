using ArmadilloGame.Entities;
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
    private static void DrawPlayerStatus(
        SpriteBatch spriteBatch,
        IPlayerHudInfo player)
    {
        Rectangle panel = new Rectangle(
            StatusLeft,
            PanelTop,
            StatusWidth,
            StatusHeight);

        DrawPanel(spriteBatch, panel);

        // Portrait frame.
        Rectangle portrait = new Rectangle(
            PortraitX,
            PortraitY,
            PortraitSize,
            PortraitSize);

        Fill(
            spriteBatch,
            new Rectangle(
                portrait.X - 2,
                portrait.Y - 2,
                portrait.Width + 4,
                portrait.Height + 4),
            Color.Black);

        Fill(
            spriteBatch,
            new Rectangle(
                portrait.X - 1,
                portrait.Y - 1,
                portrait.Width + 2,
                portrait.Height + 2),
            AccentColor);

        Fill(
            spriteBatch,
            portrait,
            new Color(29, 22, 20));

        spriteBatch.Draw(
            PlayerSpriteFactory.Instance.OutfitTexture,
            portrait,
            PortraitSource,
            Color.White);

        // Health to the right of the portrait.
  

        HeartMeter.Draw(
            spriteBatch,
            new Vector2(HealthLeft, HeartsTop),
            player.Health,
            player.MaxHealth,
            HealthHeartCount,
            Color.Crimson);

        // Key silhouette: empty when not owned, gold when owned.
        bool hasKey = player.KeyCount > 0;

        DrawKeyIcon(
            spriteBatch,
            new Point(HealthLeft, KeyTop),
            hasKey ? KeyOnColor : KeyOffColor);
    }

    private static void DrawKeyIcon(
        SpriteBatch spriteBatch,
        Point position,
        Color color)
    {

        PixelArtRenderer.Draw(
            spriteBatch,
            SpriteAtlas.Texture,
            SpriteAtlas.WhitePixel,
            KeyIcon,
            'X',
            position,
            2,
            color);

    }

}
