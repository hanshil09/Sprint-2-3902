using Microsoft.Xna.Framework;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;

internal static class RoomSpawnSafetyChecks
{
    public static void Run()
    {
        foreach (string path in Directory.GetFiles("3902 proj/Content/Levels", "*.room"))
        {
            if (Path.GetFileName(path) == "test.room")
            {
                continue;
            }
            var data = LevelParser.Parse(File.ReadAllLines(path)).Data;
            var level = new Level(data);
            var player = new Player(level.PlayerStart, level.Blocks, new ProjectileManager());
            foreach (var door in data.Doors)
            {
                if (!door.Kind.TargetRoomIndex.HasValue)
                {
                    continue;
                }
                Vector2 position = level.ArrivalFrom(door.Kind.TargetRoomIndex.Value);
                var body = new Rectangle((int)position.X, (int)position.Y, player.Width, player.Height);
                BossStageFixture.Check("safe arrival: " + Path.GetFileName(path) + " from "
                    + door.Kind.TargetRoomIndex.Value, level.WorldBounds.Contains(body)
                    && level.Blocks.All(block => !BlockCollisionOperations.IntersectsBlock(body, block))
                    && level.DoorBounds.All(bounds => !bounds.Intersects(body)));
            }
        }
        var collisions = new CollisionManager(600, 600);
        var moving = new Player(new Vector2(100, 100), Array.Empty<ArmadilloGame.Interfaces.IBlock>(),
            new ProjectileManager(), collisionManager: collisions);
        moving.Bounce(600);
        moving.EnterRoom(Array.Empty<ArmadilloGame.Interfaces.IBlock>(), new ProjectileManager(), new Vector2(100, 100));
        moving.Update(BossStageFixture.Step(0.02));
        BossStageFixture.Check("room entry clears previous launch velocity", moving.Position.Y >= 100);
    }
}
