# Battle Boosts

A mod for Mount & Blade II: Bannerlord. Army generals and formation captains boost their troops in battle for a short time, and the AI does it too. There are six boosts: Attack Damage, Attack Speed, Defence, Movement Speed, Morale and Health Regeneration. Leadership, troop skills and personality traits decide how strong they are.

The mod saves nothing, so it can be added or removed anytime.

- **Download:** [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/12218)
- **Game version:** 1.5.7
- **Required:** [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006), [UIExtenderEx](https://www.nexusmods.com/mountandblade2bannerlord/mods/2102)
- **Optional:** [Mod Configuration Menu](https://www.nexusmods.com/mountandblade2bannerlord/mods/612), for changing the settings in game

## Features

All features, with their settings and source files, are listed in [FEATURES.md](FEATURES.md).

## Building

Create a file `supported-game-versions.txt` one folder above this one, with the single line `v1.5.7`. Then:

```
dotnet build BattleBoosts.csproj -c Release
```

## License

All rights reserved, see [LICENSE.md](_Module/LICENSE.md).
