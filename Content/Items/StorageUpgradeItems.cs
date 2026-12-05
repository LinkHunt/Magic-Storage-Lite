using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MagicStorageLite.Content.Storage;
using MagicStorageLite.Content.TileEntities;

namespace MagicStorageLite.Content.Items;

public interface IStorageUpgradeItem { StorageTier TargetTier { get; } }

public abstract class StorageUpgradeItemBase : ModItem, IStorageUpgradeItem
{
    public abstract StorageTier TargetTier { get; }
    public override string Texture => "MagicStorageLite/Assets/Original/Items/Upgrades/" + (TargetTier switch
    {
        StorageTier.Demonite => "UpgradeDemonite",
        StorageTier.Crimtane => "UpgradeCrimtane",
        StorageTier.Hellstone => "UpgradeHellstone",
        StorageTier.Hallowed => "UpgradeHallowed",
        StorageTier.BlueChlorophyte => "UpgradeBlueChlorophyte",
        StorageTier.Luminite => "UpgradeLuminite",
        StorageTier.Terra => "UpgradeTerra",
        _ => "UpgradeDemonite"
    });
    public override void SetDefaults()
    {
        Item.width = 14; Item.height = 14; Item.maxStack = 99;
        Item.rare = ItemRarityID.Orange;
        Item.value = Item.sellPrice(silver: 40);
    }
}

public sealed class UpgradeDemoniteItem : StorageUpgradeItemBase
{
    public override StorageTier TargetTier => StorageTier.Demonite;
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.DemoniteBar, 10).AddIngredient(ItemID.Amethyst).AddTile(TileID.Anvils).Register();
}
public sealed class UpgradeCrimtaneItem : StorageUpgradeItemBase
{
    public override StorageTier TargetTier => StorageTier.Crimtane;
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 10).AddIngredient(ItemID.Amethyst).AddTile(TileID.Anvils).Register();
}
public sealed class UpgradeHellstoneItem : StorageUpgradeItemBase
{
    public override StorageTier TargetTier => StorageTier.Hellstone;
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HellstoneBar, 10).AddIngredient(ItemID.Topaz).AddTile(TileID.Anvils).Register();
}
public sealed class UpgradeHallowedItem : StorageUpgradeItemBase
{
    public override StorageTier TargetTier => StorageTier.Hallowed;
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ItemID.SoulofFright).AddIngredient(ItemID.SoulofMight).AddIngredient(ItemID.SoulofSight).AddIngredient(ItemID.Sapphire).AddTile(TileID.MythrilAnvil).Register();
}
public sealed class UpgradeBlueChlorophyteItem : StorageUpgradeItemBase
{
    public override StorageTier TargetTier => StorageTier.BlueChlorophyte;
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.ShroomiteBar, 5).AddIngredient(ItemID.SpectreBar, 5).AddIngredient(ItemID.BeetleHusk, 2).AddIngredient(ItemID.Emerald).AddTile(TileID.MythrilAnvil).Register();
}
public sealed class UpgradeLuminiteItem : StorageUpgradeItemBase
{
    public override StorageTier TargetTier => StorageTier.Luminite;
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.LunarBar, 10).AddIngredient(ItemID.FragmentSolar, 5).AddIngredient(ItemID.FragmentVortex, 5).AddIngredient(ItemID.FragmentNebula, 5).AddIngredient(ItemID.FragmentStardust, 5).AddIngredient(ItemID.Ruby).AddTile(TileID.LunarCraftingStation).Register();
}
public sealed class UpgradeTerraItem : StorageUpgradeItemBase
{
    public override StorageTier TargetTier => StorageTier.Terra;
    // Lite uses a vanilla Diamond in place of Magic Storage's internal Radiant Jewel / AnyDiamond group.
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Diamond).AddTile(TileID.LunarCraftingStation).Register();
}
