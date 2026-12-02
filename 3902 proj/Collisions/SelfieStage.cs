using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Collisions
{
    internal readonly record struct SelfieMarks(Point PlayerFeet, Point ClickFeet, Point ClickStart);

    // Finds a clear, supported stretch for the visual actors without moving any game object.
    internal sealed class SelfieStage
    {
        private const int ClickSpacing = 65;
        private const int PreferredRunDistance = 224;
        private const int MinimumRunDistance = 56;
        private const int MinimumSelfieRunDistance = 32;
        private const int RunDistanceStep = 24;
        private readonly List<Rectangle> solid = new();
        private readonly List<Rectangle> obstacles = new();
        private readonly Rectangle viewport;

        public SelfieStage(IReadOnlyList<IBlock> blocks, Rectangle viewport)
        {
            this.viewport = viewport;
            foreach (IBlock block in blocks)
            {
                if (BlockCollisionOperations.TryGetBounds(block, out Rectangle bounds)) obstacles.Add(bounds);
                if (!block.IsSolid) continue;

                solid.Add(block.Bounds);
            }
            solid.Sort((first, second) => first.Left.CompareTo(second.Left));
        }

        public bool TryFindForSelfie(Point feet, Rectangle playerSpace, Rectangle clickSpace, out SelfieMarks marks)
        {
            marks = default;
            if (!IsClear(At(playerSpace, feet)) ||
                !solid.Exists(block => block.Top == feet.Y && block.Left <= feet.X && feet.X < block.Right))
                return false;

            int preferredSide = feet.X < viewport.Center.X ? 1 : -1;
            return TryRunway(feet, clickSpace, preferredSide, out marks, ClickSpacing, MinimumSelfieRunDistance);
        }

        // Delivery must stay beside the player, rather than moving the player to a different platform.
        public bool TryFindAt(Point feet, Rectangle playerSpace, Rectangle helperSpace, out SelfieMarks marks)
        {
            marks = default;
            if (!IsClearAndSupported(At(playerSpace, feet))) return false;
            int preferredSide = feet.X < viewport.Center.X ? 1 : -1;
            int spacing = (playerSpace.Width + helperSpace.Width + 1) / 2 + 4;
            return TryRunway(feet, helperSpace, preferredSide, out marks, spacing);
        }

        private bool TryRunway(Point feet, Rectangle space, int preferredSide, out SelfieMarks marks,
            int spacing, int minimumDistance = MinimumRunDistance)
        {
            for (int distance = PreferredRunDistance; distance >= minimumDistance; distance -= RunDistanceStep)
            {
                if (TryWalkway(feet, space, preferredSide, distance, spacing, out marks)
                    || TryWalkway(feet, space, -preferredSide, distance, spacing, out marks)) return true;
            }
            marks = default;
            return false;
        }

        private bool TryWalkway(Point feet, Rectangle clickSpace, int side, int distance, int spacing, out SelfieMarks marks)
        {
            Point clickFeet = new Point(feet.X + side * spacing, feet.Y);
            Point clickStart = new Point(clickFeet.X + side * distance, feet.Y);
            marks = new SelfieMarks(feet, clickFeet, clickStart);
            Rectangle walkway = Rectangle.Union(At(clickSpace, clickFeet), At(clickSpace, clickStart));
            return IsClearAndSupported(walkway);
        }

        private bool IsClearAndSupported(Rectangle area)
        {
            if (!IsClear(area)) return false;

            int supportedTo = area.Left;
            foreach (Rectangle block in solid)
            {
                if (block.Top != area.Bottom || block.Left > supportedTo) continue;
                supportedTo = Math.Max(supportedTo, block.Right);
                if (supportedTo >= area.Right) return true;
            }
            return false;
        }

        private bool IsClear(Rectangle area) => viewport.Contains(area) && !obstacles.Exists(area.Intersects);

        private static Rectangle At(Rectangle area, Point feet)
        {
            area.Offset(feet);
            return area;
        }
    }
}
