using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

internal sealed class OutfitSelection
{
    internal sealed record Option(string Name, Texture2D Texture);
    private readonly Option[] outfits;

    public OutfitSelection(Option defaultOutfit, Option blue, Option blackAndWhite)
    {
        outfits = new[] { defaultOutfit, blue, blackAndWhite };
    }

    public int SelectedIndex { get; private set; }
    public Option Selected => outfits[SelectedIndex];

    public void Change(int direction)
    {
        SelectedIndex = (SelectedIndex + direction + outfits.Length) % outfits.Length;
    }
}
