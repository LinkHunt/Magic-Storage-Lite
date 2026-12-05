using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MagicStorageLite.Content.Tiles;

namespace MagicStorageLite.Content.Items;

public sealed class StorageHeartItem : ModItem
{
    public override string Texture => "MagicStorageLite/Assets/Original/Items/Components/StorageHeart";
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<StorageHeartTile>());
        Item.width = 24; Item.height = 24; Item.rare = ItemRarityID.Blue;
        Item.value = Item.sellPrice(silver: 50);
    }
    public override void AddRecipes()
    {
        CreateRecipe().AddIngredient(ItemID.Chest).AddIngredient(ItemID.GoldBar, 10)
            .AddTile(TileID.Anvils).Register();
    }
}

public sealed class StorageUnitItem : ModItem
{
    public override string Texture => "MagicStorageLite/Assets/Original/Items/Components/StorageUnit";
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<StorageUnitTile>());
        Item.width = 20; Item.height = 20; Item.rare = ItemRarityID.White;
        Item.value = Item.sellPrice(silver: 6);
    }
    public override void AddRecipes()
    {
        CreateRecipe().AddIngredient(ItemID.Chest).AddIngredient(ItemID.IronBar, 10)
            .AddTile(TileID.Anvils).Register();
    }
}

public sealed class StorageConnectorItem : ModItem
{
    public override string Texture => "MagicStorageLite/Assets/Original/Items/Components/StorageConnector";
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<StorageConnectorTile>());
        Item.width = 16; Item.height = 16; Item.rare = ItemRarityID.White;
        Item.maxStack = 999;
    }
    public override void AddRecipes()
    {
        CreateRecipe(4).AddIngredient(ItemID.IronBar).AddIngredient(ItemID.Wire, 2)
            .AddTile(TileID.Anvils).Register();
    }
}
