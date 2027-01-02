using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using GBX.NET;
using GBX.NET.Engines.Game;
using GBX.NET.Engines.GameData;
using GBX.NET.Engines.Plug;
using Tman.Paks;

namespace Tman.Generator
{
    /// <summary>
    /// Generated catalog input describing one game block.
    /// </summary>
    internal sealed record BlockRow(string Id, int SizeX, int SizeZ, List<(int X, int Z)>? Cells, int Collections, int? Waypoint, bool Ground, bool Air, int Variants)
    {
        public int Collections { get; set; } = Collections;
        public bool Ground { get; set; } = Ground;
        public bool Air { get; set; } = Air;
        public int Variants { get; set; } = Variants;
    }

    /// <summary>
    /// Generated catalog input describing one game item.
    /// </summary>
    internal sealed record ItemRow(string Id, string Author, string? Path, int Collections, int? Waypoint, int Variants, Vec3 Size, Ident? Ident)
    {
        public int Collections { get; set; } = Collections;
        public int Variants { get; set; } = Variants;
    }

    /// <summary>
    /// Lookup tables derived from the game's block names.
    /// </summary>
    internal sealed record BlockTables(List<(string Name, int Kind, string Twin, bool HalfTurned)> Families, SortedDictionary<string, string> PlainOfPenalty, SortedDictionary<string, string> PlatformFamilyOf, SortedDictionary<(string Block, string Family), string> PlatformTwins);

    /// <summary>
    /// Lookup tables derived from the game's item names.
    /// </summary>
    internal sealed record ItemTables(List<(string Name, int Kind, string Twin, bool HalfTurned)> Families, SortedDictionary<(string Item, string Gate), string> SpecialGates, SortedDictionary<(string Item, string Collection), string> Skinned);

    /// <summary>
    /// Reads the game's pak files and emits the catalog source files.
    /// </summary>
    internal static class CatalogGenerator
    {
        private static readonly string[] VariantExtensions = [".prefab.gbx", ".staticobject.gbx", ".vegettreemodel.gbx"];

        public static void Run(string paksDirectory, string outDirectory, string? projectRoot, string? customSubdirectory)
        {
            using var store = new PakStore(paksDirectory);
            Directory.CreateDirectory(outDirectory);
            var blocks = Blocks(store);
            var blocksPath = Path.Combine(outDirectory, "Blocks.cs");
            var blockIds = blocks.Keys.ToList();
            var blockTables = new BlockTables(
                Families(blocks.ToDictionary(kv => kv.Key, kv => kv.Value.Waypoint, StringComparer.Ordinal), false),
                NamingRules.PlainOfPenalty(blockIds),
                NamingRules.PlatformFamilyOf(blockIds),
                NamingRules.PlatformTwins(blockIds));
            File.WriteAllText(blocksPath, Emitter.Blocks(blocks, blockTables), new UTF8Encoding(false));
            Console.WriteLine($"wrote {blocksPath}: {blocks.Count} blocks");
            var items = Items(store);
            var itemsPath = Path.Combine(outDirectory, "Items.cs");
            var itemWaypoints = items.ToDictionary(kv => kv.Key, kv => kv.Value.Waypoint, StringComparer.Ordinal);
            var itemTables = new ItemTables(Families(itemWaypoints, true), NamingRules.SpecialGates(blockIds, itemWaypoints), new SortedDictionary<(string, string), string>());
            File.WriteAllText(itemsPath, Emitter.Items("Items", items.Values, itemTables), new UTF8Encoding(false));
            Console.WriteLine($"wrote {itemsPath}: {items.Count} items");
            if (projectRoot is not null && customSubdirectory is not null)
            {
                var custom = Custom(projectRoot, customSubdirectory);
                var customPath = Path.Combine(outDirectory, "Custom.cs");
                var customTables = new ItemTables([], new SortedDictionary<(string, string), string>(), NamingRules.Skinned(custom.Select(item => item.Id).ToList(), PakStore.Paks.Select(pak => pak.Name)));
                File.WriteAllText(customPath, Emitter.Items("Custom", custom, customTables), new UTF8Encoding(false));
                Console.WriteLine($"wrote {customPath}: {custom.Count} items");
            }
        }

        private const int BlockWaypointChunkId = 0x0304E026;

        private const int ItemWaypointChunkId = 0x2E00201F;

        private static readonly byte[] WaypointChunkSignature = [0x1F, 0x20, 0x00, 0x2E];

        private const int MaxWaypointChunkVersion = 20;

        private const int MaxWaypointKind = 5;

        public static List<(string Name, int Kind, string Twin, bool HalfTurned)> Families(IReadOnlyDictionary<string, int?> waypoints, bool gates)
        {
            var families = new List<(string Name, int Kind, string Twin, bool HalfTurned)>();
            bool Is(string name, int kind) => waypoints.TryGetValue(name, out var w) && w == kind;
            foreach (var (name, waypoint) in waypoints.OrderBy(kv => kv.Key, StringComparer.Ordinal))
            {
                if (waypoint is null || WaypointKinds.NameTokens.All(k => k.Kind != waypoint))
                {
                    continue;
                }
                var own = WaypointKinds.NameTokens.First(k => k.Kind == waypoint).Name;
                var at = name.IndexOf(own, StringComparison.Ordinal);
                var sideGate = gates ? Regex.Match(name, "^Gate(Start|Checkpoint|Multilap)(Left|Right)([0-9]+)m$") : Match.Empty;
                var finishGate = gates ? Regex.Match(name, "^GateFinish([0-9]+)m$") : Match.Empty;
                foreach (var (kind, token) in WaypointKinds.NameTokens)
                {
                    if (kind == waypoint)
                    {
                        continue;
                    }
                    var twin = at >= 0 ? name[..at] + token + name[(at + own.Length)..] : null;
                    var halfTurned = false;
                    if (twin is null || !Is(twin, kind))
                    {
                        twin = finishGate.Success ? $"Gate{token}Right{finishGate.Groups[1].Value}m" : sideGate.Success && kind == WaypointKinds.Finish ? $"GateFinish{sideGate.Groups[3].Value}m" : null;
                        halfTurned = sideGate.Success && kind == WaypointKinds.Finish && sideGate.Groups[2].Value == "Left";
                    }
                    if (twin is not null && Is(twin, kind))
                    {
                        families.Add((name, kind, twin, halfTurned));
                    }
                }
            }
            return families;
        }

        public static int? CollectionBit(string logical)
        {
            var top = logical.Split('\\')[0];
            for (var i = 0; i < PakStore.Paks.Count; i++)
            {
                if (string.Equals(PakStore.Paks[i].Name, top, StringComparison.OrdinalIgnoreCase))
                {
                    return 1 << i;
                }
            }
            return null;
        }

        public static SortedDictionary<string, BlockRow> Blocks(PakStore store)
        {
            var blocks = new SortedDictionary<string, BlockRow>(StringComparer.Ordinal);
            foreach (var logical in store.Entries)
            {
                var upper = logical.ToUpperInvariant();
                if (!upper.Contains("\\GAMECTNBLOCKINFO\\") || !upper.EndsWith(".GBX"))
                {
                    continue;
                }
                if (CollectionBit(logical) is not { } bit)
                {
                    continue;
                }
                if (store.Open(logical)?.Node is not CGameCtnBlockInfo info)
                {
                    continue;
                }
                var name = !string.IsNullOrEmpty(info.Ident.Id) ? info.Ident.Id : !string.IsNullOrEmpty(info.Name) ? info.Name : logical.Split('\\')[^1].Split('.')[0];
                if (name.Length == 0)
                {
                    continue;
                }
                var ground = Facts(info.VariantBaseGround);
                var air = Facts(info.VariantBaseAir);
                var (size, cells) = ground ?? air ?? ((1, 1), [(0, 0)]);
                var full = cells.Count >= size.Item1 * size.Item2;
                var variants = Has(info.VariantBaseGround) + Has(info.VariantBaseAir) + (info.AdditionalVariantsGround ?? []).Sum(Has) + (info.AdditionalVariantsAir ?? []).Sum(Has);
                int? waypoint = info.Chunks.Any(c => c.Id == BlockWaypointChunkId) ? (int)info.WayPointType : null;
                var row = new BlockRow(name, size.Item1, size.Item2, full ? null : cells, bit, waypoint, ground is not null, air is not null, variants);
                if (blocks.TryGetValue(name, out var existing))
                {
                    existing.Collections |= bit;
                    existing.Variants = Math.Max(existing.Variants, row.Variants);
                    existing.Ground |= row.Ground;
                    existing.Air |= row.Air;
                }
                else
                {
                    blocks.Add(name, row);
                }
            }
            return blocks;
        }

        private static int Has(CGameCtnBlockInfoVariant? variant) =>
            variant is not null && ((variant.BlockUnitModels?.Count ?? 0) > 0 || (variant.Mobils ?? []).Any(list => list is { Count: > 0 })) ? 1 : 0;

        private static ((int, int), List<(int X, int Z)>)? Facts(CGameCtnBlockInfoVariant? variant)
        {
            var units = variant?.BlockUnitModels;
            if (units is null || units.Count == 0)
            {
                return null;
            }
            var sx = units.Max(u => u.RelativeOffset.X + 1);
            var sz = units.Max(u => u.RelativeOffset.Z + 1);
            var cells = units.Select(u => (u.RelativeOffset.X, u.RelativeOffset.Z)).Distinct().OrderBy(c => c.X).ThenBy(c => c.Z).ToList();
            return ((sx, sz), cells);
        }

        public static SortedDictionary<string, ItemRow> Items(PakStore store)
        {
            var items = new SortedDictionary<string, ItemRow>(StringComparer.Ordinal);
            foreach (var logical in store.Entries)
            {
                var upper = logical.ToUpperInvariant();
                if (!upper.Contains("\\ITEMS\\") || !upper.EndsWith(".ITEM.GBX"))
                {
                    continue;
                }
                if (CollectionBit(logical) is not { } bit)
                {
                    continue;
                }
                var name = logical.Split('\\')[^1];
                name = name.EndsWith(".Item.Gbx") ? name[..^9] : name.EndsWith(".item.gbx") ? name[..^9] : name;
                var gbx = store.Open(logical);
                var externals = (gbx?.RefTable?.Files ?? []).Select(f => f.FilePath).Where(p => VariantExtensions.Any(p.ToLowerInvariant().EndsWith)).ToList();
                var waypoint = ItemWaypoint(store, logical, gbx);
                var size = new Vec3(0, 0, 0);
                if (externals.Count > 0)
                {
                    var picked = externals[0];
                    if (picked.EndsWith(".vegettreemodel.gbx", StringComparison.OrdinalIgnoreCase))
                    {
                        size = VegetationSizes.Sizes.GetValueOrDefault(name);
                    }
                    else
                    {
                        size = SizeWalk.Measure(store, PakStore.Logical(logical, gbx!.RefTable!.AncestorLevel, picked)) ?? size;
                    }
                }
                var row = new ItemRow(name, "Nadeo", null, bit, waypoint, externals.Count, size, null);
                if (items.TryGetValue(name, out var existing))
                {
                    existing.Collections |= bit;
                    existing.Variants = Math.Max(existing.Variants, row.Variants);
                }
                else
                {
                    items.Add(name, row);
                }
            }
            return items;
        }

        private static int? ItemWaypoint(PakStore store, string logical, Gbx? gbx)
        {
            if (gbx?.Node is CGameItemModel item)
            {
                return item.Chunks.Any(c => c.Id == ItemWaypointChunkId) ? (int)item.WaypointType : null;
            }
            return FindWaypoint(store.ReadDecompressed(logical));
        }

        public static int? FindWaypoint(byte[]? bytes)
        {
            if (bytes is null)
            {
                return null;
            }
            var position = bytes.AsSpan().IndexOf(WaypointChunkSignature);
            if (position < 0 || position + 12 > bytes.Length)
            {
                return null;
            }
            var version = BitConverter.ToUInt32(bytes, position + 4);
            var type = BitConverter.ToUInt32(bytes, position + 8);
            return version <= MaxWaypointChunkVersion && type <= MaxWaypointKind ? (int)type : null;
        }

        public static List<ItemRow> Custom(string projectRoot, string subdirectory)
        {
            var root = Path.GetFullPath(projectRoot);
            var files = Directory.Exists(Path.Combine(root, subdirectory))
                ? Directory.EnumerateFiles(Path.Combine(root, subdirectory), "*.Item.Gbx", SearchOption.AllDirectories).Where(f => f.EndsWith(".Item.Gbx", StringComparison.Ordinal)).ToList()
                : [];
            files.Sort((a, b) => ComparePaths(Path.GetRelativePath(root, a), Path.GetRelativePath(root, b)));
            var rows = new List<ItemRow>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var path in files)
            {
                var file = Path.GetFileName(path);
                if (!seen.Add(file))
                {
                    continue;
                }
                var relative = Path.GetRelativePath(root, path).Replace('\\', '/');
                int? waypoint = null;
                var size = new Vec3(0, 0, 0);
                var header = Gbx.ParseHeaderNode<CGameItemModel>(path).Ident;
                CGameItemModel? item = null;
                // Older custom editor items can fail to parse; fall back to scanning the raw chunk bytes.
                try
                {
                    item = Gbx.ParseNode<CGameItemModel>(path);
                }
                catch (Exception)
                {
                }
                if (item is not null)
                {
                    waypoint = item.Chunks.Any(c => c.Id == ItemWaypointChunkId) ? (int)item.WaypointType : null;
                    size = CustomSize(item);
                }
                else
                {
                    waypoint = FindWaypoint(File.ReadAllBytes(path));
                }
                rows.Add(new ItemRow(file, header.Author, relative, 31, waypoint, 1, size, header));
            }
            return rows;
        }

        private static int ComparePaths(string a, string b)
        {
            var pa = a.Split(Path.DirectorySeparatorChar);
            var pb = b.Split(Path.DirectorySeparatorChar);
            for (var i = 0; i < Math.Min(pa.Length, pb.Length); i++)
            {
                var c = string.CompareOrdinal(pa[i], pb[i]);
                if (c != 0)
                {
                    return c;
                }
            }
            return pa.Length.CompareTo(pb.Length);
        }

        private static Vec3 CustomSize(CGameItemModel item)
        {
            var bounds = new Bounds();
            if (item.EntityModelEdition is CGameCommonItemEntityModelEdition edition && edition.MeshCrystal is { } crystal)
            {
                foreach (var layer in crystal.Layers)
                {
                    var positions = layer switch
                    {
                        CPlugCrystal.GeometryLayer g => g.Crystal?.Positions,
                        CPlugCrystal.TriggerLayer t => t.Crystal?.Positions,
                        _ => null,
                    };
                    foreach (var p in positions ?? [])
                    {
                        bounds.Point(p);
                    }
                }
            }
            else if (item.EntityModel is CGameCommonItemEntityModel entity)
            {
                foreach (var visual in entity.StaticObject?.Mesh?.Visuals ?? [])
                {
                    var b = visual.BoundingBox;
                    bounds.Box(new Vec3(b.X - b.X2, b.Y - b.Y2, b.Z - b.Z2), new Vec3(b.X + b.X2, b.Y + b.Y2, b.Z + b.Z2));
                }
                foreach (var surface in new[] { entity.StaticObject?.Shape, entity.TriggerShape as CPlugSurface })
                {
                    if (surface?.Surf is CPlugSurface.Mesh mesh)
                    {
                        foreach (var vertex in mesh.Vertices ?? [])
                        {
                            bounds.Point(vertex);
                        }
                    }
                }
            }
            return bounds.Size ?? Vec3.Zero;
        }
    }
}
