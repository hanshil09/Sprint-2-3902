
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArmadilloGame.Rendering
{
    internal static class PixelArtRenderer
    {

        public static void Draw(
            SpriteBatch spriteBatch,
            Texture2D pixelTexture,
            Rectangle pixelSource,
            string[] shape,
            char filledCharacter,
            Point position,
            int pixelSize,
            Color color,
            int drawSize = 0)
        {
            if (shape == null || shape.Length == 0 || pixelSize <= 0)
            {
                return;
            }

            int actualDrawSize = drawSize > 0 ? drawSize : pixelSize;

            for (int row = 0; row < shape.Length; row++)
            {
                for (int column = 0; column < shape[row].Length; column++)
                {
                    if (shape[row][column] != filledCharacter)
                    {
                        continue;
                    }

                    DrawPixel(
                        spriteBatch,
                        pixelTexture,
                        pixelSource,
                        new Rectangle(
                            position.X + column * pixelSize,
                            position.Y + row * pixelSize,
                            actualDrawSize,
                            actualDrawSize),
                        color);
                }
            }
        }


        public static void DrawPixel(
            SpriteBatch spriteBatch,
            Texture2D pixelTexture,
            Rectangle pixelSource,
            Rectangle bounds,
            Color color)
        {
            spriteBatch.Draw(
                pixelTexture,
                bounds,
                pixelSource,
                color);
        }
    }
}
