using System.Collections.Generic;
using Terraria;
using MagicStorageLite.Content.TileEntities;

namespace MagicStorageLite.Content.Crafting;

public static class CraftingManager
{
    public static int CountCraftable(StorageHeartEntity heart, List<Item> stations, int maxScan = 2000)
    {
        if (heart == null) return 0;
        Dictionary<int, int> inventory = heart.BuildInventorySnapshot();
        int count = 0;
        int limit = System.Math.Min(Main.recipe.Length, maxScan);
        for (int i = 0; i < limit; i++)
            if (RecipeResolver.TryBuildPlan(Main.recipe[i], inventory, stations, out _)) count++;
        return count;
    }

    public static bool TryCraftFirst(StorageHeartEntity heart, List<Item> stations)
    {
        if (heart == null) return false;
        Dictionary<int, int> inventory = heart.BuildInventorySnapshot();
        int limit = System.Math.Min(Main.recipe.Length, 2000);
        for (int i = 0; i < limit; i++)
        {
            if (!RecipeResolver.TryBuildPlan(Main.recipe[i], inventory, stations, out Dictionary<int, int> plan)) continue;
            Item output = Main.recipe[i].createItem;
            if (output == null || output.IsAir) continue;
            Item result = output.Clone();
            if (!heart.TryConsumePlan(plan)) continue;
            Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_FromThis(), result);
            return true;
        }
        return false;
    }
}
