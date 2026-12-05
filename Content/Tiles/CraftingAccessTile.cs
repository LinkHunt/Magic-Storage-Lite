using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using MagicStorageLite.Content.Items;
using MagicStorageLite.Content.Storage;
using MagicStorageLite.Content.TileEntities;
using MagicStorageLite.Common.UI;

namespace MagicStorageLite.Content.Tiles;

public sealed class CraftingAccessTile : ModTile
{
    public override string Texture => "MagicStorageLite/Assets/Original/Components/CraftingAccess";
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileSolidTop[Type] = true;
        RegisterItemDrop(ModContent.ItemType<CraftingAccessItem>());
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.newTile.LavaDeath = false;
        TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<CraftingAccessEntity>().Generic_HookPostPlaceMyPlayer;
        TileObjectData.addTile(Type);
        AddMapEntry(new Color(150, 120, 190), CreateMapEntryName());
    }

    public override bool RightClick(int i, int j)
    {
        if (Main.netMode != NetmodeID.SinglePlayer) return true;
        if (StorageNetworkLocator.TryFindHeart(new Point16(i, j), out var heart))
            ModContent.GetInstance<StorageUISystem>().Open(heart.Position, new Point16(i, j), true);
        else
            Main.NewText("Crafting Access is not connected to a Storage Heart.");
        return true;
    }

    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        if (TileEntity.TryGet(i, j, out CraftingAccessEntity entity) && entity.Stations.Count > 0)
            fail = true;
    }

    public override bool CanExplode(int i, int j)
    {
        return !TileEntity.TryGet(i, j, out CraftingAccessEntity entity) || entity.Stations.Count == 0;
    }

    public override void KillMultiTile(int i, int j, int frameX, int frameY)
    {
        ModContent.GetInstance<CraftingAccessEntity>().Kill(i, j);
    }
}
