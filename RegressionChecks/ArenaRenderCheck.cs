using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Factories;
using ArmadilloGame.Sprites;

// Uses the real content pipeline and renderer to catch missing textures and bad source rectangles.
internal sealed class ArenaRenderCheck : Game
{
    private readonly GraphicsDeviceManager graphics;
    private SpriteBatch batch;
    private RasterizerState clip;
    private RenderTarget2D target;
    private Room room;
    private Player player;
    private Boss boss;
    private SpriteFont font;
    public ArenaRenderCheck()
    {
        graphics = new GraphicsDeviceManager(this);
        graphics.PreferredBackBufferWidth = 960;
        graphics.PreferredBackBufferHeight = 540;
        string output = Path.GetRelativePath(Path.GetFullPath("RegressionChecks"), AppContext.BaseDirectory);
        Content.RootDirectory = Path.GetFullPath(Path.Combine("3902 proj", output, "Content"));
    }
    protected override void LoadContent()
    {
        SpriteAtlas.LoadAllTextures(Content);
        PlayerSpriteFactory.Instance.LoadAllTextures(Content);
        EnemySpriteFactory.Instance.LoadAllTextures(Content);
        ProjectileSpriteFactory.Instance.LoadAllTextures(Content);
        BlockSpriteFactory.Instance.LoadAllTextures(Content);
        ItemSpriteFactory.Instance.LoadAllTextures(Content);
        font = Content.Load<SpriteFont>("Fonts/Controls");
        batch = new SpriteBatch(GraphicsDevice);
        clip = new RasterizerState { ScissorTestEnable = true };
        target = new RenderTarget2D(GraphicsDevice, 1920, 1080);
        var data = LevelParser.Parse(File.ReadAllLines("3902 proj/Content/Levels/fortress-07.room")).Data;
        var level = new Level(data);
        var shots = new ProjectileManager();
        player = new Player(level.PlayerStart, level.Blocks, shots, level.Gravity);
        player.Position = new Vector2(96, 444 - player.Height);
        room = RoomFactory.CreateRoom(level, player, shots);
        boss = room.Enemies.Objects.OfType<Boss>().Single();
    }
    private void Advance(double seconds)
    {
        for (int i = 0; i < (int)(seconds * 60); i++)
        {
            room.Update(new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(1.0 / 60)));
        }
    }
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(target);
        GraphicsDevice.Clear(new Color(57, 34, 24));
        Advance(8.6);
        Snapshot(0, 0, 0, "BARREL PHASE");
        Advance(4.9);
        Snapshot(960, 0, 0, "SMALL EAGLE HELPERS");
        boss.TakeDamage(15);
        Advance(10);
        player.Position = new Vector2(480, -100);
        Snapshot(0, 540, -300, "APPEARING CLIMBING ROUTE");
        var summit = room.Level.ArenaPlatforms[^1];
        player.Position = new Vector2(580, summit.Position.Y - player.Height);
        Advance(0.1);
        Snapshot(960, 540, -580, "UPPER ARENA");
        GraphicsDevice.SetRenderTarget(null);
        string output = "Documentation/BossArena-Preview.png";
        using (var file = File.Create(output))
        {
            target.SaveAsPng(file, target.Width, target.Height);
        }
        Console.WriteLine("PASS: real boss sprites and four arena phases rendered to " + output);
        Exit();
    }
    private void Snapshot(int left, int top, int worldTop, string label)
    {
        GraphicsDevice.ScissorRectangle = new Rectangle(left, top, 960, 540);
        batch.Begin(samplerState: SamplerState.PointClamp, rasterizerState: clip,
            transformMatrix: Matrix.CreateTranslation(left, top - worldTop, 0));
        room.Draw(batch);
        player.Draw(batch);
        batch.DrawString(font, label, new Vector2(16, worldTop + 16), Color.White);
        batch.End();
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            clip?.Dispose();
            target?.Dispose();
            batch?.Dispose();
            graphics.Dispose();
        }
        base.Dispose(disposing);
    }
}
