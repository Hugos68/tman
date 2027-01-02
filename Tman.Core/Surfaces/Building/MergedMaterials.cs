using System.Collections.Generic;
using GBX.NET.Engines.Plug;

namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// Deduplicates and merges material lists from merged prefab parts.
    /// </summary>
    internal sealed class MergedMaterials
    {
        private const int UserInstanceVersion = 11;

        private const int UserInstanceTilingVersion = 5;

        private const float TextureSizeInMeters = 1;

        private const string TintConstant = "TargetColor";

        private const string RealConstant = "Real";

        private const int TintChannels = 3;

        private readonly List<CPlugSolid2Model.Material> materials = [];

        private readonly Dictionary<(string Link, CPlugSurface.MaterialId Physics, CPlugSurface.GameplayId Gameplay, ModelerLook? Look), int> indices = [];

        public int IndexOf(string link, CPlugSurface.MaterialId physics, CPlugSurface.GameplayId gameplay) => IndexOf(link, physics, gameplay, null);

        public int IndexOf(string link, CPlugSurface.MaterialId physics, CPlugSurface.GameplayId gameplay, ModelerLook? look)
        {
            var key = (link, physics, gameplay, look);
            if (!indices.TryGetValue(key, out var index))
            {
                index = materials.Count;
                materials.Add(UserMaterial(link, physics, gameplay, look));
                indices[key] = index;
            }
            return index;
        }

        public CPlugSolid2Model.Material[] ToArray() => [.. materials];

        private static CPlugSolid2Model.Material UserMaterial(string link, CPlugSurface.MaterialId physics, CPlugSurface.GameplayId gameplay, ModelerLook? look)
        {
            var instance = new CPlugMaterialUserInst();
            instance.CreateChunk<CPlugMaterialUserInst.Chunk090FD000>().Version = UserInstanceVersion;
            instance.CreateChunk<CPlugMaterialUserInst.Chunk090FD001>().Version = UserInstanceTilingVersion;
            instance.CreateChunk<CPlugMaterialUserInst.Chunk090FD002>();
            instance.IsUsingGameMaterial = true;
            instance.Name = "";
            instance.Model = "";
            instance.BaseTexture = "";
            instance.Link = link;
            instance.SurfacePhysicId = physics;
            instance.SurfaceGameplayId = gameplay;
            if (look is null)
            {
                instance.TextureSizeInMeters = TextureSizeInMeters;
                instance.Csts = [];
                instance.CstValues = [];
            }
            else
            {
                instance.TextureSizeInMeters = look.TextureSizeInMeters;
                instance.TilingU = look.Tiling;
                instance.TilingV = look.Tiling;
                instance.Csts = [new CPlugMaterialUserInst.Cst { Name = TintConstant, Type = RealConstant, ValueCount = TintChannels }];
                instance.CstValues = look.Color;
            }
            instance.UvAnims = [];
            instance.UserTextures = [];
            instance.HidingGroup = "";
            return new CPlugSolid2Model.Material { MaterialName = "", MaterialUserInst = instance };
        }
    }
}
