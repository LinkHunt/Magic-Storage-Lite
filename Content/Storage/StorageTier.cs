namespace MagicStorageLite.Content.Storage;

public enum StorageTier
{
    Basic,
    Demonite,
    Crimtane,
    Hellstone,
    Hallowed,
    BlueChlorophyte,
    Luminite,
    Terra
}

public static class StorageTierInfo
{
    public static int Capacity(StorageTier tier) => tier switch
    {
        StorageTier.Basic => 40,
        StorageTier.Demonite or StorageTier.Crimtane => 80,
        StorageTier.Hellstone => 120,
        StorageTier.Hallowed => 160,
        StorageTier.BlueChlorophyte => 240,
        StorageTier.Luminite => 320,
        StorageTier.Terra => 640,
        _ => 40
    };

    public static bool CanUpgrade(StorageTier from, StorageTier to) => from switch
    {
        StorageTier.Basic => to is StorageTier.Demonite or StorageTier.Crimtane,
        StorageTier.Demonite or StorageTier.Crimtane => to == StorageTier.Hellstone,
        StorageTier.Hellstone => to == StorageTier.Hallowed,
        StorageTier.Hallowed => to == StorageTier.BlueChlorophyte,
        StorageTier.BlueChlorophyte => to == StorageTier.Luminite,
        StorageTier.Luminite => to == StorageTier.Terra,
        _ => false
    };

    public static string DisplayName(StorageTier tier) => tier switch
    {
        StorageTier.Basic => "Basic",
        StorageTier.Demonite => "Demonite",
        StorageTier.Crimtane => "Crimtane",
        StorageTier.Hellstone => "Hellstone",
        StorageTier.Hallowed => "Hallowed",
        StorageTier.BlueChlorophyte => "Blue Chlorophyte",
        StorageTier.Luminite => "Luminite",
        StorageTier.Terra => "Terra",
        _ => "Unknown"
    };
}
