using System;

namespace ArmadilloGame.Entities;

// Input and recharge rules are independent of rendering and keyboard hardware.
internal sealed class AirBoost
{
    private const double DurationSeconds = 0.45;
    public const float LiftSpeed = 280f;
    private double remaining;
    private bool wasPressed;
    public bool IsReady { get; private set; } = true;
    public bool IsActive => remaining > 0;

    public bool Update(double seconds, bool grounded, bool pressed)
    {
        remaining = Math.Max(0, remaining - seconds);
        if (grounded)
        {
            IsReady = true;
            remaining = 0;
        }
        else if (pressed && !wasPressed && IsReady)
        {
            IsReady = false;
            remaining = DurationSeconds;
        }
        wasPressed = pressed;
        return IsActive;
    }
}
