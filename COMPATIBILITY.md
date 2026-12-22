# Compatibility and testing

| Ascension Sandbox for Windows x64 | Ascension Menu |
| --- | --- |
| 0.14.9 | [1.0.3 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.3) |
| 0.14.8 | [1.0.2 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.2) |

The installer requires the x64 .NET 10 Runtime. Each version checks the exact game files before patching. Keep the original files and installation records with their own version. Other builds and combinations with DLL mods are unverified.

## 1.0.3 on game 0.14.9

- Tested installation, removal and reinstallation from the packaged ZIP. Both restored assemblies matched their original SHA-256 hashes.
- In-game checks included point-buy creation, stacked gifts, the main menu, history shortcuts, character changes and snapshot export to an isolated slot. The archive test started with an empty folder.
- The final package was checked at 1600×900 and 1920×1080. Earlier compatibility checks also covered 1280×720, 1366×768 and 2560×1600 fullscreen before the archive refresh fix.
- Copies of a previous save and three world files passed a load and serialization check. A copy of the saved game advanced one month. Keep a backup of your own saves.
- The new build uses ReadyToRun. The patched assemblies run as managed code, which can add compilation time on first use. We have no performance comparison for this version.

See the [1.0.2 test results](https://github.com/cobadevet/AscensionMenu/blob/v1.0.2/COMPATIBILITY.md) for the previous game build.

## After a game update

Restore original files before updating. If the game already updated, verify files through the distributor and wait for a compatible release. Never copy old DLLs over a new build.

For maintainers, verify both original assembly hashes and method signatures in Mod/Patch, rebuild against the new game and repeat installation, restore, creation, gameplay and save tests on independent copies before adding support.
