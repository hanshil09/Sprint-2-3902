using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.Rendering
{
    internal sealed class CloudRenderer : IDisposable
    {
        private const int CrateWorkshopRoomIndex = 5;
        private const int TextureWidth = 192;
        private const int TextureHeight = 96;
        private const float RepeatDistance = 1200f;
        private const float CloudSpeed = 5f;
        private const float CameraParallax = 0.12f;

        private static readonly Cloud[] Clouds =
        {
            new Cloud(45, 70, 200, 100, 0.62f),
            new Cloud(390, 175, 170, 85, 0.48f),
            new Cloud(780, 90, 190, 95, 0.56f)
        };

        private static readonly CloudPuff[] Puffs =
        {
            new CloudPuff(0.17f, 0.62f, 0.16f, 0.28f, 0.34f),
            new CloudPuff(0.35f, 0.46f, 0.17f, 0.34f, 0.43f),
            new CloudPuff(0.57f, 0.49f, 0.19f, 0.32f, 0.41f),
            new CloudPuff(0.78f, 0.61f, 0.15f, 0.25f, 0.34f),
            new CloudPuff(0.50f, 0.70f, 0.38f, 0.16f, 0.28f)
        };

        private readonly Texture2D cloudTexture;
        private float elapsedSeconds;

        public CloudRenderer(GraphicsDevice graphicsDevice)
        {
            ArgumentNullException.ThrowIfNull(graphicsDevice);
            cloudTexture = CreateCloudTexture(graphicsDevice);
        }

        public void Update(GameTime gameTime)
        {
            ArgumentNullException.ThrowIfNull(gameTime);
            elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle viewBounds, Matrix view, int roomIndex)
        {
            ArgumentNullException.ThrowIfNull(spriteBatch);
            if (roomIndex != CrateWorkshopRoomIndex) return;

            float offset = (elapsedSeconds * CloudSpeed - viewBounds.Left * CameraParallax) % RepeatDistance;
            if (offset < 0) offset += RepeatDistance;

            spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.LinearClamp,
                transformMatrix: view);

            foreach (Cloud cloud in Clouds)
            {
                for (int repeat = -1; repeat <= 1; repeat++)
                {
                    float x = cloud.X + offset + repeat * RepeatDistance;
                    if (x + cloud.Width < 0 || x > viewBounds.Width) continue;

                    var destination = new Rectangle(
                        viewBounds.Left + (int)x,
                        viewBounds.Top + cloud.Y,
                        cloud.Width,
                        cloud.Height);
                    spriteBatch.Draw(cloudTexture, destination, new Color(230, 239, 250) * cloud.Opacity);
                }
            }

            spriteBatch.End();
        }

        public void Dispose() => cloudTexture.Dispose();

        private static Texture2D CreateCloudTexture(GraphicsDevice graphicsDevice)
        {
            var texture = new Texture2D(graphicsDevice, TextureWidth, TextureHeight);
            var pixels = new Color[TextureWidth * TextureHeight];

            for (int y = 0; y < TextureHeight; y++)
            {
                float normalizedY = y / (float)(TextureHeight - 1);
                for (int x = 0; x < TextureWidth; x++)
                {
                    float normalizedX = x / (float)(TextureWidth - 1);
                    float alpha = 0f;

                    foreach (CloudPuff puff in Puffs)
                    {
                        float dx = (normalizedX - puff.X) / puff.RadiusX;
                        float dy = (normalizedY - puff.Y) / puff.RadiusY;
                        float contribution = puff.Opacity * MathF.Exp(-3f * (dx * dx + dy * dy));
                        alpha = 1f - (1f - alpha) * (1f - contribution);
                    }

                    byte channel = (byte)MathF.Round(alpha * byte.MaxValue);
                    pixels[y * TextureWidth + x] = new Color(channel, channel, channel, channel);
                }
            }

            texture.SetData(pixels);
            return texture;
        }

        private readonly record struct Cloud(int X, int Y, int Width, int Height, float Opacity);

        private readonly record struct CloudPuff(
            float X,
            float Y,
            float RadiusX,
            float RadiusY,
            float Opacity);
    }
}
