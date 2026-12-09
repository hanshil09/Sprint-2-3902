using ArmadilloGame.Core;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.UI;

internal sealed class BossIntroPoster
{
    private const int TearBands = 7;
    private readonly Texture2D texture;
    private readonly ISprite wingShadow = new EagleSprite(Color.Black * 0.78f, 310, BossPose.Idle);

    public BossIntroPoster(Texture2D texture)
    {
        this.texture = texture;
    }

    public void Update(GameTime time) => wingShadow.Update(time);

    public void Draw(SpriteBatch batch, Point viewport, float arrival, float shadow, float scratches)
    {
        Rectangle paper = PaperBounds(viewport);
        paper.Offset(0, -(int)(37 * (1f - arrival)));
        Fill(batch, new Rectangle(paper.X + 5, paper.Y + 7, paper.Width, paper.Height), Color.Black * 0.7f);
        batch.Draw(texture, paper, Color.White);
        wingShadow.Draw(batch, new Vector2(MathHelper.Lerp(-wingShadow.Width, viewport.X, shadow), paper.Y - 18));
        DrawTalonMarks(batch, paper, scratches);
    }

    public void DrawTorn(SpriteBatch batch, Point viewport, float tear)
    {
        Rectangle paper = PaperBounds(viewport);
        int drift = (int)(tear * viewport.X * 0.48f);
        int drop = (int)(tear * tear * 200f);
        Color tint = Color.White * (1f - tear);
        for (int row = 0; row < TearBands; row++)
        {
            int top = row * texture.Height / TearBands;
            int bottom = (row + 1) * texture.Height / TearBands;
            int split = texture.Width / 2 + (row % 2 == 0 ? -1 : 1) * texture.Width / 12;
            int destTop = row * paper.Height / TearBands;
            int destHeight = (row + 1) * paper.Height / TearBands - destTop;
            int destSplit = split * paper.Width / texture.Width;
            batch.Draw(texture, new Rectangle(paper.X - drift, paper.Y + destTop + drop, destSplit, destHeight),
                new Rectangle(0, top, split, bottom - top), tint);
            batch.Draw(texture, new Rectangle(paper.X + destSplit + drift, paper.Y + destTop + drop,
                paper.Width - destSplit, destHeight), new Rectangle(split, top, texture.Width - split, bottom - top), tint);
        }
    }

    private Rectangle PaperBounds(Point viewport)
    {
        int height = (int)(viewport.Y * 0.72f);
        int width = height * texture.Width / texture.Height;
        return new Rectangle((viewport.X - width) / 2, (viewport.Y - height) / 2, width, height);
    }

    private static void DrawTalonMarks(SpriteBatch batch, Rectangle paper, float progress)
    {
        int length = (int)(progress * 25);
        for (int claw = 0; claw < 3; claw++)
        {
            int left = paper.Center.X + (claw - 1) * 14;
            int top = paper.Y + paper.Height / 4 + claw * 8;
            for (int step = 0; step < length; step++)
            {
                Fill(batch, new Rectangle(left - step * 2, top + step * 4, 6, 5), new Color(48, 22, 15));
            }
        }
    }

    private static void Fill(SpriteBatch batch, Rectangle area, Color color) =>
        batch.Draw(SpriteAtlas.Texture, area, SpriteAtlas.WhitePixel, color);
}
