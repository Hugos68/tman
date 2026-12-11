using System;
using System.Collections.Generic;
using System.Linq;
using GBX.NET.Engines.Game;
using GBX.NET.Engines.Plug;
using Tman.Core.Catalog;
using Tman.Paks;

namespace Tman.Core.Surfaces.Building
{
    internal sealed class MaterialDressing(IPakStore paks, GameMaterials materials, Collections collection, IReadOnlyList<string> modifierFolders)
    {
        private const string TerrainModifierExtension = ".TerrainModifier.Gbx";

        private const string EnvironmentSkinFolder = @"Media\Modifier\StadiumOnTerrain";

        private const string InWorld = "InWorld";

        private const string Special = "Special";

        private const string Placeholder = "Turbo";

        private const string Decal = "Decal";

        private const string Paint = "Paint";

        private const string Collision = "Collision";

        private readonly Dictionary<string, string> dressed = new(StringComparer.OrdinalIgnoreCase);

        public static MaterialDressing For(IPakStore paks, GameMaterials materials, Collections collection, string infoPath, CGameCtnBlockInfo info, int ancestor) =>
            For(paks, materials, collection, infoPath, ancestor, info.MaterialModifierFile?.FilePath, info.MaterialModifier2File?.FilePath);

        public static MaterialDressing For(IPakStore paks, GameMaterials materials, Collections collection, string ownerPath, int ancestor, params string?[] modifiers)
        {
            var folders = modifiers
                .Where(modifier => modifier is not null)
                .Select(modifier => modifier!.Replace(" ", ""))
                .Where(modifier => modifier.EndsWith(TerrainModifierExtension, StringComparison.OrdinalIgnoreCase))
                .Select(modifier => PakStore.Logical(ownerPath, ancestor, modifier)[..^TerrainModifierExtension.Length])
                .ToList();
            return new MaterialDressing(paks, materials, collection, folders);
        }

        public MaterialDressing With(MaterialDressing owner) => new(paks, materials, collection, [.. modifierFolders, .. owner.Folders]);

        private IReadOnlyList<string> Folders => modifierFolders;

        public string Dress(string link)
        {
            if (!dressed.TryGetValue(link, out var result))
            {
                result = Resolve(link);
                dressed[link] = result;
            }
            return result;
        }

        public string? OverlayTwin(string plain, bool preferPlatform = false)
        {
            var name = PakPath.Name(plain);
            var painted = name.StartsWith(Decal, StringComparison.Ordinal) ? Decal + Paint + name[Decal.Length..] : Paint + name;
            var platform = name.StartsWith(Decal + "Platform", StringComparison.Ordinal)
                ? name
                : name.StartsWith(Decal, StringComparison.Ordinal) ? Decal + "Platform" + name[Decal.Length..] : "Platform" + name;
            var folder = PakPath.Folder(plain);
            var candidates = preferPlatform
                ? new[] { PakPath.Join(folder, platform), PakPath.Join(folder, painted), plain }
                : new[] { PakPath.Join(folder, painted), plain };
            return candidates.FirstOrDefault(materials.Exists);
        }

        public CPlugSurface.GameplayId StripGameplay(string collisionLink)
        {
            foreach (var folder in modifierFolders)
            {
                if (paks.Open(PakPath.Join(folder, Collision) + GameMaterials.Extension)?.Node is CPlugMaterial material)
                {
                    return material.GameplayId;
                }
            }
            return GameMaterials.GameplayOfCollision(collisionLink);
        }

        private string Resolve(string link)
        {
            var name = PakPath.Name(link);
            if (collection != Collections.Stadium)
            {
                foreach (var candidate in new[] { name, name + InWorld })
                {
                    var skinned = PakPath.Join(PakPath.Join(collection.ToString(), EnvironmentSkinFolder), candidate);
                    if (materials.Exists(skinned))
                    {
                        return skinned;
                    }
                }
            }
            var unbranded = name.Replace(Placeholder, "", StringComparison.Ordinal);
            var plain = unbranded.Replace(Special, "", StringComparison.Ordinal);
            foreach (var folder in modifierFolders)
            {
                foreach (var candidate in new[] { name, unbranded, plain })
                {
                    var modified = PakPath.Join(folder, candidate);
                    if (candidate.Length > 0 && materials.Exists(modified))
                    {
                        return modified;
                    }
                }
            }
            return link;
        }
    }
}
