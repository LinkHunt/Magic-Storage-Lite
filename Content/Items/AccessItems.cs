using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MagicStorageLite.Content.Tiles;

namespace MagicStorageLite.Content.Items;

public sealed class StorageAccessItem : ModItem
{
    public override string Texture => "MagicStorageLite/Assets/Original/Items/Components/StorageAccess";
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<StorageAccessTile>());
        Item.width = 18; Item.height = 18; Item.rare = ItemRarityID.Blue;
        Item.maxStack = 999;
    }
    public override void AddRecipes()
    {
        CreateRecipe().AddIngredient(ItemID.IronBar, 4).AddIngredient(ItemID.Wire, 2).AddTile(TileID.Anvils).Register();
    }
}

public sealed class CraftingAccessItem : ModItem
{
    public override string Texture => "MagicStorageLite/Assets/Original/Items/Components/CraftingAccess";
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<CraftingAccessTile>());
        Item.width = 20; Item.height = 20; Item.rare = ItemRarityID.Orange;
    }
    public override void AddRecipes()
    {
        CreateRecipe().AddIngredient(ModContent.ItemType<StorageAccessItem>()).AddIngredient(ItemID.SoulofLight, 3).AddIngredient(ItemID.SoulofNight, 3).AddTile(TileID.MythrilAnvil).Register();
    }
}
