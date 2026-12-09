using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;

namespace ArmadilloGame.UI;

internal sealed partial class WeaponUnlockPopup
{
    private void LoadWeaponAnimation()
    {
        string folder = weapon switch
        {
            WeaponKind.Molotov => "bomb",
            WeaponKind.Shotgun => "shotgun",
            WeaponKind.Pistol => "pistol",
            _ => null
        };
        ClearAnimation();
        if (folder == null)
        {
            return;
        }
        string assetFolder = "Videos/tutVids/" + folder;
        string directory = Path.Combine(AppContext.BaseDirectory, animationContent.RootDirectory,
            "Videos", "tutVids", folder);
        // The content pipeline builds PNG frames into XNB assets, owned and cached by ContentManager.
        animationFrames = Directory.GetFiles(directory, "frame_*.xnb")
            .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
            .Select(file => animationContent.Load<Texture2D>(assetFolder + "/" + Path.GetFileNameWithoutExtension(file)))
            .ToArray();
        if (animationFrames.Length == 0)
        {
            throw new InvalidOperationException("No compiled tutorial frames found in: " + directory);
        }
    }

    private void ClearAnimation()
    {
        animationFrames = Array.Empty<Texture2D>();
        animationContent.Unload();
    }

    private void DrawAnimation(SpriteBatch batch, Rectangle showcase)
    {
        if (animationFrames.Length > 0)
        {
            int frameIndex = (int)(elapsed / AnimationFrameDuration)
                % animationFrames.Length;

            Texture2D frame = animationFrames[frameIndex];

            float scale = Math.Min(
                330f / frame.Width,
                130f / frame.Height);

            int width = (int)(frame.Width * scale);
            int height = (int)(frame.Height * scale);

            Rectangle destination = new Rectangle(
                showcase.Center.X - width / 2,
                showcase.Center.Y - height / 2,
                width,
                height);

            batch.Draw(frame, destination, Color.White);
        }
        else
        {
            icon.Draw(batch, new Vector2(
                showcase.Center.X - icon.Width / 2,
                showcase.Center.Y - icon.Height / 2));
        }

    }
}
