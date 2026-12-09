using System;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Controllers
{
    // Reports the left mouse button as a fire phase (press / hold / release) each frame so weapons
    // can charge, autofire, or fire once.
    internal sealed class MouseController : IController
    {
        private readonly Action<FirePhase> onFire;
        private readonly Func<MouseState> getMouseState;
        private MouseState previousState;

        public MouseController(Action<FirePhase> onFire, Func<MouseState> getMouseState = null)
        {
            ArgumentNullException.ThrowIfNull(onFire);

            this.onFire = onFire;
            this.getMouseState = getMouseState ?? Mouse.GetState;
            previousState = this.getMouseState();
        }

        public void Update()
        {
            MouseState currentState = getMouseState();

            onFire(ResolveFirePhase(currentState.LeftButton, previousState.LeftButton));

            previousState = currentState;
        }

        private static FirePhase ResolveFirePhase(ButtonState current, ButtonState previous)
        {
            bool down = current == ButtonState.Pressed;
            bool wasDown = previous == ButtonState.Pressed;
            if (down && !wasDown)
            {
                return FirePhase.Pressed;
            }
            if (down)
            {
                return FirePhase.Held;
            }
            if (wasDown)
            {
                return FirePhase.Released;
            }
            return FirePhase.Up;
        }
    }
}
