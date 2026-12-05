using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using MagicStorageLite.Content.Items;
using MagicStorageLite.Content.Storage;
using MagicStorageLite.Common.UI;

namespace MagicStorageLite.Content.Tiles;

public sealed class StorageAccessTile : ModTile
{
    public override string Texture => "MagicStorageLite/Assets/Original/Components/StorageAccess";
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileSolidTop[Type] = true;
        RegisterItemDrop(ModContent.ItemType<StorageAccessItem>());
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.newTile.LavaDeath = false;
        TileObjectData.addTile(Type);
        AddMapEntry(new Color(90, 150, 180), CreateMapEntryName());
    }

    public override bool RightClick(int i, int j)
    {
        if (Main.netMode != NetmodeID.SinglePlayer) return true;
        if (StorageNetworkLocator.TryFindHeart(new Point16(i, j), out var heart))
            ModContent.GetInstance<StorageUISystem>().Open(heart.Position);
        else Main.NewText("No connected Storage Heart found.");
        return true;
    }
}
