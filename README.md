# Sc2Oracle
Random number generator from StartCraft 2 game.
Has implementation for `fixed` and next random-related functions from the game:

- `void GameSetSeed(int seed)`
- `int RandomInt(int min, int max)`
- `fixed RandomFixed(fixed min, fixed max)`
- `fixed RandomPercent()`
- `fixed RandomAngle()`
- `Point RegionRandomPoint(Region region)`

## Useful references
- https://sc2mapster.fandom.com/wiki/Language_Overview
- https://mapster.talv.space/galaxy/reference#math-random
- https://s2editor-guides.readthedocs.io