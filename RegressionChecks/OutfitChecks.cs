using ArmadilloGame.Core;

internal static class OutfitChecks
{
    public static void Run()
    {
        var outfits = new OutfitSelection();
        Check("all three supplied costumes are selectable", outfits.Outfits.Select(o => o.Name)
            .SequenceEqual(new[] { "Classic", "Blue", "Black & White" }));
        Check("default costume is selected initially", outfits.Selected.Name == "Classic");
        outfits.Change(1);
        Check("right arrow selects Blue", outfits.Selected.Name == "Blue"
            && outfits.Selected.Asset == "Sprites/dilloCostumes/dilloBlue");
        outfits.Change(1);
        Check("right arrow selects Black & White", outfits.Selected.Name == "Black & White"
            && outfits.Selected.Asset == "Sprites/dilloCostumes/dilloBW");
        outfits.Change(1);
        Check("right arrow wraps to Classic", outfits.Selected.Name == "Classic");
        outfits.Change(-1);
        Check("left arrow wraps to Black & White", outfits.Selected.Name == "Black & White");
        Check("shared selection preserves the selected option", ReferenceEquals(outfits.Selected, outfits.Outfits[2]));
        Console.WriteLine("7 outfit selection checks passed.");
    }
    private static void Check(string name, bool passed)
    {
        if (!passed)
        {
            throw new InvalidOperationException("FAIL: " + name);
        }
        Console.WriteLine("PASS: " + name);
    }
}
