using System.Text.RegularExpressions;
using ArmadilloGame.Core;

internal static class HubEntryChecks
{
    public static void Run()
    {
        string source = File.ReadAllText("3902 proj/Core/Rooms/RoomFactory.cs");
        var declaration = Regex.Match(source, @"CreateCampaign\(\) => new\(([\s\S]*?)\);");
        string[] rooms = Regex.Matches(declaration.Value, "\"(Content/Levels/[^\"]+)\"")
            .Select(m => m.Groups[1].Value).ToArray();
        Check("game starts at Command Hub with all eight rooms", RoomFactory.CreateCampaign().RoomCount == 8 && rooms.Length == 8 && rooms[0].EndsWith("hub-00.room"));
        for (int index = 0; index < rooms.Length; index++)
        {
            var parsed = LevelParser.Parse(File.ReadAllLines("3902 proj/" + rooms[index]));
            Check("room parses: " + rooms[index], parsed.Success);
            Check("door destinations are valid: " + rooms[index], parsed.Data.Doors.All(d =>
                !d.Kind.TargetRoomIndex.HasValue || d.Kind.TargetRoomIndex.Value < rooms.Length));
        }
        var hub = LevelParser.Parse(File.ReadAllLines("3902 proj/" + rooms[0])).Data;
        Check("hub links to every original room", Enumerable.Range(1, 7).All(index =>
            hub.Doors.Any(d => d.Kind.TargetRoomIndex == index)));
        var boss = LevelParser.Parse(File.ReadAllLines("3902 proj/" + rooms[7])).Data;
        Check("boss room has its original return door", boss.Doors.Any(d => d.Kind.TargetRoomIndex == 6));
        Console.WriteLine("Hub entry checks passed.");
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
