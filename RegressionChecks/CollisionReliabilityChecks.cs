using Microsoft.Xna.Framework;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Interfaces;
using static BossStageFixture;

internal static class CollisionReliabilityChecks
{
    public static void Run()
    {
        RoomSpawnSafetyChecks.Run();
        var narrow = new Rectangle(0, 0, 31, 31);
        var occupied = new[] { new Rectangle(0, 0, 5, 31), new Rectangle(25, 0, 6, 31) };
        BossStageFixture.Check("spawn finds an off-grid opening", LevelSpawnSearch.TryFind(new Vector2(5, 5),
            20, 20, narrow, occupied, out Vector2 spawn) && spawn == new Vector2(5, 5));
        BossStageFixture.Check("impossible spawn reports failure", !LevelSpawnSearch.TryFind(Vector2.Zero,
            40, 40, narrow, occupied, out _));
        var room = new Rectangle(0, 0, 600, 600);
        IBlock[] corner = new IBlock[] { new TestBlock(new Rectangle(110, 80, 10, 50)),
            new TestBlock(new Rectangle(80, 110, 50, 10)) };
        Vector2 clear = BlockCollisionOperations.RecoverOverlap(new Vector2(100, 100),
            new Point(20, 20), room, corner);
        BossStageFixture.Check("overlap recovery clears both walls", clear == new Vector2(90, 90));
        Vector2 reverse = BlockCollisionOperations.RecoverOverlap(new Vector2(100, 100),
            new Point(20, 20), room, corner.Reverse().ToArray());
        BossStageFixture.Check("overlap recovery is independent of wall order", reverse == clear);
        var slider = new MovingPlatform(new Vector2(100, 200), 3, new Vector2(200, 0), 100,
            new BossTestSprite(32));
        slider.Update(Step(0.1));
        Vector2 carried = MovingPlatformCollision.ResolvePlayerPosition(new Vector2(120, 180),
            new Point(20, 20), room, new IBlock[] { slider }, slider);
        BossStageFixture.Check("slider carries rider by its actual movement", carried == new Vector2(130, 180));
        Vector2 detached = MovingPlatformCollision.ResolvePlayerPosition(new Vector2(300, 100),
            new Point(20, 20), room, new IBlock[] { slider }, slider);
        BossStageFixture.Check("old support cannot carry a detached player", detached == new Vector2(300, 100));
        var fast = new MovingPlatform(new Vector2(50, 200), 1, new Vector2(300, 0), 1000,
            new BossTestSprite(32));
        fast.Update(Step(0.2));
        Vector2 pushed = MovingPlatformCollision.ResolvePlayerPosition(new Vector2(150, 198),
            new Point(20, 20), room, new IBlock[] { fast }, null);
        BossStageFixture.Check("fast slider cannot pass through the player", pushed.X == fast.Bounds.Right);
        var down = new MovingPlatform(new Vector2(100, 200), 3, new Vector2(0, 100), 100,
            new BossTestSprite(32));
        down.Update(Step(0.1));
        Vector2 lowered = MovingPlatformCollision.ResolvePlayerPosition(new Vector2(120, 180),
            new Point(20, 20), room, new IBlock[] { down }, down);
        BossStageFixture.Check("descending elevator keeps its rider on top", lowered == new Vector2(120, 190));
        var lift = new MovingPlatform(new Vector2(100, 200), 3, new Vector2(0, -100), 100,
            new BossTestSprite(32));
        var ceiling = new TestBlock(new Rectangle(100, 150, 96, 20));
        lift.Update(Step(0.2));
        Vector2 safe = MovingPlatformCollision.ResolvePlayerPosition(new Vector2(120, 180),
            new Point(20, 20), room, new IBlock[] { lift, ceiling }, lift);
        BossStageFixture.Check("blocked elevator stops instead of crushing its rider", safe == new Vector2(120, 180)
            && lift.Position.Y == 200 && lift.Delta == Vector2.Zero);
    }
    private sealed class TestBlock : IBlock
    {
        public TestBlock(Rectangle bounds) { Bounds = bounds; }
        public Rectangle Bounds { get; }
        public bool IsSolid => true;
        public Vector2 Position { get; set; }
        public void Update(GameTime time) { }
        public void Draw(Microsoft.Xna.Framework.Graphics.SpriteBatch batch) { }
    }
}
