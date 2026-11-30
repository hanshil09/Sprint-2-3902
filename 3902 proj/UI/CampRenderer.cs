using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Entities;

namespace ArmadilloGame.UI;

internal sealed class CampRenderer
{
    private const int FrameWidth = 48;
    private const int FrameHeight = 64;
    private const int EmberFramesPerSecond = 5;
    private static readonly Color InactiveTint = new Color(185, 173, 157);
    private readonly Texture2D spriteSheet;

    public CampRenderer(Texture2D spriteSheet)
    {
        this.spriteSheet = spriteSheet;
    }

    public void Draw(SpriteBatch batch, Campfire camp, bool active)
    {
        if (camp == null) return;
        bool lit = camp.Phase != CampPhase.Unlit;
        int frame = lit ? 1 + (int)(camp.AnimationTime * EmberFramesPerSecond) % 2 : 0;
        Rectangle source = new Rectangle(frame * FrameWidth, 0, FrameWidth, FrameHeight);
        Color tint = lit && !active ? InactiveTint : Color.White;
        batch.Draw(spriteSheet, camp.Position, source, tint);
    }
}
