using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using MagicStorageLite.Content.Storage;
using MagicStorageLite.Content.Tiles;

namespace MagicStorageLite.Content.TileEntities;

public sealed class StorageUnitEntity : ModTileEntity
{
    public StorageTier Tier { get; private set; } = StorageTier.Basic;
    public StorageTier RootBranch { get; private set; } = StorageTier.Basic;
    public StorageInventory Inventory { get; private set; } = new(StorageTier.Basic);

    public override bool IsTileValidForEntity(int x, int y)
    {
        Tile tile = Main.tile[x, y];
        return tile.HasTile && tile.TileType == ModContent.TileType<StorageUnitTile>();
    }

    public bool TryUpgrade(StorageTier next)
    {
        if (!StorageTierInfo.CanUpgrade(Tier, next)) return false;
        if (Tier == StorageTier.Basic)
        {
            if (next != StorageTier.Demonite && next != StorageTier.Crimtane) return false;
            RootBranch = next;
        }
        else if (RootBranch != StorageTier.Demonite && RootBranch != StorageTier.Crimtane)
            return false;

        Tier = next;
        Inventory.SetCapacity(next);
        return true; // Inventory object and all item data remain intact.
    }

    public override void SaveData(TagCompound tag)
    {
        tag["Schema"] = 1;
        tag["Tier"] = (int)Tier;
        tag["RootBranch"] = (int)RootBranch;
        tag["Items"] = Inventory.Items.Select(ItemIO.Save).ToList();
    }

    public override void LoadData(TagCompound tag)
    {
        Tier = tag.ContainsKey("Tier") ? (StorageTier)tag.GetInt("Tier") : StorageTier.Basic;
        if ((int)Tier < 0 || (int)Tier > (int)StorageTier.Terra) Tier = StorageTier.Basic;
        RootBranch = tag.ContainsKey("RootBranch") ? (StorageTier)tag.GetInt("RootBranch") : StorageTier.Basic;
        if (Tier == StorageTier.Basic) RootBranch = StorageTier.Basic;
        else if (RootBranch != StorageTier.Demonite && RootBranch != StorageTier.Crimtane) RootBranch = StorageTier.Demonite;
        Inventory = new StorageInventory(Tier);
        if (!tag.ContainsKey("Items")) return;
        foreach (TagCompound itemTag in tag.GetList<TagCompound>("Items"))
        {
            try { Inventory.AddLoaded(ItemIO.Load(itemTag)); }
            catch { /* Skip corrupt/unavailable item data rather than aborting world load. */ }
        }
    }
}
