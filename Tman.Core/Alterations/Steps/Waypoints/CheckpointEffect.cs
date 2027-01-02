using GBX.NET;
using Tman.Core.Catalog;

namespace Tman.Core.Alterations.Steps.Waypoints
{
    /// <summary>
    /// Step that places an effect gate at every checkpoint.
    /// </summary>
    internal sealed class CheckpointEffect(Block gate, Vec3 offset) : WaypointEffect(gate, offset)
    {
        protected override Waypoint Waypoint => Waypoint.Checkpoint;
    }
}
