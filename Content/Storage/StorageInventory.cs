using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MagicStorageLite.Content.Storage;

/// <summary>Authoritative inventory for one Storage Unit. Capacity counts occupied item entries.</summary>
public sealed class StorageInventory
{
    private readonly List<Item> items = new();
    public IReadOnlyList<Item> Items => items;
    public int UsedSlots => items.Count;
    public int Capacity { get; private set; }
    public int FreeSlots => System.Math.Max(0, Capacity - UsedSlots);

    public StorageInventory(StorageTier tier) => Capacity = StorageTierInfo.Capacity(tier);

    public void SetCapacity(StorageTier tier)
    {
        // Tier paths are monotonic. Never lower capacity beneath existing data.
        Capacity = System.Math.Max(StorageTierInfo.Capacity(tier), UsedSlots);
    }

    public bool TryDeposit(ref Item incoming)
    {
        if (incoming == null || incoming.IsAir) return true;
        if (incoming.stack <= 0 || incoming.maxStack <= 0) return false;

        for (int i = 0; i < items.Count && !incoming.IsAir; i++)
        {
            Item stored = items[i];
            if (!CanStack(stored, incoming) || stored.stack >= stored.maxStack) continue;
            int moved = System.Math.Min(incoming.stack, stored.maxStack - stored.stack);
            if (moved <= 0) continue;
            // Apply the physical transfer first. ItemLoader.OnStack mirrors Terraria's
            // post-transfer hook contract and may move per-stack metadata between items.
            stored.stack += moved;
            incoming.stack -= moved;
            ItemLoader.OnStack(stored, incoming, moved);
            if (incoming.stack <= 0) incoming.TurnToAir();
        }

        while (!incoming.IsAir && items.Count < Capacity)
        {
            Item stored = incoming.Clone();
            int moved = System.Math.Min(incoming.stack, incoming.maxStack);
            stored.stack = moved;
            incoming.stack -= moved;
            items.Add(stored);
            if (incoming.stack <= 0) incoming.TurnToAir();
        }
        return incoming.IsAir;
    }

    /// <summary>Withdraws one valid stack of the requested type. It never creates an over-maxStack Item.</summary>
    public bool TryWithdraw(int itemType, int requested, out Item result)
    {
        result = new Item();
        if (requested <= 0) return false;
        for (int i = items.Count - 1; i >= 0; i--)
        {
            Item stored = items[i];
            if (stored == null || stored.IsAir || stored.type != itemType) continue;
            return WithdrawFromIndex(i, requested, out result);
        }
        return false;
    }

    public bool TryWithdraw(Item sample, int requested, out Item result)
    {
        result = new Item();
        if (sample == null || sample.IsAir || requested <= 0) return false;
        for (int i = items.Count - 1; i >= 0; i--)
        {
            if (MatchesForWithdrawal(sample, items[i])) return WithdrawFromIndex(i, requested, out result);
        }
        return false;
    }

    public bool TryWithdrawAt(int index, out Item result)
    {
        result = new Item();
        if (index < 0 || index >= items.Count || items[index] == null || items[index].IsAir) return false;
        result = items[index].Clone();
        items.RemoveAt(index);
        return true;
    }

    private bool WithdrawFromIndex(int index, int requested, out Item result)
    {
        result = new Item();
        Item stored = items[index];
        int moved = System.Math.Min(System.Math.Min(requested, stored.stack), stored.maxStack);
        if (moved <= 0) return false;
        result = stored.Clone();
        result.stack = moved;
        stored.stack -= moved;
        if (stored.stack <= 0) items.RemoveAt(index);
        return true;
    }

    public int CountType(int itemType)
    {
        int total = 0;
        foreach (Item item in items)
            if (item != null && !item.IsAir && item.type == itemType) total += item.stack;
        return total;
    }

    /// <summary>Consumes matching item types across as many stacks as required.</summary>
    public bool TryConsumeType(int itemType, int amount)
    {
        if (amount < 0 || CountType(itemType) < amount) return false;
        int remaining = amount;
        for (int i = items.Count - 1; i >= 0 && remaining > 0; i--)
        {
            Item stored = items[i];
            if (stored == null || stored.IsAir || stored.type != itemType) continue;
            int take = System.Math.Min(remaining, stored.stack);
            stored.stack -= take;
            remaining -= take;
            if (stored.stack <= 0) items.RemoveAt(i);
        }
        return remaining == 0;
    }

    /// <summary>Load recovery deliberately preserves overflow rather than silently deleting saved items.</summary>
    public void AddLoaded(Item item)
    {
        if (item == null || item.IsAir || item.stack <= 0) return;
        int remaining = item.stack;
        while (remaining > 0)
        {
            Item copy = item.Clone();
            int part = System.Math.Min(remaining, System.Math.Max(1, copy.maxStack));
            copy.stack = part;
            items.Add(copy);
            remaining -= part;
        }
    }

    public List<Item> CloneItems() => items.Select(i => i?.Clone() ?? new Item()).ToList();

    public void RestoreItems(List<Item> snapshot)
    {
        items.Clear();
        if (snapshot == null) return;
        foreach (Item item in snapshot)
            if (item != null && !item.IsAir) items.Add(item.Clone());
    }

    private static bool MatchesForWithdrawal(Item a, Item b)
    {
        if (a == null || b == null || a.IsAir || b.IsAir || a.type != b.type ||
            a.prefix != b.prefix || a.favorited != b.favorited) return false;
        try { return SameSavedData(a, b); }
        catch { return false; }
    }

    public static bool CanStack(Item a, Item b)
    {
        if (a == null || b == null || a.IsAir || b.IsAir || a.type != b.type ||
            a.prefix != b.prefix || a.favorited != b.favorited || a.maxStack <= 1 || b.maxStack <= 1)
            return false;
        try
        {
            if (!ItemLoader.CanStack(a, b)) return false;
            return SameSavedData(a, b);
        }
        catch
        {
            // A modded item's stack hook or serializer failing must never merge potentially distinct data.
            return false;
        }
    }

    private static bool SameSavedData(Item a, Item b)
    {
        Item left = a.Clone();
        Item right = b.Clone();
        left.stack = right.stack = 1;
        left.favorited = right.favorited = false;
        using MemoryStream leftStream = new();
        using MemoryStream rightStream = new();
        TagIO.ToStream(ItemIO.Save(left), leftStream, false);
        TagIO.ToStream(ItemIO.Save(right), rightStream, false);
        return leftStream.ToArray().SequenceEqual(rightStream.ToArray());
    }
}
