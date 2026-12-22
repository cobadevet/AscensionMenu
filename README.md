# Ascension Menu 1.0.1

**Compatible with Ascension Sandbox 0.14.8 on Windows x64.** Requires the .NET 10 Runtime for Windows x64. The installer checks the game files and rejects unsupported builds.

Ascension Menu is an unofficial English-language mod for single-player journeys. Create a character without the usual point budget, combine multiple bloodlines and physiques, or edit your character and world during play. Start with **Essentials** for common actions and open **All Tools** for the full editor.

[Download v1.0.1 Stable](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.1) · [Full installation and feature guide](Mod/README.md)

## Controls and navigation

| Control | Action |
| --- | --- |
| **F1** | Open the character editor on the point-buy screen. |
| **Insert** | Open the in-game menu. Fresh installs start on **Essentials**. |
| **Shift + F2** | Open Quick Menu. Upgrades may retain **F2**. |
| **Ctrl + F** | Search the open editor. Press **Enter** to open the selected page. |
| **Ctrl + Z / Ctrl + Y** | Undo or redo supported build edits in the editor while outside text fields. |

Start with **Essentials** for common actions. Open **All Tools** to browse by category or use the star to find favorite pages. Right-click a supported action to pin it to Home. **Shift + right-click** adds it to an empty Quick Menu slot.

For undo and redo, open **Build History** if the shortcuts do not respond. Inventory, currency and world changes require a separate backup.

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

[Changes](CHANGELOG.md) · [Compatibility and testing](COMPATIBILITY.md) · [Troubleshooting](TROUBLESHOOTING.md)

![Essentials at 1280×720](overview.png)

## Quick start

1. **Install.** Back up your saves and close the game. Download the Windows ZIP from the release page. If upgrading, run the old `Mod/Restore.cmd` first and keep `Mod/Original`. Extract the `Mod` folder beside `AscensionSandbox.exe`, run `Mod/Install.cmd` and launch the game normally.
2. **Create a character or load a save.** For a new character, choose point-buy creation and press **F1**. Select your attributes, gifts and roots, then click **Apply**. For an existing character, go straight to the next step.
3. **Make your first edit.** Close any game dialogs and press **Insert**. Choose **Backup**, open **Character**, change an attribute such as Luck, review the difference and click **Apply Attributes**. Switches take effect immediately.
4. **Set up shortcuts.** Press **Ctrl + F** to find a tool. Right-click a supported action to pin it to Home. In **Settings**, choose your Quick Menu actions and click **Apply Controls**. Press **Shift + F2** during play to open them. Upgrades from v0.9 may retain **F2**.
5. **Undo or recover.** Use **Ctrl + Z** and **Ctrl + Y** inside the editor for supported build edits. Inventory, currency and world changes require a backup. To recover a compatible snapshot, open **All Tools → System → Archives**, choose a snapshot, select **Restore to Empty Slot** and confirm, then load that slot through the game.

## Download verification

The installer modifies two local game assemblies. The ZIP includes the mod source and patcher. It contains no game DLLs or saves.

**[VirusTotal report for the Windows ZIP](https://www.virustotal.com/gui/file/170680ee422172676c59880c4c805b1c874ee31708d1618613e16c96ae5929bf)** · 0 of 68 vendors flagged the archive at upload. Webroot reported **Undetected**. Results can change.

## Test coverage and limits

Automated in-game scenarios passed at 1280×720, 1366×768, 1600×900, 1920×1080, 1920×1200 and 2560×1440 in a window, plus 2560×1600 fullscreen at 144 DPI. Windows limited larger windows. Native 3440×1440, 4K, other DPI settings and live display changes remain unverified. Recovery was exercised with isolated files. The tests do not cover every page or combination.

Assign keys to supported actions in Settings. Check for conflicts with game controls. NPC build copying excludes identity and inventory. Build history excludes currency, inventory and world changes. Some editors need reopening after edits.

![Quick Menu at 1280×720](quick.png)

## Troubleshooting

If the menu will not open, finish saving, close dialogs and try Insert. If installation rejects an unknown build, check the game version and other installed DLL mods. Use Mod/Restore.cmd to uninstall before a game update. Settings can export a local diagnostic report.
