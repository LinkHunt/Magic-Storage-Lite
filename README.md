# Magic Storage Lite for BunnyLoader C#

**Package:** Phase 3 implementation slice (source project; not compile-tested)

This is a new Lite implementation based on the supplied Magic Storage source and BunnyLoader ExampleMod C# API patterns. It is not a completed port and does not claim feature parity.

## Included in this slice

- BunnyLoader v3 manifest (`blVersion: 3`, game version 301720)
- Storage Heart, Storage Unit and Storage Connector placeable tiles/items
- Tile Entity persistence for Storage Unit contents using `ItemIO.Save/Load`
- Storage inventory with occupied-slot capacity semantics, safe multi-stack consumption, strict serialized item-data matching and post-transfer item stack hooks
- Tier enum and capacity table: Basic 40, Demonite/Crimtane 80, Hellstone 120, Hallowed 160, Blue Chlorophyte 240, Luminite 320, Terra 640
- Correct upgrade branches and a preservation-safe `TryUpgrade` method
- Single-player orthogonal network scan through adjacent Storage Units and Connectors
- Deposit-all-inventory and withdraw-first-stack actions
- Storage Access block that opens a connected Heart network
- Crafting Access block with a persistent station list (45 unique station types per access)
- Store/withdraw station actions in the Stations tab
- Storage Unit upgrade items and in-world right-click upgrade interaction
- Empty upgraded units drop the base unit plus the upgrade tokens needed to reconstruct their tier; non-empty units cannot be mined or exploded
- Upgrade paths Basic -> Demonite/Crimtane -> Hellstone -> Hallowed -> Blue Chlorophyte -> Luminite -> Terra
- Upgrade recipes for Demonite, Crimtane, Hellstone, Hallowed, Blue Chlorophyte and Luminite based on upstream Magic Storage
- Vanilla recipe-group ingredient resolution, explicit rejection of conditional recipes that Lite cannot simulate, and rollback-protected single-player ingredient consumption
- Craft-first-available action and craftable recipe count in the Crafting tab
- One UI window with separate Storage / Crafting / Stations tabs
- Responsive panel sizing and reflowing filter/sort/action rows for narrow phone screens

## Not implemented yet

- Text-entry search and individual recipe browser/selection (the search artwork is included, but the input widget is deferred until its BunnyLoader API is verified)
- Exact feature parity with Magic Storage's custom cross-mod StorageAggregator callbacks
- Full original multi-tile framing, connector graphics and asset integration
- Recipe conditions, biome/environment requirements, recursive crafting, decrafting and shimmer
- Exact output item data/prefix propagation for all recipe types
- Multiplayer synchronization

## Important correctness notes

- Inventory stacking requires matching type, prefix, favorite state, successful `ItemLoader.CanStack`, and identical serialized `ItemIO` data. The `OnStack` hook is called after stack counts are transferred. This is deliberately conservative; arbitrary modded items still need compatibility testing.
- Crafting currently supports direct ingredients, vanilla recipe groups and required tile stations. Recipe conditions, biome/environment checks, recursive crafting, decrafting and shimmer are excluded.
- The Craft button crafts the first available supported recipe in the vanilla recipe list. It is a functional proof-of-flow, not the final searchable recipe browser.
- Storage filters and action buttons reflow based on panel width. On narrow screens the item preview list is shortened to reduce clipping; a searchable, individually selectable item list is still future work.
- The Terra upgrade recipe uses a vanilla Diamond as a Lite substitute for the upstream mod's internal Radiant Jewel / AnyDiamond group. This is an intentional deviation and is called out rather than pretending the original dependency exists.
- Recipe outputs are spawned by output type and stack. Complex custom output data/prefixes need a later output adapter.
- This slice is single-player only. Interactive storage access and upgrades are disabled outside single-player; no multiplayer packets or authority validation are implemented.

## Asset integration

This fixed package bundles the 17 gameplay PNGs and all 41 upstream UI artwork PNGs. Filter and sort icons are wired into the Storage tab. The search bar artwork is included, but a working text-entry field and recipe browser are not claimed yet. Tile and item textures are stored separately because upstream uses duplicate names in different folders.

Keep the upstream Magic Storage MIT license and attribution with redistributed assets. The project includes the license notice in `ThirdPartyNotices/`.

## Install / test

1. Create/open a C# mod in BunnyLoader Editor.
2. Replace its generated source with the contents of this folder, preserving `manifest.json` at the mod root.
3. Compile in BunnyLoader Editor.
4. Test a Heart with Units, Connectors, Storage Access and Crafting Access in a disposable world.
5. Verify deposit/withdraw, upgrade path preservation, station persistence, crafting ingredient consumption, network split/reconnect, and item counts before using in a real world.

No compile/build was run while preparing this package. The API patterns were taken from the supplied ExampleMod C# archive, but the exact installed BunnyLoader build must still validate them.
