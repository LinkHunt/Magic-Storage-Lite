using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using MagicStorageLite.Content.Tiles;
using MagicStorageLite.Content.TileEntities;

namespace MagicStorageLite.Content.Storage;

/// <summary>Single-player orthogonal graph lookup. Units, connectors and access blocks are network links.</summary>
public static class StorageNetworkLocator
{
    private static readonly Point16[] Neighbours =
    {
        new Point16(-1, 0), new Point16(1, 0), new Point16(0, -1), new Point16(0, 1)
    };

    public static bool TryFindHeart(Point16 origin, out StorageHeartEntity heart)
    {
        heart = null;
        var queue = new Queue<Point16>();
        var visited = new HashSet<Point16>();
        queue.Enqueue(origin);
        visited.Add(origin);
        while (queue.Count > 0)
        {
            Point16 current = queue.Dequeue();
            if (TileEntity.TryGet(current.X, current.Y, out StorageHeartEntity found))
            {
                heart = found;
                return true;
            }
            foreach (Point16 offset in Neighbours)
            {
                int x = current.X + offset.X;
                int y = current.Y + offset.Y;
                if (!WorldGen.InWorld(x, y)) continue;
                Point16 next = new Point16((short)x, (short)y);
                if (!visited.Add(next)) continue;
                Tile tile = Main.tile[x, y];
                if (!tile.HasTile) continue;
                int type = tile.TileType;
                if (type == ModContent.TileType<StorageHeartTile>() ||
                    type == ModContent.TileType<StorageUnitTile>() ||
                    type == ModContent.TileType<StorageConnectorTile>() ||
                    type == ModContent.TileType<StorageAccessTile>() ||
                    type == ModContent.TileType<CraftingAccessTile>())
                    queue.Enqueue(next);
            }
        }
        return false;
    }
}
