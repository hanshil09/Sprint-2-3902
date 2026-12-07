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
        var preview = new Rectangle(panel.Left + 105, panel.Top + 120, 170, 230);
        OutfitSelection.Option outfit = selection.Selected;
        Texture2D texture = outfit.Texture ?? playerTexture;
        Rectangle? source = outfit.Source;
        if (outfit.Texture == null)
        {
            source = new Rectangle(8, 64, 62, 92);
        }
        batch.Draw(texture, preview, source, Color.White);
        Text(batch, "Full outfit", panel.Left + 440, panel.Top + 150, Color.Wheat);
        Text(batch, outfit.Name, panel.Left + 515, panel.Top + 210, Color.Gold);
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
        Text(batch, selection.Selected.Name + " outfit", panel.Left + 65, panel.Top + 380, Color.Wheat);
        Text(batch, "Enter: start    F1 / H: controls", panel.Left + 35, panel.Bottom - 55, Color.Wheat);
    }

    private void Text(SpriteBatch batch, string text, int x, int y, Color color) =>
        batch.DrawString(font, text, new Vector2(x, y), color, 0, Vector2.Zero, 0.45f, SpriteEffects.None, 0);
}
