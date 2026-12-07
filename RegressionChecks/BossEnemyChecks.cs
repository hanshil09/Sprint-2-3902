using Microsoft.Xna.Framework;
using ArmadilloGame.Collisions;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Sprites;

internal static class BossEnemyChecks
{
    public static void Run()
    {
        var f = new BossStageFixture();
        var collisions = new CollisionManager(960, 540);
        collisions.SetWorldBounds(f.Level.WorldBounds);
        var room = RoomFactory.CreateRoom(f.Level, f.Player, f.Projectiles, collisions);
        var residents = room.Enemies.Objects.OfType<Enemy>().Where(e => ExtraEnemySprites.Supports(e.Kind)).ToArray();
        Check("mushroom, plant, and slug each spawn once", residents.Length == 3
            && residents.Select(e => e.Kind).Distinct().Count() == 3);
        Check("all three spawn clear of blocks on supported ledges", residents.All(e =>
            CheckpointPlacement.IsSafe(e.Bounds, f.Level.Blocks, f.Level.WorldBounds)));
        Check("new enemies do not overlap pickups at spawn", residents.All(e =>
            f.Level.Items.All(item => !e.Bounds.Intersects(item.Bounds))));
        var plant = residents.Single(e => e.Kind == EnemyKind.EvilPlant);
        var origin = plant.Position;
        f.Player.Position = new Vector2(600, 300);
        for (int frame = 0; frame < 180; frame++)
        {
            plant.Update(BossStageFixture.Step(1.0 / 60));
        }
        Check("plant stays rooted and shoots through existing projectile system", plant.Position == origin
            && f.Projectiles.Projectiles.Count > 0);
        var slug = residents.Single(e => e.Kind == EnemyKind.Slug);
        for (int frame = 0; frame < 600; frame++)
        {
            slug.Update(BossStageFixture.Step(1.0 / 60));
        }
        Check("slug patrol stays on its ledge", slug.Bounds.Left >= 384 && slug.Bounds.Right <= 512
            && slug.Bounds.Bottom == 412);
        var mushroom = residents.Single(e => e.Kind == EnemyKind.Mushroom);
        float initialY = mushroom.Position.Y;
        for (int frame = 0; frame < 12; frame++)
        {
            mushroom.Update(BossStageFixture.Step(1.0 / 60));
        }
        Check("mushroom hops using existing leap behavior", mushroom.Position.Y < initialY);
        var beforeIce = mushroom.Position;
        var ice = new IceProjectile(Vector2.Zero, Vector2.UnitX, false, false, new BossTestSprite(8));
        ice.HitEnemy(mushroom);
        mushroom.Update(BossStageFixture.Step(0.2));
        Check("new ground enemies use existing freeze rules", mushroom.Position == beforeIce && !ice.IsActive);
        var boss = room.Enemies.Objects.OfType<Boss>().Single();
        boss.MinimumHealth = 0;
        boss.TakeDamage(100);
        room.Update(BossStageFixture.Step(0.016));
        Check("boss defeat clears the extra enemies and their projectiles", residents.All(e => e.IsDestroyed)
            && f.Projectiles.Projectiles.Count == 0);
        var revisited = RoomFactory.CreateRoom(f.Level, f.Player, f.Projectiles, collisions);
        Check("defeated encounter does not respawn its extra enemies", revisited.Enemies.Objects.Count == 0);
        var data = LevelParser.Parse(File.ReadAllLines("3902 proj/Content/Levels/desert-01.room")).Data;
        var other = new Level(data);
        var objects = new GameObjectCycler();
        ArenaResidents.Add(other, f.Player, f.Projectiles, collisions, objects);
        Check("other rooms do not gain boss arena enemies", objects.Objects.Count == 0);
    }
    private static void Check(string name, bool condition)
    {
        if (!condition)
        {
            throw new InvalidOperationException("FAIL: " + name);
        }
        Console.WriteLine("PASS: " + name);
    }
}
