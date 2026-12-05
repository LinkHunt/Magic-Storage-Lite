# Phase 3 changes

Continued from the Phase 2 archive rather than recreating the project.

## Implemented in source

- Added Storage Access tile/item and graph lookup from access block to its connected Heart.
- Added Crafting Access tile/item and a 45-slot unique-station store with Tile Entity save/load.
- Extended network traversal so Storage Access and Crafting Access can be part of the component chain.
- Added station store/take actions to the Stations tab.
- Added upgrade tokens for Demonite, Crimtane, Hellstone, Hallowed, Blue Chlorophyte, Luminite and Terra.
- Added right-click upgrade application to placed Storage Units, preserving contents and recording the original Demonite/Crimtane branch.
- Prevented mining/explosion of non-empty Storage Units and Crafting Access blocks.
- Empty upgraded Storage Units return the base unit and the upgrade tokens required to reconstruct their tier.
- Added direct-ingredient + vanilla recipe-group planning, required-tile station checks, craftable count and a craft-first-available action.
- Added original tile/item texture path mapping and an exact manual asset manifest.
- Optimized deposit-all and recipe inventory scans to snapshot connected storage once per operation.

## Known limitations

- Not compiled or run in BunnyLoader. Compile/test in BL Editor is still required.
- Single-player only. Interactive access/upgrades are disabled outside single-player.
- Inventory stacking still uses the Phase 2 conservative type/prefix/favorite comparison.
- Crafting does not evaluate recipe conditions/biomes/environment, does not recursively craft, and does not support decrafting or shimmer.
- Craft UI is a proof-of-flow: it crafts the first available recipe in recipe-list order, not a selected/searchable recipe.
- Recipe output is spawned by type and stack; unusual output prefix/custom data is not preserved.
- Terra upgrade uses Diamond as a vanilla Lite substitute for the upstream internal Radiant Jewel / AnyDiamond group.
- UI search/filter/sort and per-row withdrawal are not implemented yet.
- Original multi-tile dimensions/framing/connector art behavior is simplified to 1x1 tiles.
