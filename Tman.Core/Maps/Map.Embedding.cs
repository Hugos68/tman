using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using GBX.NET;
using Tman.Core.Catalog;
using Tman.Core.Surfaces;

namespace Tman.Core.Maps
{
    /// <summary>
    /// Embeds custom items and surface blocks into the map's embedded file archive.
    /// </summary>
    public sealed partial class Map
    {
        private const string EmbeddedItemsRoot = "Items/";

        internal void Embed(string name, Stream content) => WriteZipEntry(name, content.CopyTo);

        internal void Embed(string name, byte[] content) => WriteZipEntry(name, stream => stream.Write(content));

        internal void PlaceEmbedded(Ident ident, byte[] item)
        {
            Embed(ident.Id, item);
            Challenge.PlaceAnchoredObject(ident, Vec3.Zero, Vec3.Zero, Vec3.Zero);
        }

        internal byte[]? EmbeddedItem(string id)
        {
            if (Challenge.EmbeddedZipData is not { Length: > 0 })
            {
                return null;
            }
            using var zip = Challenge.OpenReadEmbeddedZipData();
            if (zip.GetEntry(EmbeddedItemsRoot + id.Replace('\\', '/')) is not { } entry)
            {
                return null;
            }
            using var content = entry.Open();
            using var bytes = new MemoryStream();
            content.CopyTo(bytes);
            return bytes.ToArray();
        }

        internal IReadOnlyList<string> EmbeddedFiles
        {
            get
            {
                using var zip = Challenge.OpenReadEmbeddedZipData();
                return [.. zip.Entries.Select(entry => entry.FullName)];
            }
        }

        internal void EmbedSurfaceBlock(SurfaceBlockFile file, byte[] bytes) => WriteZipEntry(file.EmbeddedEntry, stream => stream.Write(bytes));

        private void WriteZipEntry(string name, Action<Stream> write)
        {
            Challenge.UpdateEmbeddedZipData(zip =>
            {
                if (zip.GetEntry(name) is not null)
                {
                    return;
                }
                using var entryStream = zip.CreateEntry(name, CompressionLevel.Optimal).Open();
                write(entryStream);
            });
        }
    }
}
