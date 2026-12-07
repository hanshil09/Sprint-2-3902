using System;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Core;

namespace ArmadilloGame.States;

internal sealed partial class MenuState
{
    public void Draw(SpriteBatch batch)
    {
        graphics.Clear(background);
        batch.Begin(samplerState: SamplerState.PointClamp);
        GameState screen = state();
        if (screen == GameState.GameOver)
        {
            overlay.DrawGameOver(batch, graphics.Viewport, (int)Math.Ceiling(respawnSecondsRemaining));
        }
        else if (screen == GameState.StartMenu && outfitMenu != null)
        {
            outfitMenu.Draw(batch, graphics.Viewport);
            overlay.DrawGameplayHelp(batch, player(), "Explore rooms, collect keys, and reach the final beacon.");
        }
        else
        {
            overlay.DrawMenu(batch, graphics.Viewport, screen, player());
        }
        batch.End();
    }
}
