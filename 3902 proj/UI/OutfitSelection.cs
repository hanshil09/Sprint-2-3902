using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

// Add supplied full-outfit previews here; Default uses the existing player sprite.
internal sealed class OutfitSelection
{
    public sealed record Option(string Name, Texture2D Texture = null, Rectangle? Source = null);
    public List<Option> Outfits { get; } = new() { new Option("Default") };
    public int SelectedIndex { get; private set; }
    public Option Selected => Outfits[SelectedIndex];

    public void Change(int direction)
    {
        SelectedIndex = (SelectedIndex + direction + Outfits.Count) % Outfits.Count;
    }
}
