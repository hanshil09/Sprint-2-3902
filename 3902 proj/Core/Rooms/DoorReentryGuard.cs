using Microsoft.Xna.Framework;
using ArmadilloGame.Entities;

namespace ArmadilloGame.Core
{
    internal sealed class DoorReentryGuard
    {
        private Door arrivalDoor;
        private Rectangle clearRegion;

        public void Arm(Door door, Rectangle playerBounds)
        {
            arrivalDoor = door;
            if (door == null)
            {
                clearRegion = Rectangle.Empty;
                return;
            }

            int horizontalBuffer = playerBounds.Width;
            int verticalBuffer = playerBounds.Height / 2;
            clearRegion = new Rectangle(
                door.Bounds.Left - horizontalBuffer,
                door.Bounds.Top - verticalBuffer,
                door.Bounds.Width + horizontalBuffer * 2,
                door.Bounds.Height + verticalBuffer * 2);
        }

        public bool ShouldSuppress(Door touchedDoor, Rectangle playerBounds)
        {
            if (arrivalDoor == null)
            {
                return false;
            }

            if (!clearRegion.Intersects(playerBounds))
            {
                Reset();
                return false;
            }

            return ReferenceEquals(touchedDoor, arrivalDoor);
        }

        public void Reset()
        {
            arrivalDoor = null;
            clearRegion = Rectangle.Empty;
        }
    }
}
