using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using MagicStorageLite.Content.Items;
using MagicStorageLite.Content.TileEntities;
using MagicStorageLite.Common.UI;

namespace MagicStorageLite.Content.Tiles;

public sealed class StorageHeartTile : ModTile
{
    public override string Texture => "MagicStorageLite/Assets/Original/Components/StorageHeart";
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileSolidTop[Type] = true;
        RegisterItemDrop(ModContent.ItemType<StorageHeartItem>());
        Main.tileLavaDeath[Type] = false;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.newTile.LavaDeath = false;
        TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<StorageHeartEntity>().Generic_HookPostPlaceMyPlayer;
        TileObjectData.addTile(Type);
        AddMapEntry(new Color(90, 130, 190), CreateMapEntryName());
    }

    public override bool RightClick(int i, int j)
    {
        if (Main.netMode != NetmodeID.SinglePlayer) return true;
        if (TileEntity.TryGet(i, j, out StorageHeartEntity heart))
            ModContent.GetInstance<StorageUISystem>().Open(heart.Position);
        return true;
    }

    public override void KillMultiTile(int i, int j, int frameX, int frameY)
    {
        ModContent.GetInstance<StorageHeartEntity>().Kill(i, j);
    }
}
