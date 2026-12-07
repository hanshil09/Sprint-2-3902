using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.Rendering;

// Builds three drifting cloud layers in world coordinates, independently of camera movement.
internal sealed class MazeCloudField : IDisposable
{
    private const int Width = 192;
    private const int Height = 108;
    private readonly Texture2D texture;
    private readonly Color[] pixels = new Color[Width * Height];
    private double seconds;
    private double lastRefresh = -1;
    private Rectangle previousView;
    private Vector2 previousPlayer;

    public MazeCloudField(GraphicsDevice device)
    {
        texture = new Texture2D(device, Width, Height);
    }

    public void Update(GameTime time) => seconds += time.ElapsedGameTime.TotalSeconds;

    public void Draw(SpriteBatch batch, Rectangle view, Vector2 player, float radius)
    {
        if (seconds - lastRefresh >= 0.08 || view != previousView
            || Vector2.DistanceSquared(player, previousPlayer) > 9)
        {
            Refresh(view, player, radius);
            lastRefresh = seconds;
            previousView = view;
            previousPlayer = player;
        }
        batch.Draw(texture, view, Color.White);
    }

    private void Refresh(Rectangle view, Vector2 player, float radius)
    {
        float drift = (float)(seconds % 3600);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var world = new Vector2(view.Left + (x + 0.5f) * view.Width / Width,
                    view.Top + (y + 0.5f) * view.Height / Height);
                float broad = Noise((world.X + drift * 11) / 180, (world.Y + drift * 3) / 140);
                float middle = Noise((world.X - drift * 17 + 400) / 85, (world.Y + drift * 7) / 100);
                float wisps = Noise((world.X + drift * 24) / 38, (world.Y - drift * 9 + 900) / 48);
                float density = broad * 0.55f + middle * 0.32f + wisps * 0.13f;
                float opacity = MathHelper.Lerp(0.76f, 0.98f,
                    MathHelper.SmoothStep(0, 1, MathHelper.Clamp((density - 0.2f) / 0.6f, 0, 1)));
                float distance = Vector2.Distance(world, player);
                float edge = radius * (0.9f + middle * 0.16f);
                float reveal = MathHelper.SmoothStep(0, 1,
                    MathHelper.Clamp((distance - edge * 0.48f) / (edge * 0.52f), 0, 1));
                Color shade = Color.Lerp(new Color(24, 31, 43), new Color(92, 105, 119), middle);
                pixels[y * Width + x] = shade * (opacity * reveal);
            }
        }
        texture.SetData(pixels);
    }

    private static float Noise(float x, float y)
    {
        int left = (int)MathF.Floor(x);
        int top = (int)MathF.Floor(y);
        float horizontal = MathHelper.SmoothStep(0, 1, x - left);
        float vertical = MathHelper.SmoothStep(0, 1, y - top);
        return MathHelper.Lerp(MathHelper.Lerp(Hash(left, top), Hash(left + 1, top), horizontal),
            MathHelper.Lerp(Hash(left, top + 1), Hash(left + 1, top + 1), horizontal), vertical);
    }

    private static float Hash(int x, int y)
    {
        unchecked
        {
            uint value = (uint)(x * 374761393 + y * 668265263);
            value = (value ^ (value >> 13)) * 1274126177;
            return (value ^ (value >> 16)) / (float)uint.MaxValue;
        }
    }

    public void Dispose() => texture.Dispose();
}
