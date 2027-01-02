using System;
using System.Collections.Generic;
using GBX.NET;
using GBX.NET.Engines.Game;
using GBX.NET.Engines.GameData;
using Tman.Core.Catalog;
using Tman.Core.Maps.Geometry;

namespace Tman.Core.Maps.Placements
{
    /// <summary>
    /// A block or item placed in a map, with its model, cell, direction, variant and pose.
    /// </summary>
    internal sealed class Placement
    {
        private const int ItemVariantShift = 8;

        private const int ItemVariantMask = 0xFF;

        internal CGameCtnBlock? Block { get; }

        internal CGameCtnAnchoredObject? Item { get; }

        internal Placement(CGameCtnBlock block)
        {
            Block = block;
        }

        internal Placement(CGameCtnAnchoredObject item)
        {
            Item = item;
        }

        public bool IsBlock => Block is not null;

        public string Id => Block is not null ? Block.BlockModel.Id : Item!.ItemModel.Id;

        public uint Flags => Block is not null ? (uint)Block.Flags : (uint)Item!.Flags;

        public int Variant => Block is not null
            ? BlockFlags.CombinedVariant(Block.Flags)
            : (Item!.Flags >> ItemVariantShift) & ItemVariantMask;

        public Int3 Cell => Block?.Coord ?? Int3.Zero;

        public Direction Direction => Block?.Direction ?? Direction.North;

        public bool IsGround => Block?.IsGround ?? false;

        public bool IsFree => Block?.IsFree ?? false;

        internal CGameWaypointSpecialProperty? Property => Block is not null ? Block.WaypointSpecialProperty : Item!.WaypointSpecialProperty;

        public bool IsWaypoint => Property is not null;

        public Waypoint Waypoint => IsBlock
            ? BlockModel?.Waypoint ?? WaypointByTag
            : ItemModel?.Waypoint ?? WaypointByTag;

        public bool IsCheckpoint => IsWaypoint && Waypoint == Waypoint.Checkpoint;

        public bool IsStart => IsWaypoint && Waypoint is Waypoint.Start or Waypoint.StartFinish;

        public bool IsFinish => IsWaypoint && Waypoint is Waypoint.Finish or Waypoint.StartFinish;

        public Block? BlockModel => Block is not null ? Blocks.FromId(Block.BlockModel.Id) : null;

        public Item? ItemModel => Item is not null ? Items.FromId(Item.ItemModel.Id) ?? Custom.FromId(Item.ItemModel.Id) : null;

        public IEnumerable<(int X, int Z)> Cells()
        {
            var (sizeX, sizeZ, footprint) = BlockModel is { } model ? (model.SizeX, model.SizeZ, model.Footprint()) : (1, 1, [(0, 0)]);
            foreach (var cell in footprint)
            {
                var turned = Direction.Turn(cell, (sizeX, sizeZ));
                yield return (Cell.X + turned.X, Cell.Z + turned.Z);
            }
        }

        public Position Pose(Map map)
        {
            if (Item is not null)
            {
                return new Position(Item.AbsolutePositionInMap, Item.YawPitchRoll);
            }
            if (Block!.IsFree)
            {
                return new Position(Block.AbsolutePositionInMap, Block.YawPitchRoll);
            }
            var size = BlockModel is { } model ? (model.SizeX, model.SizeZ) : (1, 1);
            var position = new Position(new Vec3(
                Block.Coord.X * MapConstants.CellSize,
                (Block.Coord.Y - map.GroundRow) * MapConstants.CellHeight,
                Block.Coord.Z * MapConstants.CellSize));
            position.AddPosition(new Position(DirectionOffsetOf(Block.Direction, size), DirectionRotationOf(Block.Direction)));
            return position;
        }

        private Waypoint WaypointByTag => Property is null ? Waypoint.None : Map.WaypointOf(Property.Tag);

        private static Vec3 DirectionOffsetOf(Direction direction, (int X, int Z) size) =>
            direction switch
            {
                Direction.North => Vec3.Zero,
                Direction.East => new(size.Z * MapConstants.CellSize, 0, 0),
                Direction.South => new(size.X * MapConstants.CellSize, 0, size.Z * MapConstants.CellSize),
                Direction.West => new(0, 0, size.X * MapConstants.CellSize),
                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };

        private static Vec3 DirectionRotationOf(Direction direction) =>
            direction switch
            {
                Direction.North => Vec3.Zero,
                Direction.East => new(-MathF.PI / 2, 0, 0),
                Direction.South => new(MathF.PI, 0, 0),
                Direction.West => new(MathF.PI / 2, 0, 0),
                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };
    }
}
