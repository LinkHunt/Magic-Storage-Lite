using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using MagicStorageLite.Content.Tiles;

namespace MagicStorageLite.Content.TileEntities;

/// <summary>Stores one copy of each crafting station, up to the original 3x15 station capacity.</summary>
public sealed class CraftingAccessEntity : ModTileEntity
{
    public const int Capacity = 45;
    public List<Item> Stations { get; private set; } = new List<Item>();

    public override bool IsTileValidForEntity(int x, int y)
    {
        Tile tile = Main.tile[x, y];
        return tile.HasTile && tile.TileType == ModContent.TileType<CraftingAccessTile>();
    }

    public bool TryDepositStation(ref Item item)
    {
        if (item == null || item.IsAir || Stations.Count >= Capacity) return false;
        if (Stations.Any(s => !s.IsAir && s.type == item.type)) return false;
        Item stored = item.Clone();
        stored.stack = 1;
        stored.favorited = false;
        Stations.Add(stored);
        item.stack--;
        if (item.stack <= 0) item.TurnToAir();
        return true;
    }

    public bool TryWithdrawStation(int slot, out Item item)
    {
        item = new Item();
        if (slot < 0 || slot >= Stations.Count) return false;
        item = Stations[slot].Clone();
        Stations.RemoveAt(slot);
        return true;
    }

    public override void SaveData(TagCompound tag)
    {
        tag["Schema"] = 1;
        tag["Stations"] = Stations.Where(i => i != null && !i.IsAir).Select(ItemIO.Save).ToList();
    }

    public override void LoadData(TagCompound tag)
    {
        Stations = new List<Item>();
        if (!tag.ContainsKey("Stations")) return;
        foreach (TagCompound itemTag in tag.GetList<TagCompound>("Stations"))
        {
            if (Stations.Count >= Capacity) break;
            try
            {
                Item item = ItemIO.Load(itemTag);
                if (!item.IsAir && !Stations.Any(s => s.type == item.type))
                {
                    item.stack = 1;
                    Stations.Add(item);
                }
            }
            catch { /* Ignore unavailable or damaged modded station data. */ }
        }
    }
}
