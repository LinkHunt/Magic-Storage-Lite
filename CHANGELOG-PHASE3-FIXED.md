# Phase 3 Fixed - repair notes

## Fixed
- Storage stack merging now checks prefix, favorite state, ModItem/GlobalItem stack hooks, and serialized ItemIO data; merge hooks are invoked after transfer.
- Loading splits over-sized stacks and preserves overflow entries instead of silently dropping saved items.
- Storage consumption spans multiple stacks and multiple units; crafting plans snapshot and restore inventories if a consumption step fails.
- Withdraw supports matching an item sample so different prefixes/custom data are not accidentally merged.
- Upgrade root branch is validated and retained through later tiers.
- Recipe conditions are rejected because Lite does not yet simulate biome/time/progression/custom conditions.
- Recipe output is cloned before spawning.
- Storage UI has original image-backed filter and sort controls, plus working category filters and sort modes.
- All 41 upstream UI PNGs are bundled, alongside 17 gameplay textures.

## Still not claimed
- No compile/build/runtime test was run.
- Multiplayer remains excluded.
- Text-entry search, recipe selection/browser, recipe callbacks/custom consumption logic, recursive crafting, decrafting/shimmer and exact upstream cross-mod aggregators remain future work.
- Storage graph uses orthogonal adjacency and is a Lite simplification, not the complete upstream connector graph behavior.
