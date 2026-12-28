# Ascension Menu for Meridian · PC 1.0.9 and Android Bridge 1.0.9 Preview

**Game 0.14.14 • Meridian 0.3.5 • Single player**

Use one installation method per game directory. The [Windows standalone](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.9) and [Android standalone](../Mobile/README.md) remain independent.

## Material Families

Open **Inventory → Items → Custom Material Maker** and set **Type → Herb**. Choose **Herb Family** to add a family name to your material. For example, naming a herb *Moonrise* and choosing *Moss* gives *Moonrise Moss*. Leave it on **Default** to keep the old naming rules. The family is part of the saved name. It does not change the grade or aspects, and choosing Seed does not make a plantable seed.

## Windows

[Download the PC ZIP](https://github.com/cobadevet/AscensionMenu/releases/download/meridian-v1.0.9/AscensionMenu-Meridian-1.0.9.zip) · [VirusTotal 0/68](https://www.virustotal.com/gui/file/273694bd7ce76c8379ae1e1ba2c18e9e62bbe6cd6ea87b22d14c6f7660879b07)

1. Close the game and back up your saves, mod settings and original game folder. Use a clean Windows x64 copy. If you previously stacked Meridian over the standalone editor, uninstall Meridian first and run the old Mod/Restore.cmd, or start in a fresh directory.
2. Install or repair [Meridian 0.3.5](https://github.com/Saugataga/Meridian-manager/releases/tag/v0.3.5). Disable Heaven Defier. Its combat changes can conflict with this editor.
3. If Browse still shows the old version, use **Install from .zip** with **AscensionMenu-Meridian-1.0.9.zip**. Check the version before accepting an update. This replaces the Companion under the same ID. No inner ZIP or separate editor install is needed.
4. Run Repair if prompted. Press **F1** on point-buy, **Insert** during play or **Shift + F2** for Quick Menu. You can also open the editor from Meridian's Ascension page.

To turn off the editor, close the game, disable it in the Manager and repair. Launching with mods skipped can leave install-time changes in place. Do not manually remove DLLs from a patched installation.

## Android ARM64

Android sidebar labels now use size 21 at the default control size of 20. Taller rows give you more room to tap. Long names wrap within the same column. Open **AM → System** to see Active Cheats, Profiles and Settings. If you see only Essentials, tap **All Tools** first.

Update Bridge in place, reselect both APKs and install the rebuilt game over your existing Bridge copy.

[AscensionMenu-Bridge-1.0.9.apk](https://github.com/cobadevet/AscensionMenu/releases/tag/bridge-v1.0.9) ([VirusTotal 0/69](https://www.virustotal.com/gui/file/540e9bf9fffa235a0e95fffed0953664b3d0055b5a5b337f07212053cf1a72f7)) creates a separate game with Meridian and Ascension Menu. This is a dedicated integration. The stock Android loader's ZIP import does not apply our PC patcher. This build does not include Heaven Defier or import other mods.

1. Download **MeridianLoader.apk** from [Saugataga's 0.3.5 release](https://github.com/Saugataga/Meridian-manager/releases/tag/v0.3.5) and the original **0.14.14 ARM64 APK** from [itch.io](https://ascensionsandbox.itch.io/ascension-sandbox). Keep both APKs. Exact file hashes are checked.
2. Install and open **Ascension Menu Bridge**. If your installed game is older, tap Later first. Use **Select MeridianLoader.apk**, then **Choose original APK** for the game.
3. Tap **Install game copy**. Confirm in Android. If requested, allow installs for Bridge and tap again. You can revoke the permission afterward.
4. Launch **Ascension Sandbox (AM + Meridian)**. Use **Character Editor** during point-buy. Tap **AM** during play, hold for Quick Menu or drag to reposition. **Tabs** hides navigation. **Help** inspects controls. New profiles start with larger control text. Some desktop hints remain.

On a Galaxy S23 Ultra, both Android editions updated over 1.0.8, loaded an existing journey and displayed the Herb Family picker. No items were added to those saves. Other phones, full save migration, key recovery and simultaneous use with Heaven Defier remain unverified. The floating Meridian button can overlap controls on narrow screens.

Keep the Bridge installed for updates. Back up its signing key offline and keep it private. The key is unencrypted and does not contain saves. Update in place using the same key. The original game, standalone mobile game and Bridge game each have separate saves.

## Save compatibility

The editor keeps its original game properties for standalone compatibility. On Windows, eligible settings.json and build-*.json files in the game's Mod folder are copied once to Meridian/config/cobadevet.ascensionmenu without overwriting existing files. The Meridian page also offers a snapshot of additional hero modifier properties via ModData. It is not a full save backup. Save in a separate slot before restoring modifiers. Keep original saves and their .meridian.json files together. Saving with the patch disabled can discard custom properties. Full migration of old saves, items, other characters and custom builds is not guaranteed.

## Credits

[Saugataga](https://github.com/Saugataga/Meridian-manager) created Meridian and the APK packaging and startup code adapted here under the [MIT license](../Mobile/Core/Meridian/LICENSE). Bridge reads Meridian and Harmony from the official loader supplied by the player. [Mono.Cecil license](../Mobile/Core/CECIL-LICENSE.txt).
