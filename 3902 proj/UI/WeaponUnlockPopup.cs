using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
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

    private readonly ContentManager animationContent;
    private Texture2D[] animationFrames = Array.Empty<Texture2D>();

    private const float AnimationFrameDuration = 1f / 15f;
    public bool IsOpen { get; private set; }

    public WeaponUnlockPopup(GraphicsDevice device, SpriteFont font, ContentManager content)
    {
        animationContent = new ContentManager(content.ServiceProvider, content.RootDirectory);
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
            else
            {
                ClearAnimation();
            }
        }
        previousKeys = keys;
        previousMouse = mouse;
    }

    public void Reset()
    {
        pending.Clear();
        IsOpen = false;
        ClearAnimation();
    }

    private Rectangle ButtonBounds(Rectangle view)
    {
        Rectangle panel = PanelBounds(view);
        return new Rectangle(panel.Center.X - 75, panel.Y + 320, 150, 34);
    }

    public void Dispose()
    {
        animationContent.Dispose();
        pixel.Dispose();
    }
}
