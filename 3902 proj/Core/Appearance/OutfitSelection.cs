using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.Core;

// One selection is shared by the outfit menu and every player presentation.
internal sealed class OutfitSelection
{
    internal sealed record Option(string Name, string Asset, Texture2D Texture);
    public static Rectangle PreviewSource => new Rectangle(8, 64, 62, 92);
    public static Rectangle BallSource => new Rectangle(662, 116, 42, 42);
    private readonly Option[] outfits;
    public IReadOnlyList<Option> Outfits { get; }
    public int SelectedIndex { get; private set; }
    public Option Selected => outfits[SelectedIndex];

    public OutfitSelection(ContentManager content = null)
    {
        outfits = new[]
        {
            Load("Classic", "dilloDefault", content),
            Load("Blue", "dilloBlue", content),
            Load("Black & White", "dilloBW", content)
        };
        Outfits = System.Array.AsReadOnly(outfits);
    }
    private static Option Load(string name, string file, ContentManager content)
    {
        string asset = "Sprites/dilloCostumes/" + file;
        return new Option(name, asset, content?.Load<Texture2D>(asset));
    }
    public void Change(int direction)
    {
        SelectedIndex = ((SelectedIndex + direction) % outfits.Length + outfits.Length) % outfits.Length;
    }
}
