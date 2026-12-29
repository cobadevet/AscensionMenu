# Compatibility and testing

| Ascension Sandbox for Windows x64 | Ascension Menu |
| --- | --- |
| 0.14.14 | [1.1.1 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.1.1) · [1.1.0 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.1.0) · [1.0.9 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.9) |
| 0.14.13 | [1.0.8 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.8) |
| 0.14.11 | [1.0.7 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.7) |
| 0.14.9 | [1.0.5 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.5) |
| 0.14.8 | [1.0.2 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.2) |

The installer requires the x64 .NET 10 Runtime. Each version checks the exact game files before patching. Keep the original files and installation records with their own version. Other builds and combinations with DLL mods are unverified.

## 1.1.1 on game 0.14.14

Windows standalone passed 1,052 checks across eight scenarios at 1280 × 720. Restore reproduced both original DLL hashes. Meridian 0.3.5 passed 523 checks across four scenarios with Heaven Defier disabled. Counts include repeated checks. Coverage includes template round trips, all 13 intent categories, weapon slots, spawning a four-arm character and reloading world and personal changes. Not every combination of traits, old saves or combat outcomes was tested.

Both Android editions updated in place from 1.1.0 on a Galaxy S23 Ultra. Each loaded an existing journey and opened Hybrid Lab and Weapon Mastery. Mobile testing covered navigation only. The Meridian button can overlap controls. Other devices and combinations with Heaven Defier remain unverified.

## 1.1.0 on game 0.14.14

Windows standalone passed 912 checks in seven completed runs at 1280 × 720. The first Jiangshi run timed out before assertions and passed on retry. Restore reproduced both original DLL hashes. Meridian 0.3.5 passed 395 checks in three runs with Heaven Defier disabled. Totals include repeated checks. Tests included NPC settings, growth, injury protection and save round trips for Blood Ginseng and Cloud Bamboo Wood. They did not cover every political outcome, transformation, shared art or old save.

Both Android editions updated in place from 1.0.9 on a Galaxy S23 Ultra. Each loaded a previous journey. Both displayed the NPC difficulty editor. On Bridge the floating Meridian button can overlap the right side of the controls. No save edits were attempted. Other devices, key recovery and combinations with Heaven Defier remain unverified.

## 1.0.9 on game 0.14.14

Windows standalone passed 781 checks in six in-game runs at 1280 × 720, including separate journeys as a Beast, Ghost, Artifact Spirit and Jiangshi. Restoring the installation reproduced both original DLL hashes. Meridian 0.3.5 passed another 264 checks across two runs with Heaven Defier disabled. Counts include repeated checks. Flower, Moss, Pod and Seed remained distinct after a save round trip.

On a Galaxy S23 Ultra, both Android editions updated over 1.0.8, loaded an existing journey and displayed the Herb Family picker. No items were added to those saves. Other phones, full save migration, key recovery and simultaneous use with Heaven Defier remain unverified.

## 1.0.7 on game 0.14.11

Six standalone runs in the Windows game passed 804 checks, including repeated startup and regression checks. Each run exercised a different subset.

| Display | Focus | Checks passed |
| --- | --- | ---: |
| 1280 × 720 windowed | Layout and bulk inventory | 119 |
| 1366 × 768 windowed | New tools, nine forge types, event selection, custom gifts and save round trips | 183 |
| 1600 × 900 windowed | Martial paths, creation, crafting and hover help | 130 |
| 1920 × 1080 windowed | Pill Management | 134 |
| 2560 × 1440 windowed | Layout | 119 |
| 2560 × 1600 fullscreen | Layout | 119 |

Tested an upgrade from 1.0.6 on a separate game copy. The patch preserved the settings file, restored the original assembly hashes on removal and reproduced the tested hashes after reinstalling.

The combined installation passed 136 checks at 1600 × 900 with Meridian 0.3.3, Companion 1.0.7 and Heaven Defier disabled. The loader registered the Companion and the game ran the pill regression suite.

These checks do not cover every save, option combination, screen configuration or mod interaction. They are not an FPS benchmark.

## 1.0.6 on game 0.14.11

Windows x64, windowed. In-game checks covered martial progression, gifts, custom materials, save round-trips and tooltip text at 1280 × 720, Pill Management at 1920 × 1080 and market tools at 1600 × 900. A combined install with Meridian 0.3.3 and Companion 1.0.6 passed the pill suite at 1600 × 900 with Heaven Defier disabled. The combined installation passed 136 checks at 1600 × 900 with Meridian 0.3.3, Companion 1.0.7 and Heaven Defier disabled. The loader registered the Companion and the game ran the pill regression suite.

These checks do not cover every control or display mode.

## 1.0.5 on game 0.14.9

- Six automated in-game scenarios recorded 725 passing checks including repeats. Pill Management ran at 1280×720 and 1920×1080. Quick Menu ran at 1366×768, recovery and buffs at 1600×900, the previous feature suite at 1920×1080 and profiles at 2560×1440. All runs were windowed.
- Checks covered independent switches, mixed effects, grade separation, repeated use, NPC isolation, save serialization, clearing, Quick Menu actions and search. In the base game, Immortal Conversion alone did not add a dose. A mixed pill with Foundation Repair did.
- Verified the archive manifest, upgrade from 1.0.4 after restore, restoration of both original DLLs and reinstall. Three scenarios ran from the extracted archive. Meridian combinations, fullscreen and performance benchmarks were not retested for this release.

- Separately tested merging the v1.0.5 ZIP directly over v1.0.4 on 0.14.9. The original DLLs, settings, character preset, build and cheat profile retained their hashes. All three deployed DLLs matched the restore-first installation. The 1366×768 pill run passed 134 checks and Restore returned both game DLLs to their original hashes.

### Meridian Companion 1.0.5 Preview

A separate combined installation ran on game 0.14.9 with Meridian 0.3.3, the full 1.0.5 editor and Heaven Defier disabled. An automated 1600×900 in-game run passed 136 checks including the two Companion switches and both clearing actions. These results apply to the combined setup.

## 1.0.4 on game 0.14.9

- Installed 1.0.3 on a fresh copy, restored the game, installed the 1.0.4 release ZIP, restored and reinstalled. Both restores reproduced both original DLL hashes. All three deployed DLLs matched the tested build.
- Ten automated in-game scenarios recorded 1,309 passing checks including repeats. Windowed runs used 1280×720, 1366×768, 1600×900, 1920×1080 and 2560×1440. Fullscreen ran at 2560×1600. Different scenarios exercised different sizes.
- New checks covered secret protection, mourning, occasion quality, the Dao queue, avatar realm sync, recruitment timing, house rules and persistence. Separate runs exercised 1,000 page changes, 100 searches, 100 toggle pairs and 200 simulated years with reloads every ten years.
- A separate .NET 10 simulation check loaded copies of one save and three world files, serialized them and advanced the save one month. It checked disclosure, discussion gains, recruitment speed, helper inactivity, gifts, mourning prevention, excluded guests, event trouble and consort limits.
- A short 1,200-frame creation-screen run at 1366×768 sampled peak working sets of 472 MiB for the base game, 479 MiB for 1.0.3 and 478 MiB for 1.0.4. CPU time was 12.20, 13.80 and 13.97 seconds respectively. Single runs include startup and do not predict performance in large worlds.
- Coverage is selective. Rare social outcomes, every role and invitation combination, and every resolution with every tool have not been tested.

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
