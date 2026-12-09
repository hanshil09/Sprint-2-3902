using System;
using ArmadilloGame.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ArmadilloGame.UI;

// Owns outfit-menu layout and input; it never changes the live player's position or state.
internal sealed partial class OutfitMenu
{
    private readonly SpriteFont font;
    private readonly ControlsOverlay overlay;
    private readonly Action start;
    private readonly OutfitSelection selection;
    private KeyboardState previousKeyboard;
    private MouseState previousMouse;
    private Rectangle panel;
    private Rectangle startButton;
    private readonly Rectangle[] arrows = new Rectangle[2];

    public OutfitMenu(SpriteFont font, OutfitSelection selection, ControlsOverlay overlay, Action start)
    {
        this.font = font;
        this.selection = selection;
        this.overlay = overlay;
        this.start = start;
    }

    public void Open()
    {
        previousKeyboard = Keyboard.GetState();
        previousMouse = Mouse.GetState();
    }

    private void Layout(Viewport viewport)
    {
        panel = new Rectangle((viewport.Width - 840) / 2, (viewport.Height - 510) / 2, 840, 510);
        startButton = new Rectangle(panel.Left + 440, panel.Top + 350, 300, 62);
        for (int i = 0; i < arrows.Length; i++)
        {
            arrows[i] = new Rectangle(panel.Left + 440 + i % 2 * 250, panel.Top + 200, 50, 50);
        }
    }

    public void Update(Viewport viewport) => Update(viewport, Keyboard.GetState(), Mouse.GetState());

    private void Update(Viewport viewport, KeyboardState keys, MouseState mouse)
    {
        Layout(viewport);
        if (Pressed(keys, Keys.Left))
        {
            selection.Change(-1);
        }
        if (Pressed(keys, Keys.Right))
        {
            selection.Change(1);
        }
        if (mouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released)
        {
            for (int i = 0; i < arrows.Length; i++)
            {
                if (arrows[i].Contains(mouse.Position))
                {
                    selection.Change(i * 2 - 1);
                }
            }
            if (startButton.Contains(mouse.Position))
            {
                start();
            }
        }
        previousKeyboard = keys;
        previousMouse = mouse;
    }

    private bool Pressed(KeyboardState keys, Keys key) => keys.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);

}
