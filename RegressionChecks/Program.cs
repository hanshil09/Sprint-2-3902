using ArmadilloGame.Core;

if (args.Contains("--collision-reliability"))
{
    CollisionReliabilityChecks.Run();
    return;
}


if (args.Contains("--crate-colors"))
{
    CrateColorRuleChecks.Run();
    return;
}

if (args.Contains("--weapon-videos"))
{
    using var check = new WeaponVideoChecks();
    check.Run();
    return;
}

if (args.Contains("--hub-entry"))
{
    HubEntryChecks.Run();
    return;
}
if (args.Contains("--boomerang-crates"))
{
    BoomerangCrateChecks.Run();
    return;
}

if (args.Contains("--energon"))
{
    EnergonChecks.Run();
    return;
}

if (args.Contains("--ammo-crates"))
{
    AmmoCrateChecks.Run();
    return;
}

if (args.Contains("--outfits"))
{
    OutfitChecks.Run();
    return;
}

if (args.Contains("--boomerang-bounces"))
{
    BoomerangBounceChecks.Run();
    return;
}

if (args.Contains("--shield-protection"))
{
    ShieldProtectionChecks.Run();
    return;
}

if (args.Contains("--enemy-room-motion"))
{
    EnemyRoomMotionChecks.Run();
    return;
}

if (args.Contains("--boss-enemies"))
{
    BossEnemyChecks.Run();
    return;
}

if (args.Contains("--merge"))
{
    MergeCompatibilityChecks.Run();
    return;
}

if (args.Contains("--checkpoints"))
{
    CheckpointChecks.Run();
    return;
}

if (args.Contains("--arena-render"))
{
    using var preview = new ArenaRenderCheck();
    preview.Run();
    return;
}

if (args.Contains("--boss-stages"))
{
    BossStageChecks.Run();
    return;
}

if (args.Contains("--restart"))
{
    RestartChecks.Run();
    return;
}

if (args.Contains("--eagle"))
{
    EagleArenaChecks.Run();
    return;
}


if (args.Contains("--boss"))
{
    BossChecks.Run();
    return;
}

if (args.Contains("--selfie"))
{
    SelfieChecks.Run();
    return;
}

if (args.Contains("--door-interactions"))
{
    DoorInteractionChecks.Run();
    return;
}

if (args.Contains("--audio"))
{
    AudioChecks.Run();
    return;
}

if (args.Contains("--pickups"))
{
    PickupChecks.Run();
    return;
}

if (args.Contains("--crate-drops"))
{
    CrateDropChecks.Run();
    return;
}

if (args.Contains("--room-progress"))
{
    RoomProgressChecks.Run();
    return;
}

if (args.Contains("--crumbling"))
{
    CrumblingChecks.Run();
    return;
}

// Default: small room-only suite for the presentation.
// The original full suite is still available with --extended.
if (args.Contains("--extended"))
{
    ExtendedChecks.Run();
    return;
}

int passed = 0;
void Check(string name, bool condition)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
    passed++;
}

Console.WriteLine("BASIC ROOM CHECKS");
var roomFiles = Directory.GetFiles("3902 proj/Content/Levels", "*.room").Order().ToArray();
Check("at least one room file", roomFiles.Length > 0);
foreach (string path in roomFiles)
{
    string room = Path.GetFileNameWithoutExtension(path);
    LevelParseResult result = LevelParser.Parse(File.ReadAllLines(path));
    Check(room + ": valid room and player spawn", result.Success);
    RoomChecks.Validate(result.Data, room, Check);
}
Console.WriteLine($"{passed} basic room checks passed.");
