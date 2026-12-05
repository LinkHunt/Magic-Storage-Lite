using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ObjectData;
using MagicStorageLite.Content.TileEntities;
using MagicStorageLite.Content.Items;
using MagicStorageLite.Content.Storage;

namespace MagicStorageLite.Content.Tiles;

public sealed class StorageUnitTile : ModTile
{
    public override string Texture => "MagicStorageLite/Assets/Original/Components/StorageUnit";
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileSolidTop[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.newTile.LavaDeath = false;
        TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<StorageUnitEntity>().Generic_HookPostPlaceMyPlayer;
        TileObjectData.addTile(Type);
        AddMapEntry(new Color(120, 160, 190), CreateMapEntryName());
    }

    public override bool RightClick(int i, int j)
    {
        if (Main.netMode != Terraria.ID.NetmodeID.SinglePlayer) return true;
        Player player = Main.LocalPlayer;
        if (player.HeldItem?.ModItem is IStorageUpgradeItem upgrade && TileEntity.TryGet(i, j, out StorageUnitEntity entity))
        {
            if (entity.TryUpgrade(upgrade.TargetTier))
            {
                player.HeldItem.stack--;
                if (player.HeldItem.stack <= 0) player.HeldItem.TurnToAir();
                Main.NewText($"Storage Unit upgraded to {StorageTierInfo.DisplayName(entity.Tier)} ({entity.Inventory.Capacity} slots).");
            }
            else Main.NewText("That upgrade cannot be applied to this Storage Unit.");
            return true;
        }
        return false;
    }

    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        if (TileEntity.TryGet(i, j, out StorageUnitEntity entity) && entity.Inventory.UsedSlots > 0)
            fail = true;
    }

    public override bool CanExplode(int i, int j)
    {
        return !TileEntity.TryGet(i, j, out StorageUnitEntity entity) || entity.Inventory.UsedSlots == 0;
    }

    public override IEnumerable<Item> GetItemDrops(int i, int j)
    {
        if (!TileEntity.TryGet(i, j, out StorageUnitEntity entity))
        {
            yield return new Item(ModContent.ItemType<StorageUnitItem>());
            yield break;
        }
        yield return new Item(ModContent.ItemType<StorageUnitItem>());
        if (entity.Tier == StorageTier.Demonite || (int)entity.Tier >= (int)StorageTier.Hellstone && entity.RootBranch == StorageTier.Demonite)
            yield return new Item(ModContent.ItemType<UpgradeDemoniteItem>());
        if (entity.Tier == StorageTier.Crimtane || (int)entity.Tier >= (int)StorageTier.Hellstone && entity.RootBranch == StorageTier.Crimtane)
            yield return new Item(ModContent.ItemType<UpgradeCrimtaneItem>());
        if ((int)entity.Tier >= (int)StorageTier.Hellstone) yield return new Item(ModContent.ItemType<UpgradeHellstoneItem>());
        if ((int)entity.Tier >= (int)StorageTier.Hallowed) yield return new Item(ModContent.ItemType<UpgradeHallowedItem>());
        if ((int)entity.Tier >= (int)StorageTier.BlueChlorophyte) yield return new Item(ModContent.ItemType<UpgradeBlueChlorophyteItem>());
        if ((int)entity.Tier >= (int)StorageTier.Luminite) yield return new Item(ModContent.ItemType<UpgradeLuminiteItem>());
        if ((int)entity.Tier >= (int)StorageTier.Terra) yield return new Item(ModContent.ItemType<UpgradeTerraItem>());
    }

    public override void KillMultiTile(int i, int j, int frameX, int frameY)
    {
        ModContent.GetInstance<StorageUnitEntity>().Kill(i, j);
    }
}
