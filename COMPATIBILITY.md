# Compatibility and testing

Ascension Menu 1.0.1 supports Ascension Sandbox 0.14.8 on Windows x64. The installer requires .NET 10 Runtime x64. Other builds and combinations with DLL mods are unverified.

| Mode | Tested sizes at 144 DPI |
| --- | --- |
| Windowed | 1280x720, 1366x768, 1600x900, 1920x1080, 1920x1200, 2560x1440 |
| Fullscreen | 2560x1600 |

Different scenarios ran at each size. Native 4K, ultrawide and live monitor changes remain unverified. Tests included creation, stacked traits, Golden Core, 25 undo and redo steps, repeated navigation and a 100-year simulation with ten serialization round trips on a separate world copy. Recovery tests used isolated files.

A single 1366x768 run per version sampled the whole game from startup through opening the menu. Peak sampled working set was 1084 MiB on 1.0.0 and 923 MiB on 1.0.1. Run times varied. These figures include the game and cannot predict FPS or isolate mod memory.

## Game updates

Restore the original files before updating. If the game already updated, verify files through the distributor and wait for a compatible release. Never copy old DLLs over a new build.

For maintainers, verify both original assembly hashes and patch targets in Mod/Patch, rebuild against the new game, then repeat installation, restoration, creation, gameplay and save round trips on separate copies before adding support.
