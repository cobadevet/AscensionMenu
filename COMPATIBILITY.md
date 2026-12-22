# Compatibility and testing

Ascension Menu 1.0.2 supports **Ascension Sandbox 0.14.8** on **Windows x64**. Install the x64 .NET 10 Runtime for the installer. Other game builds and combinations with DLL mods are unverified.

## In-game coverage

| Mode | Sizes tested at 144 DPI |
| :--- | :--- |
| Windowed | 1280×720, 1366×768, 1600×900, 1920×1080, 1920×1200, 2560×1440 |
| Fullscreen | 2560×1600 |

Different scenarios ran at different sizes. Native 4K, ultrawide, other scaling settings and live monitor changes remain unverified. At small sizes, hover over shortened recent actions for the complete name.

- **Creation and character edits** covered preview rendering, stacked traits, template round trips, Golden Core, 25 undo and redo steps and keyboard history without opening Builds first.
- **Gameplay** covered positive opinion changes, targeted age maintenance, favorite protection, stopping bleeding and freezing and resuming the Insight pill timer. Tests called the combat training and output calculations directly. They did not exercise every recipe, fight or scripted death.
- **Persistence** covered 2,400 simulated months with 20 serialization round trips on a world copy. Snapshot recovery used isolated files. Always keep an independent save.
- **Navigation** covered 1,000 page changes, 100 searches and 100 pairs of toggles. Across 200 main menu and 200 Quick Menu open/close cycles, all 20 scene samples showed 195 nodes. Main menu construction averaged 189 ms. This measures construction time only.
- **Installation** covered a 1.0.1 restore and 1.0.2 upgrade, repeat install, byte comparison of restored assemblies and rejection of a modified unsupported assembly.

## Performance samples

Single runs on the same machine at 1366×768. Memory is the peak sampled working set of the entire game process. CPU time is cumulative across threads. Samples were taken about every 350 ms.

| Scenario | Game only | Menu 1.0.1 | Menu 1.0.2 |
| :--- | ---: | ---: | ---: |
| Startup, menu closed · peak MiB | 467 | 469 | 475 |
| Startup · CPU seconds | 6.08 | 6.34 | 6.11 |
| Startup · reported FPS | 165 | 165 | 165 |
| Creation through opening the editor · peak MiB | — | 923 | 924 |
| Creation through opening the editor · CPU seconds | — | 18.34 | 19.59 |
| Creation through opening the editor · elapsed seconds | — | 29.59 | 28.25 |

The short startup sample does not predict gameplay frame rates. The editor runs varied in duration and world state. These measurements cannot isolate mod overhead or establish an improvement across devices.

## After a game update

Restore original files before updating. If the game already updated, verify files through the distributor and wait for a compatible release. Never copy old DLLs over a new build.

For maintainers, verify both original assembly hashes and method signatures in Mod/Patch, rebuild against the new game and repeat installation, restore, creation, gameplay and save tests on independent copies before adding support.
