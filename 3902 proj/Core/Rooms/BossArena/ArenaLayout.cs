using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;

namespace ArmadilloGame.Core;

internal static class ArenaLayout
{
    public const string RoomName = "Burning Canyon";
    public static IReadOnlyList<AppearingPlatform> Create(string name)
    {
        if (!string.Equals(name, RoomName, StringComparison.Ordinal))
        {
            return Array.Empty<AppearingPlatform>();
        }
        return new AppearingPlatform[]
        {
            new AppearingPlatform(new Vector2(352, 204), 192),
            new AppearingPlatform(new Vector2(544, 92), 192),
            new AppearingPlatform(new Vector2(352, -20), 192),
            new AppearingPlatform(new Vector2(544, -132), 192),
            new AppearingPlatform(new Vector2(352, -244), 192),
            new AppearingPlatform(new Vector2(544, -356), 256)
        };
    }
}
