
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;

namespace ArmadilloGame;

internal class FrameAnimation
{
    private readonly List<Texture2D> frames = new();
    private float elapsedTime;
    private readonly float frameDuration;

    public Vector2 Position { get; set; }
    public float Scale { get; set; } = 1f;

    public FrameAnimation(
        GraphicsDevice graphicsDevice,
        string folderPath,
        float framesPerSecond = 15f)
    {
        frameDuration = 1f / framesPerSecond;

        string[] files = Directory.GetFiles(folderPath, "*.png");
        Array.Sort(files, StringComparer.OrdinalIgnoreCase);

        foreach (string file in files)
        {
            using FileStream stream = File.OpenRead(file);
            frames.Add(Texture2D.FromStream(graphicsDevice, stream));
        }

        if (frames.Count == 0)
            throw new InvalidOperationException(
                $"No PNG frames found in: {folderPath}");
    }

    public void Update(GameTime gameTime)
    {
        ArgumentNullException.ThrowIfNull(gameTime);
        elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

        while (elapsedTime >= frameDuration)
        {
            elapsedTime -= frameDuration;
            CurrentFrame = (CurrentFrame + 1) % frames.Count;
        }
    }

    private int CurrentFrame { get; set; }

    public void Draw(SpriteBatch spriteBatch)
    {
        ArgumentNullException.ThrowIfNull(spriteBatch);
        Texture2D frame = frames[CurrentFrame];

        spriteBatch.Draw(
            frame,
            Position,
            null,
            Color.White,
            0f,
            Vector2.Zero,
            Scale,
            SpriteEffects.None,
            0f);
    }

    public void Dispose()
    {
        foreach (Texture2D frame in frames)
            frame.Dispose();

        frames.Clear();
    }
}
