using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using MagicStorageLite.Content.Tiles;
using MagicStorageLite.Content.Storage;

namespace MagicStorageLite.Content.TileEntities;

/// <summary>Single-player network root. The graph is traversed only on interaction, never every frame.</summary>
public sealed class StorageHeartEntity : ModTileEntity
{
    public override bool IsTileValidForEntity(int x, int y)
    {
        Tile tile = Main.tile[x, y];
        return tile.HasTile && tile.TileType == ModContent.TileType<StorageHeartTile>();
    }

    private IEnumerable<Point16> EnumerateNetworkTiles()
    {
        Point16[] neighbours = { new Point16(-1,0), new Point16(1,0), new Point16(0,-1), new Point16(0,1) };
        var queue = new Queue<Point16>();
        var visited = new HashSet<Point16>();
        queue.Enqueue(Position);
        visited.Add(Position);
        while (queue.Count > 0)
        {
            Point16 current = queue.Dequeue();
            yield return current;
            foreach (Point16 offset in neighbours)
            {
                int x = current.X + offset.X, y = current.Y + offset.Y;
                if (!WorldGen.InWorld(x, y)) continue;
                Point16 next = new Point16((short)x, (short)y);
                if (!visited.Add(next)) continue;
                Tile tile = Main.tile[x, y];
                if (!tile.HasTile) continue;
                int type = tile.TileType;
                if (type == ModContent.TileType<StorageUnitTile>() ||
                    type == ModContent.TileType<StorageConnectorTile>() ||
                    type == ModContent.TileType<StorageAccessTile>() ||
                    type == ModContent.TileType<CraftingAccessTile>())
                    queue.Enqueue(next);
            }
        }
    }

    public List<StorageUnitEntity> GetConnectedUnits()
    {
        var found = new List<StorageUnitEntity>();
        foreach (Point16 point in EnumerateNetworkTiles())
            if (TileEntity.TryGet(point.X, point.Y, out StorageUnitEntity unit)) found.Add(unit);
        return found;
    }

    public List<CraftingAccessEntity> GetConnectedCraftingAccesses()
    {
        var found = new List<CraftingAccessEntity>();
        foreach (Point16 point in EnumerateNetworkTiles())
            if (TileEntity.TryGet(point.X, point.Y, out CraftingAccessEntity access)) found.Add(access);
        return found;
    }

    public bool Deposit(ref Item item)
    {
        if (item == null || item.IsAir) return true;
        foreach (StorageUnitEntity unit in GetConnectedUnits())
        {
            unit.Inventory.TryDeposit(ref item);
            if (item.IsAir) return true;
        }
        return item.IsAir;
    }

    public int CountStored(int itemType)
    {
        int total = 0;
        foreach (StorageUnitEntity unit in GetConnectedUnits()) total += unit.Inventory.CountType(itemType);
        return total;
    }

    public bool Withdraw(int itemType, int amount, out Item result)
    {
        result = new Item();
        if (amount <= 0) return false;
        foreach (StorageUnitEntity unit in GetConnectedUnits())
            if (unit.Inventory.TryWithdraw(itemType, amount, out result)) return true;
        return false;
    }

    public bool Withdraw(Item sample, int amount, out Item result)
    {
        result = new Item();
        if (sample == null || sample.IsAir || amount <= 0) return false;
        foreach (StorageUnitEntity unit in GetConnectedUnits())
            if (unit.Inventory.TryWithdraw(sample, amount, out result)) return true;
        return false;
    }

    public bool TryWithdrawFirst(out Item result)
    {
        result = new Item();
        foreach (StorageUnitEntity unit in GetConnectedUnits())
        {
            if (unit.Inventory.Items.Count == 0) continue;
            Item first = unit.Inventory.Items[0];
            if (first != null && !first.IsAir && unit.Inventory.TryWithdraw(first, first.stack, out result)) return true;
        }
        return false;
    }


    public Dictionary<int, int> BuildInventorySnapshot()
    {
        var snapshot = new Dictionary<int, int>();
        foreach (StorageUnitEntity unit in GetConnectedUnits())
            foreach (Item item in unit.Inventory.Items)
                if (item != null && !item.IsAir)
                {
                    snapshot.TryGetValue(item.type, out int count);
                    snapshot[item.type] = count + item.stack;
                }
        return snapshot;
    }

    public bool TryConsumePlan(Dictionary<int, int> plan)
    {
        if (plan == null || plan.Count == 0) return false;
        foreach (var pair in plan)
            if (pair.Key <= 0 || pair.Value <= 0 || CountStored(pair.Key) < pair.Value) return false;

        List<StorageUnitEntity> units = GetConnectedUnits();
        var snapshots = new List<List<Item>>(units.Count);
        foreach (StorageUnitEntity unit in units) snapshots.Add(unit.Inventory.CloneItems());

        foreach (var pair in plan)
        {
            int remaining = pair.Value;
            foreach (StorageUnitEntity unit in units)
            {
                int available = unit.Inventory.CountType(pair.Key);
                if (available <= 0) continue;
                int take = System.Math.Min(remaining, available);
                if (!unit.Inventory.TryConsumeType(pair.Key, take))
                {
                    for (int i = 0; i < units.Count; i++) units[i].Inventory.RestoreItems(snapshots[i]);
                    return false;
                }
                remaining -= take;
                if (remaining == 0) break;
            }
            if (remaining > 0)
            {
                for (int i = 0; i < units.Count; i++) units[i].Inventory.RestoreItems(snapshots[i]);
                return false;
            }
        }
        return true;
    }

    public bool TryConsumeType(int itemType, int amount)
    {
        if (amount <= 0) return false;
        var plan = new Dictionary<int, int> { [itemType] = amount };
        return TryConsumePlan(plan);
    }

}
