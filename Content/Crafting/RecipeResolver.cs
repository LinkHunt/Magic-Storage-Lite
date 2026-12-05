using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MagicStorageLite.Content.TileEntities;

namespace MagicStorageLite.Content.Crafting;

/// <summary>Direct-ingredient and vanilla recipe-group resolver. Recursive crafting and recipe conditions are intentionally excluded.</summary>
public static class RecipeResolver
{
    public static bool TryBuildPlan(Recipe recipe, StorageHeartEntity heart, List<Item> stations, out Dictionary<int, int> plan)
    {
        if (heart == null) { plan = new Dictionary<int, int>(); return false; }
        return TryBuildPlan(recipe, heart.BuildInventorySnapshot(), stations, out plan);
    }

    public static bool TryBuildPlan(Recipe recipe, Dictionary<int, int> inventory, List<Item> stations, out Dictionary<int, int> plan)
    {
        plan = new Dictionary<int, int>();
        if (recipe == null || recipe.Disabled || inventory == null) return false;
        // Conditions (biomes, time, boss progression, custom mod conditions) are not simulated by Lite.
        // Refuse them rather than accidentally crafting a recipe while its condition is unmet.
        if (recipe.Conditions != null && recipe.Conditions.Count > 0) return false;
        foreach (Item ingredient in recipe.requiredItem)
        {
            if (ingredient == null || ingredient.IsAir || ingredient.stack <= 0) continue;
            int remaining = ingredient.stack;
            bool matchedGroup = false;
            foreach (int groupId in recipe.acceptedGroups)
            {
                if (!RecipeGroup.recipeGroups.TryGetValue(groupId, out RecipeGroup group) || !group.ContainsItem(ingredient.type)) continue;
                matchedGroup = true;
                foreach (int type in group.ValidItems)
                {
                    int alreadyPlanned = plan.TryGetValue(type, out int existing) ? existing : 0;
                    int available = (inventory.TryGetValue(type, out int stored) ? stored : 0) - alreadyPlanned;
                    int take = System.Math.Min(remaining, System.Math.Max(0, available));
                    if (take > 0) { plan[type] = alreadyPlanned + take; remaining -= take; }
                    if (remaining == 0) break;
                }
                if (remaining == 0) break;
            }
            if (!matchedGroup)
            {
                int alreadyPlanned = plan.TryGetValue(ingredient.type, out int existing) ? existing : 0;
                int available = (inventory.TryGetValue(ingredient.type, out int stored) ? stored : 0) - alreadyPlanned;
                int take = System.Math.Min(remaining, System.Math.Max(0, available));
                if (take > 0) { plan[ingredient.type] = alreadyPlanned + take; remaining -= take; }
            }
            if (remaining > 0) return false;
        }

        // Vanilla crafting stations may be nearby or stored in any connected Crafting Access.
        foreach (int requiredTile in recipe.requiredTile)
        {
            bool available = requiredTile >= 0 && requiredTile < Main.LocalPlayer.adjTile.Length && Main.LocalPlayer.adjTile[requiredTile];
            if (!available && stations != null)
                foreach (Item station in stations)
                    if (!station.IsAir && station.createTile == requiredTile) { available = true; break; }
            if (!available) return false;
        }
        return true;
    }

}
