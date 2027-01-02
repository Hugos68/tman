using GBX.NET.Engines.Plug;

namespace Tman.Core.Surfaces.Building
{
    // GBX.NET 2.5.3 cannot deep clone mesh collision shapes. These clones leave out the members that the
    // caller replaces anyway, then give them back to the source. Safe under the build lock in CachedSurfaceBlocks.
    // A node stored in another file is left alone: only its reference gets cloned, and clearing it would lose it.
    /// <summary>
    /// Clones a GBX.NET node while omitting members the caller replaces, working around deep-clone limits.
    /// </summary>
    internal static class ReplacedMemberClone
    {
        public static CPlugPrefab CloneWithoutEntities(this CPlugPrefab prefab)
        {
            var ents = prefab.Ents;
            try
            {
                prefab.Ents = [];
                return (CPlugPrefab)prefab.DeepClone();
            }
            finally
            {
                prefab.Ents = ents;
            }
        }

        public static CPlugDynaObjectModel CloneWithoutGeometry(this CPlugDynaObjectModel dyna)
        {
            var mesh = dyna.References.Mesh.Descriptor is null ? dyna.Mesh : null;
            var dynaShape = dyna.References.DynaShape.Descriptor is null ? dyna.DynaShape : null;
            var staticShape = dyna.References.StaticShape.Descriptor is null ? dyna.StaticShape : null;
            try
            {
                if (mesh is not null) dyna.Mesh = null;
                if (dynaShape is not null) dyna.DynaShape = null;
                if (staticShape is not null) dyna.StaticShape = null;
                return (CPlugDynaObjectModel)dyna.DeepClone();
            }
            finally
            {
                if (mesh is not null) dyna.Mesh = mesh;
                if (dynaShape is not null) dyna.DynaShape = dynaShape;
                if (staticShape is not null) dyna.StaticShape = staticShape;
            }
        }

        public static NPlugTrigger_SSpecial CloneWithoutShape(this NPlugTrigger_SSpecial trigger)
        {
            var shape = trigger.References.TriggerShape.Descriptor is null ? trigger.TriggerShape : null;
            try
            {
                if (shape is not null) trigger.TriggerShape = null;
                return (NPlugTrigger_SSpecial)trigger.DeepClone();
            }
            finally
            {
                if (shape is not null) trigger.TriggerShape = shape;
            }
        }
    }
}
