# Phase 3 repair notes

## Changes
- Corrected the order of the storage merge operation: update destination/source stack counts first, then invoke `ItemLoader.OnStack`.
- Made filter controls wrap to fit the available panel width.
- Made action controls use a responsive one-row/fallback two-row layout.
- Reflow controls after screen-size changes.
- Shortened the visible storage preview on narrow screens to reduce clipping.
- Corrected README and validation notes so they do not imply compile or runtime verification.

## Preserved
- All existing gameplay/UI assets, imported upstream asset archive, source files, manifest, and third-party notices.
- No repo commit or push.
- No BunnyLoader build or runtime test.
