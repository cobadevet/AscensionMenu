# Ascension Menu 1.0.0

**Compatible with Ascension Sandbox 0.14.8 on Windows x64.** Requires the .NET 10 Runtime for Windows x64. The installer checks the game files and rejects unsupported builds.

Ascension Menu is an unofficial English-language mod for single-player journeys. Create a character without the usual point budget, combine multiple bloodlines and physiques, or edit your character and world during play. Start with **Essentials** for common actions and open **All Tools** for the full editor.

[Download v1.0.0 pre-release](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.0) · [Full installation and feature guide](Mod/README.md)

## What you can do

| Area | Examples |
| --- | --- |
| Character creation | Customize spirit roots, lock attributes before rerolling and save up to five templates. |
| Character editing | Preview stat changes, copy attributes and adjust bloodlines or physiques. |
| Cultivation and powers | Change realm and stage, edit Dao concepts and adjust cultivation speed. |
| Combat | Scale damage and defense, enable infinite Qi or remove cooldowns. |
| Inventory and crafting | Spawn items, edit stacks in bulk, repair gear and create techniques. |
| NPCs and relationships | Inspect belongings, edit trust and opinion, heal NPCs or bring them to you. |
| Travel and world | Save named waypoints, return to a previous location and advance time. |
| Cheats and automation | Pause overrides, lock attributes monthly and automate healing or repairs. |
| Builds and recovery | Save builds and cheat profiles, undo supported edits and restore snapshots to empty slots. |
| Interface | Pin frequent actions, choose a theme and choose 4, 6, 8 or 12 Quick Menu buttons. |

![Essentials at 2560×1600](overview.png)

## Quick start

1. **Install.** Back up your saves and close the game. Download the Windows ZIP from the release page. If upgrading, run the old `Mod/Restore.cmd` first and keep `Mod/Original`. Extract the `Mod` folder beside `AscensionSandbox.exe`, run `Mod/Install.cmd` and launch the game normally.
2. **Create a character or load a save.** For a new character, choose point-buy creation and press **F1**. Select your attributes, gifts and roots, then click **Apply**. For an existing character, go straight to the next step.
3. **Make your first edit.** Close any game dialogs and press **Insert**. Choose **Backup**, open **Character**, change an attribute such as Luck, review the difference and click **Apply Attributes**. Switches take effect immediately.
4. **Set up shortcuts.** Press **Ctrl + F** to find a tool. Right-click a supported action to pin it to Home. In **Settings**, choose your Quick Menu actions and click **Apply Controls**. Press **Shift + F2** during play to open them. Upgrades from v0.9 may retain **F2**.
5. **Undo or recover.** Use **Ctrl + Z** and **Ctrl + Y** inside the editor for supported build edits. Inventory, currency and world changes require a backup. To recover a compatible snapshot, open **All Tools → System → Archives**, select a snapshot and press **Restore to Empty Slot** twice, then load that slot through the game.

## Download verification

The installer modifies two local game assemblies. The ZIP includes the mod source and patcher. It contains no game DLLs or saves.

**[VirusTotal report for the Windows ZIP](https://www.virustotal.com/gui/file/9e748cf59f282637cc0fdd854eb9f2480d1b0530d130f904b7eb920652eb0691)** · 0 of 67 vendors flagged the archive at upload. Webroot reported **Undetected**. Results can change.

## Test coverage and limits

Automated in-game scenarios passed at 1280×720, 1366×768, 1600×900, 1920×1080, 1920×1200 and 2560×1440 in a window, plus 2560×1600 fullscreen at 144 DPI. Windows limited larger windows. Native 3440×1440, 4K, other DPI settings and live display changes remain unverified. Recovery was exercised with isolated files. The tests do not cover every page or combination.

Direct hotkeys use F3–F12 with a shared modifier. NPC stat copying does not clone a full build. Build history excludes currency, inventory and world changes. Some editors need reopening after edits.

![Quick Menu at 1280×720](quick.png)

## Troubleshooting

If the menu will not open, finish saving, close dialogs and try Insert. If installation rejects an unknown build, check the game version and other installed DLL mods. Use Mod/Restore.cmd to uninstall before a game update. Settings can export a local diagnostic report.
