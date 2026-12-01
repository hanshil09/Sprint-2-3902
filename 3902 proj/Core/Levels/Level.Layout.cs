using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ArmadilloGame.Collisions;
using ArmadilloGame.Entities;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Core;

internal partial class Level
{
    public IEnumerable<Rectangle> DoorBounds => doors.Select(door => door.Bounds);
    public IEnumerable<Vector2> CampPositions => data.Objects
        .Where(placement => placement.Kind == ObjectKind.Camp)
        .Select(placement => CellPosition(placement.Column, placement.Row));

    private void PlacePlayerStart()
    {
        ISprite playerSprite = PlayerSpriteFactory.Instance.CreateStandingRobotSprite(Direction.Right);
        Vector2 requested = CellPosition(data.PlayerColumn, data.PlayerRow);
        requested.Y += TileSize - playerSprite.Height;
        PlayerStart = LevelSpawnSearch.Find(requested,
            playerSprite.Width, playerSprite.Height, WorldBounds, SolidBlockBounds());
        playerSpawnBounds = new Rectangle((int)PlayerStart.X, (int)PlayerStart.Y, playerSprite.Width, playerSprite.Height);
    }

    private Vector2 CellPosition(int column, int row)
    {
        return new Vector2(column * TileSize, ScreenHeight - (data.Rows - row) * TileSize);
    }

    private List<Rectangle> SolidBlockBounds()
    {
        return blocks.FindAll(block => block.IsSolid).ConvertAll(block => block.Bounds);
    }
}
