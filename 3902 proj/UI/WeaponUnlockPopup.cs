using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Core;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;
using System.IO;
using System.Linq;

namespace ArmadilloGame.UI;

// Owns the modal celebration and its input, without controlling combat or inventory.
internal sealed partial class WeaponUnlockPopup : IDisposable
{
    private readonly Queue<WeaponKind> pending = new();
    private readonly SpriteFont font;
    private readonly Texture2D pixel;
    private ISprite icon;
    private WeaponKind weapon;
    private KeyboardState previousKeys;
    private MouseState previousMouse;
    private float elapsed;
    private Rectangle continueButton;

    private readonly GraphicsDevice graphicsDevice;
    private Texture2D[] animationFrames = Array.Empty<Texture2D>();

    private const float AnimationFrameDuration = 1f / 15f;
    public bool IsOpen { get; private set; }

    public WeaponUnlockPopup(GraphicsDevice device, SpriteFont font)
    {
        graphicsDevice = device;
        this.font = font;

        pixel = new Texture2D(device, 1, 1);
        pixel.SetData(new[] { Color.White });
    }

    public void Show(WeaponKind kind)
    {
        pending.Enqueue(kind);
        if (!IsOpen)
        {
            OpenNext();
        }
    }

    private void OpenNext()
    {
        weapon = pending.Dequeue();
        ItemKind kind = ItemKind.PistolPickup;
        if (weapon == WeaponKind.Shotgun)
        {
            kind = ItemKind.ShotgunPickup;
        }
        else if (weapon == WeaponKind.Molotov)
        {
            kind = ItemKind.MolotovPickup;
        }
        icon = ItemSpriteFactory.Instance.CreateItemSprite(kind);
        LoadWeaponAnimation();
        elapsed = 0;
        previousKeys = Keyboard.GetState();
        previousMouse = Mouse.GetState();
        IsOpen = true;
    }

    public void Update(GameTime time, Rectangle viewport, Point mousePosition)
    {
        elapsed += (float)time.ElapsedGameTime.TotalSeconds;
        icon.Update(time);
        continueButton = ButtonBounds(viewport);
        KeyboardState keys = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();
        bool confirm = keys.IsKeyDown(Keys.Enter) && previousKeys.IsKeyUp(Keys.Enter);
        bool click = mouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released
            && continueButton.Contains(mousePosition);
        if (elapsed >= 0.35f && (confirm || click))
        {
            IsOpen = false;
            if (pending.Count > 0)
            {
                OpenNext();
            }
        }
        previousKeys = keys;
        previousMouse = mouse;
    }

    public void Reset()
    {
        pending.Clear();
        IsOpen = false;
    }

    private void LoadWeaponAnimation()
    {
        // Molotov uses the extracted bomb video frames.
        string folder = weapon switch
        {
            WeaponKind.Molotov => "bomb",
            WeaponKind.Shotgun => "shotgun",
            WeaponKind.Pistol => "pistol",
            _ => null
        };

        if (folder == null)
        {
            animationFrames = Array.Empty<Texture2D>();
            return;
        }

        string directory = Path.Combine(
            AppContext.BaseDirectory,
            "Content",
            "Videos",
            "tutVids",
            folder);

        if (!Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException(
                $"Weapon animation folder not found: {directory}");
        }

        animationFrames = Directory.GetFiles(directory, "*.png")
            .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
            .Select(file =>
            {
                using FileStream stream = File.OpenRead(file);
                return Texture2D.FromStream(graphicsDevice, stream);
            })
            .ToArray();
    }

    private static Rectangle ButtonBounds(Rectangle view) =>
        new Rectangle(view.Center.X - 120, view.Center.Y + 108, 240, 44);

    public void Dispose()
    {
        foreach (Texture2D frame in animationFrames)
            frame.Dispose();

        pixel.Dispose();
    }
}
