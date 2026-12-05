using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;
using MagicStorageLite.Content.TileEntities;
using MagicStorageLite.Content.Crafting;
using MagicStorageLite.Content.Storage;

namespace MagicStorageLite.Common.UI;

internal sealed class StorageUIState : UIState
{
    private UIPanel panel;
    private UIText body;
    private Point16 heartPosition;
    private Point16 accessPosition;
    private bool hasAccess;
    private int tab;
    private int filter;
    private int sort;
    private readonly List<StorageUIImageButton> filterButtons = new();
    private readonly List<StorageUIImageButton> sortButtons = new();
    private readonly List<StorageUIButton> actionButtons = new();
    private int lastScreenWidth = -1;
    private int lastScreenHeight = -1;

    private static readonly string[] FilterAssets =
    {
        "FilterAll", "FilterMaterials", "FilterAmmo", "FilterEquips", "FilterPotion",
        "FilterMelee", "FilterRanged", "FilterMagic", "FilterSummon", "FilterMisc", "FilterTile"
    };
    private static readonly string[] FilterLabels =
    {
        "All", "Materials", "Ammo", "Equipment", "Potions", "Melee", "Ranged", "Magic", "Summon", "Misc", "Placeables"
    };
    private static readonly string[] SortAssets = { "SortName", "SortNumber", "SortValue", "SortID" };
    private static readonly string[] SortLabels = { "Name", "Stack", "Value", "ID" };

    public void SetHeart(Point16 position, Point16 access = default, bool hasCraftingAccess = false)
    {
        heartPosition = position;
        accessPosition = access;
        hasAccess = hasCraftingAccess;
        Refresh();
    }

    public override void OnInitialize()
    {
        panel = new UIPanel();
        panel.SetPadding(8);
        float width = System.Math.Min(620f, Main.screenWidth - 16f);
        float height = System.Math.Min(440f, Main.screenHeight - 16f);
        panel.Left.Set((Main.screenWidth - width) / 2f, 0f);
        panel.Top.Set((Main.screenHeight - height) / 2f, 0f);
        panel.Width.Set(width, 0f);
        panel.Height.Set(height, 0f);
        panel.BackgroundColor = new Color(35, 43, 58, 242);

        var heading = new UIText("Magic Storage Lite", 0.9f);
        heading.Left.Set(8f, 0f); heading.Top.Set(3f, 0f);
        panel.Append(heading);

        AddTab("Storage", 0, 38f);
        AddTab("Crafting", 1, 38f);
        AddTab("Stations", 2, 38f);

        var close = new StorageUIButton("X", () => ModContent.GetInstance<StorageUISystem>().Close());
        close.Left.Set(-42f, 1f); close.Top.Set(3f, 0f);
        close.Width.Set(34f, 0f); close.Height.Set(28f, 0f);
        panel.Append(close);

        // Filter icons are the original Magic Storage artwork, arranged for touch-sized targets.
        for (int i = 0; i < FilterAssets.Length; i++)
        {
            int captured = i;
            var button = new StorageUIImageButton(FilterAssets[i], FilterLabels[i], () => { filter = captured; Refresh(); });
            button.Left.Set(8f + (i % 11) * 34f, 0f);
            button.Top.Set(78f + (i / 11) * 30f, 0f);
            button.Width.Set(28f, 0f); button.Height.Set(28f, 0f);
            panel.Append(button);
            filterButtons.Add(button);
        }

        for (int i = 0; i < SortAssets.Length; i++)
        {
            int captured = i;
            var button = new StorageUIImageButton(SortAssets[i], "Sort by " + SortLabels[i], () => { sort = captured; Refresh(); });
            button.Left.Set(8f + i * 34f, 0f);
            button.Top.Set(140f, 0f);
            button.Width.Set(28f, 0f); button.Height.Set(28f, 0f);
            panel.Append(button);
            sortButtons.Add(button);
        }

        body = new UIText("", 0.72f);
        body.Left.Set(12f, 0f);
        body.Width.Set(-24f, 1f);
        panel.Append(body);

        AddAction("Deposit / Store", 8f, () =>
        {
            if (tab == 0) DepositInventory();
            else if (tab == 2) StoreHeldStation();
            else CraftFirstAvailable();
        });
        AddAction("Withdraw / Take", 116f, () =>
        {
            if (tab == 0) WithdrawFirstItem();
            else if (tab == 2) WithdrawFirstStation();
            else CraftFirstAvailable();
        });
        AddAction("Craft", 224f, CraftFirstAvailable);
        AddAction("Refresh", 332f, Refresh);

        Append(panel);
        LayoutResponsiveControls(width, height);
        lastScreenWidth = Main.screenWidth;
        lastScreenHeight = Main.screenHeight;
        Refresh();
    }

    private void AddTab(string text, int index, float top)
    {
        var button = new StorageUIButton(text, () => { tab = index; Refresh(); });
        button.Left.Set(8f + index * 112f, 0f); button.Top.Set(top, 0f);
        button.Width.Set(104f, 0f); button.Height.Set(30f, 0f);
        panel.Append(button);
    }

    private void AddAction(string text, float left, Action action)
    {
        var button = new StorageUIButton(text, action);
        button.Width.Set(100f, 0f); button.Height.Set(32f, 0f);
        panel.Append(button);
        actionButtons.Add(button);
    }

    // Reflow icon and action rows to the available panel width. The old fixed 11-column
    // filter row and four-button footer overflowed on common phone widths.
    private void LayoutResponsiveControls(float width, float height)
    {
        float innerWidth = System.Math.Max(28f, width - 16f);
        int filterColumns = System.Math.Max(1, System.Math.Min(filterButtons.Count, (int)((innerWidth + 6f) / 34f)));
        int filterRows = (filterButtons.Count + filterColumns - 1) / filterColumns;
        for (int i = 0; i < filterButtons.Count; i++)
        {
            filterButtons[i].Left.Set(8f + (i % filterColumns) * 34f, 0f);
            filterButtons[i].Top.Set(78f + (i / filterColumns) * 30f, 0f);
        }

        float sortTop = 78f + filterRows * 30f + 4f;
        for (int i = 0; i < sortButtons.Count; i++)
        {
            sortButtons[i].Left.Set(8f + i * 34f, 0f);
            sortButtons[i].Top.Set(sortTop, 0f);
        }

        float bodyTop = sortTop + 36f;
        int actionColumns = System.Math.Max(1, System.Math.Min(actionButtons.Count, (int)((innerWidth + 8f) / 108f)));
        int actionRows = (actionButtons.Count + actionColumns - 1) / actionColumns;
        for (int i = 0; i < actionButtons.Count; i++)
        {
            int row = i / actionColumns;
            int column = i % actionColumns;
            actionButtons[i].Left.Set(8f + column * 108f, 0f);
            actionButtons[i].Top.Set(-(8f + (actionRows - row) * 40f), 1f);
        }

        body.Top.Set(bodyTop, 0f);
        body.Height.Set(-(bodyTop + actionRows * 40f + 12f), 1f);
        panel.Recalculate();
    }

    private bool TryGetHeart(out StorageHeartEntity heart) => TileEntity.TryGet(heartPosition.X, heartPosition.Y, out heart);

    private List<Item> GetConnectedStations(StorageHeartEntity heart)
    {
        var stations = new List<Item>();
        foreach (CraftingAccessEntity access in heart.GetConnectedCraftingAccesses())
            foreach (Item item in access.Stations)
                if (item != null && !item.IsAir) stations.Add(item);
        return stations;
    }

    private void DepositInventory()
    {
        if (!TryGetHeart(out StorageHeartEntity heart)) return;
        Player player = Main.LocalPlayer;
        var connectedUnits = heart.GetConnectedUnits();
        for (int i = 0; i < player.inventory.Length; i++)
        {
            Item item = player.inventory[i];
            if (item == null || item.IsAir || item.favorited) continue;
            foreach (var unit in connectedUnits)
            {
                unit.Inventory.TryDeposit(ref item);
                if (item.IsAir) break;
            }
            player.inventory[i] = item;
        }
        Refresh();
    }

    private void WithdrawFirstItem()
    {
        if (!TryGetHeart(out StorageHeartEntity heart)) return;
        List<Item> visible = GetVisibleStoredItems(heart);
        if (visible.Count == 0) return;
        Item sample = visible[0];
        if (!heart.Withdraw(sample, sample.stack, out Item item)) return;
        Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_FromThis(), item);
        Refresh();
    }

    private void StoreHeldStation()
    {
        if (!hasAccess || !TileEntity.TryGet(accessPosition.X, accessPosition.Y, out CraftingAccessEntity access))
        {
            Main.NewText("Open the UI from a connected Crafting Access first.");
            return;
        }
        Item held = Main.LocalPlayer.HeldItem;
        if (held == null || held.IsAir || held.createTile < 0)
        {
            Main.NewText("Hold a placeable station item.");
            return;
        }
        if (access.TryDepositStation(ref held)) Main.NewText("Station stored.");
        else Main.NewText("Station already stored or Crafting Access is full.");
        Refresh();
    }

    private void WithdrawFirstStation()
    {
        if (!hasAccess || !TileEntity.TryGet(accessPosition.X, accessPosition.Y, out CraftingAccessEntity access))
        {
            Main.NewText("Open the UI from a connected Crafting Access first.");
            return;
        }
        if (access.TryWithdrawStation(0, out Item item))
            Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_FromThis(), item);
        Refresh();
    }

    private void CraftFirstAvailable()
    {
        if (!TryGetHeart(out StorageHeartEntity heart)) return;
        if (!CraftingManager.TryCraftFirst(heart, GetConnectedStations(heart)))
            Main.NewText("No supported recipe can currently be crafted from storage.");
        Refresh();
    }

    private List<Item> GetVisibleStoredItems(StorageHeartEntity heart)
    {
        var items = new List<Item>();
        foreach (var unit in heart.GetConnectedUnits())
            foreach (Item item in unit.Inventory.Items)
                if (item != null && !item.IsAir && PassesFilter(item)) items.Add(item.Clone());

        IEnumerable<Item> ordered = items;
        switch (sort)
        {
            case 0: ordered = ordered.OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase); break;
            case 1: ordered = ordered.OrderByDescending(i => i.stack).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase); break;
            case 2: ordered = ordered.OrderByDescending(i => i.value).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase); break;
            case 3: ordered = ordered.OrderBy(i => i.type); break;
        }
        return ordered.ToList();
    }

    private bool PassesFilter(Item item)
    {
        switch (filter)
        {
            case 1: return item.material;
            case 2: return item.ammo > 0;
            case 3: return item.accessory || item.headSlot >= 0 || item.bodySlot >= 0 || item.legSlot >= 0;
            case 4: return item.consumable && item.buffType > 0;
            case 5: return item.damage > 0 && item.DamageType == DamageClass.Melee;
            case 6: return item.damage > 0 && item.DamageType == DamageClass.Ranged;
            case 7: return item.damage > 0 && item.DamageType == DamageClass.Magic;
            case 8: return item.damage > 0 && item.DamageType == DamageClass.Summon;
            case 9: return !item.material && item.ammo <= 0 && !item.accessory && item.createTile < 0 && item.createWall < 0 && item.damage <= 0 && item.buffType <= 0;
            case 10: return item.createTile >= 0 || item.createWall >= 0;
            default: return true;
        }
    }

    private void Refresh()
    {
        if (body == null) return;
        if (!TryGetHeart(out StorageHeartEntity heart))
        {
            body.SetText("Storage Heart unavailable. Close the window and interact with a valid Heart.");
            return;
        }
        var units = heart.GetConnectedUnits();
        int capacity = 0, used = 0;
        foreach (var unit in units) { capacity += unit.Inventory.Capacity; used += unit.Inventory.UsedSlots; }
        var stations = GetConnectedStations(heart);
        var text = new StringBuilder();
        if (tab == 0)
        {
            List<Item> visible = GetVisibleStoredItems(heart);
            text.AppendLine("STORAGE");
            text.AppendLine($"Units: {units.Count} | Occupied slots: {used}/{capacity}");
            text.AppendLine($"Filter: {FilterLabels[filter]} | Sort: {SortLabels[sort]} | Items: {visible.Count}");
            text.AppendLine("Tap Deposit to store non-favorited inventory items.");
            text.AppendLine("Tap Withdraw to take the first visible stack.");
            text.AppendLine();
            int shown = System.Math.Min(Main.screenWidth < 480 ? 6 : 14, visible.Count);
            for (int i = 0; i < shown; i++) text.AppendLine($"{i + 1}. {visible[i].Name}  x{visible[i].stack}");
            if (shown == 0) text.AppendLine("(No items match this filter.)");
            if (used > capacity) text.AppendLine("Warning: saved inventory exceeds tier capacity; withdraw items to normalize it.");
        }
        else if (tab == 1)
        {
            int available = CraftingManager.CountCraftable(heart, stations);
            text.AppendLine("CRAFTING");
            text.AppendLine($"Supported recipes craftable: {available}");
            text.AppendLine($"Stored crafting stations: {stations.Count}");
            text.AppendLine();
            text.AppendLine("Craft creates the first available supported recipe.");
            text.AppendLine("Supports direct ingredients, recipe groups and required stations.");
            text.AppendLine("Recipes with unmet/unsupported conditions are intentionally excluded.");
            text.AppendLine("Recursive crafting and decrafting are not included.");
        }
        else
        {
            text.AppendLine("STATIONS");
            text.AppendLine($"Connected stored stations: {stations.Count}");
            text.AppendLine("Store: open this UI from a connected Crafting Access and hold a placeable station.");
            text.AppendLine("Take: removes the first station from the opened Crafting Access.");
            text.AppendLine();
            foreach (Item station in stations) text.AppendLine("• " + station.Name);
            if (stations.Count == 0) text.AppendLine("(No stations stored.)");
        }
        body.SetText(text.ToString());
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (panel != null)
        {
            float width = System.Math.Min(620f, Main.screenWidth - 16f);
            float height = System.Math.Min(440f, Main.screenHeight - 16f);
            panel.Width.Set(width, 0f); panel.Height.Set(height, 0f);
            panel.Left.Set((Main.screenWidth - width) / 2f, 0f);
            panel.Top.Set((Main.screenHeight - height) / 2f, 0f);
            if (lastScreenWidth != Main.screenWidth || lastScreenHeight != Main.screenHeight)
            {
                LayoutResponsiveControls(width, height);
                lastScreenWidth = Main.screenWidth;
                lastScreenHeight = Main.screenHeight;
            }
            panel.Recalculate();
        }
    }
}
