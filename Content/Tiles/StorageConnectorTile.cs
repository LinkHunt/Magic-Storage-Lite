using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ObjectData;
using MagicStorageLite.Content.Items;

namespace MagicStorageLite.Content.Tiles;

public sealed class StorageConnectorTile : ModTile
{
    public override string Texture => "MagicStorageLite/Assets/Original/Components/StorageConnector";
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileSolidTop[Type] = true;
        RegisterItemDrop(ModContent.ItemType<StorageConnectorItem>());
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.newTile.LavaDeath = false;
        TileObjectData.addTile(Type);
        AddMapEntry(new Color(100, 100, 110), CreateMapEntryName());
    }
}
