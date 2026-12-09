using ArmadilloGame.Factories;
using ArmadilloGame.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

internal sealed partial class OutfitMenu
{
    public void Draw(SpriteBatch batch, Viewport viewport)
    {
        Layout(viewport);
        overlay.DrawPanel(batch, panel);
        Text(batch, "CHOOSE YOUR OUTFIT", panel.Left + 35, panel.Top + 25, Color.Wheat);
        OutfitSelection.Option outfit = selection.Selected;
        Rectangle source = PlayerSpriteFactory.OutfitPreviewFrame;
        const int previewHeight = 230;
        int previewWidth = previewHeight * source.Width / source.Height;
        var preview = new Rectangle(panel.Left + 190 - previewWidth / 2,
            panel.Top + 120, previewWidth, previewHeight);
        batch.Draw(outfit.Texture, preview, source, Color.White);
        Text(batch, "Outfit color", panel.Left + 440, panel.Top + 150, Color.Wheat);
        int labelWidth = (int)(font.MeasureString(outfit.Name).X * TextScale);
        Text(batch, outfit.Name, panel.Left + 590 - labelWidth / 2, panel.Top + 210, Color.Gold);
        for (int i = 0; i < arrows.Length; i++)
        {
            overlay.DrawPanel(batch, arrows[i]);
            string symbol = "<";
            if (i % 2 == 1)
            {
                symbol = ">";
            }
            Text(batch, symbol, arrows[i].X + 15, arrows[i].Y + 8, Color.Wheat);
        }
        overlay.DrawPanel(batch, startButton);
        Text(batch, "START GAME", startButton.X + 60, startButton.Y + 17, Color.Gold);
        Text(batch, "Left / Right: outfit    Enter: start    F1 / H: controls",
            panel.Left + 35, panel.Bottom - 55, Color.Wheat);
    }

    private const float TextScale = 0.45f;

    private void Text(SpriteBatch batch, string text, int x, int y, Color color) =>
        batch.DrawString(font, text, new Vector2(x, y), color, 0, Vector2.Zero, TextScale, SpriteEffects.None, 0);
}
