using System;
using GBX.NET;

namespace Tman.Generator
{
    /// <summary>
    /// Accumulates vertices to compute an item's axis-aligned bounding box size.
    /// </summary>
    internal sealed class Bounds
    {
        private float lx, ly, lz, hx, hy, hz;
        private bool any;

        public Bounds()
        {
            lx = ly = lz = float.PositiveInfinity;
            hx = hy = hz = float.NegativeInfinity;
        }

        public void Point(Vec3 p)
        {
            lx = MathF.Min(lx, p.X); ly = MathF.Min(ly, p.Y); lz = MathF.Min(lz, p.Z);
            hx = MathF.Max(hx, p.X); hy = MathF.Max(hy, p.Y); hz = MathF.Max(hz, p.Z);
            any = true;
        }

        public void Box(Vec3 min, Vec3 max)
        {
            Point(min);
            Point(max);
        }

        public Vec3? Size => any ? new Vec3(hx - lx, hy - ly, hz - lz) : null;
    }
}
