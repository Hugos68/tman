using System;
using System.Collections.Generic;
using GBX.NET;
using Tman.Core.Alterations.Steps.Waypoints;
using Tman.Core.Catalog;
using Tman.Core.Maps;
using Tman.Core.Maps.Geometry;
using Tman.Core.Maps.Placements;

namespace Tman.Core.Alterations.Finishes
{
    /// <summary>
    /// Alteration that puts a finish in the start and turns the old finishes into linked checkpoints.
    /// </summary>
    internal sealed class StraightToTheFinishAndBack : StandardAlteration
    {
        private const int PillarVariant = 1;

        private const int InPillarVariant = 2;

        private static readonly Vec3 Down = new(0, -MapConstants.CellHeight, 0);

        private static readonly Vec3 Up = new(0, MapConstants.CellHeight, 0);

        private static readonly Vec3 West = new(-MapConstants.CellSize, 0, 0);

        private static readonly Vec3 East = new(MapConstants.CellSize, 0, 0);

        protected override string DisplayName => "Straight to the Finish and Back";

        protected override IEnumerable<Alteration> Steps =>
        [
            new CheckpointsCleaned()
        ];

        protected override void Run(Map map, AlterationContext context)
        {
            var finishes = map.Waypoints(Waypoint.Finish);
            var segments = new HashSet<SegmentKey>();
            foreach (var finish in finishes)
            {
                if (finish.BlockModel == Blocks.GateExpandableFinish)
                {
                    segments.Add(SegmentKey.Of(map, finish, Vec3.Zero));
                }
            }
            foreach (var finish in finishes)
            {
                if (finish.BlockModel == Blocks.GateExpandableFinish)
                {
                    ReplaceSegment(map, context, finish, segments);
                }
                else if (finish.BlockModel == Blocks.GateFinish)
                {
                    ReplaceRing(map, context, finish);
                }
                else
                {
                    map.Replace(finish, Waypoint.Checkpoint);
                }
            }
            foreach (var start in map.Waypoints(Waypoint.Start))
            {
                map.PlaceLike(start, Waypoint.Finish);
            }
            map.Link(map.Waypoints(Waypoint.Checkpoint));
        }

        private static void ReplaceRing(Map map, AlterationContext context, Placement ring)
        {
            var variant = ring.IsGround ? 0 : PillarVariantOf(ring);
            var item = variant switch
            {
                PillarVariant => Custom.CheckpointRingPillar,
                InPillarVariant => Custom.CheckpointRingInPillar,
                _ => Custom.CheckpointRing
            };
            Place(map, context, ring, item);
            map.Remove(ring);
        }

        private static void ReplaceSegment(Map map, AlterationContext context, Placement segment, HashSet<SegmentKey> segments)
        {
            var variant = PillarVariantOf(segment);
            Place(map, context, segment, Custom.CheckpointExpandable);
            if (!segments.Contains(SegmentKey.Of(map, segment, Down)))
            {
                var bottom = segment.IsGround
                    ? Custom.CheckpointExpandableFoot
                    : variant == PillarVariant ? Custom.CheckpointExpandableBottom : Custom.CheckpointExpandableBottomInPillar;
                Place(map, context, segment, bottom);
            }
            if (!segments.Contains(SegmentKey.Of(map, segment, Up)))
            {
                var topInPillar = segment.IsGround ? PillarVariant : InPillarVariant;
                Place(map, context, segment, variant == topInPillar ? Custom.CheckpointExpandableTopInPillar : Custom.CheckpointExpandableTop);
            }
            if (!segments.Contains(SegmentKey.Of(map, segment, West)))
            {
                Place(map, context, segment, Custom.CheckpointExpandableRight);
            }
            if (!segments.Contains(SegmentKey.Of(map, segment, East)))
            {
                Place(map, context, segment, Custom.CheckpointExpandableLeft);
            }
            map.Remove(segment);
        }

        private static int PillarVariantOf(Placement placement) => placement.Variant / BlockFlags.VariantsPerAdditionalVariant;

        private static void Place(Map map, AlterationContext context, Placement segment, Item item)
        {
            var skinned = item.For(map.Collection);
            context.Embed(map, skinned);
            map.PlaceRelative(segment, skinned);
        }

        /// <summary>
        /// Geometric identity of an expandable finish segment, rounded to absorb pose drift.
        /// </summary>
        private readonly record struct SegmentKey(Vec3 Origin, Vec3 Across, Vec3 Along)
        {
            public static SegmentKey Of(Map map, Placement segment, Vec3 offset)
            {
                var pose = segment.Pose(map);
                pose.Move(offset);
                var position = pose.Coords;
                pose.Move(new Vec3(1, 0, 0));
                var across = pose.Coords - position;
                pose.Move(new Vec3(-1, 1, 0));
                var along = pose.Coords - position;
                return new SegmentKey(Round(position, 1), Round(across, 2), Round(along, 2));
            }

            private static Vec3 Round(Vec3 vector, int decimals) => new(
                (float)Math.Round(vector.X, decimals),
                (float)Math.Round(vector.Y, decimals),
                (float)Math.Round(vector.Z, decimals));
        }
    }
}
