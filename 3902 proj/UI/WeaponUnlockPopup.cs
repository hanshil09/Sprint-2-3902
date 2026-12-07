using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Core;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;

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
    public bool IsOpen { get; private set; }

    public WeaponUnlockPopup(GraphicsDevice device, SpriteFont font)
    {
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

    private static Rectangle ButtonBounds(Rectangle view) =>
        new Rectangle(view.Center.X - 120, view.Center.Y + 108, 240, 44);

    public void Dispose() => pixel.Dispose();
}
