<div align="center">

# Ascension Menu

**An English-language character editor and in-game toolkit for Ascension Sandbox**

![Release](https://img.shields.io/badge/Stable-v1.0.2-b9904e?style=flat-square) ![Game](https://img.shields.io/badge/Ascension_Sandbox-0.14.8-436857?style=flat-square) ![Platform](https://img.shields.io/badge/Windows-x64-395575?style=flat-square)

**[Download the Windows ZIP](https://github.com/cobadevet/AscensionMenu/releases/download/v1.0.2/AscensionMenu-1.0.2-win-x64.zip)** &nbsp; · &nbsp; [Release notes](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.2) &nbsp; · &nbsp; [VirusTotal report](https://www.virustotal.com/gui/file/af6935585ac21093562451a4a3d7fcfd28a23cd1a5a1b305863060f3d6d872eb)

</div>

Build a character without the usual point budget, combine gifts or adjust a running single-player journey. **Essentials** keeps common actions in reach. **All Tools** opens the complete editor.

[Install or update](#install-or-update) · [Controls](#controls-and-navigation) · [First edit](#your-first-edit) · [Features](#what-you-can-do) · [Screenshots](#screenshots) · [Verification](#download-verification) · [Help](#help-and-recovery)

## Install or update

**Supported build** · Ascension Sandbox **0.14.8** on **Windows x64**. The installer uses the [Microsoft .NET 10 Runtime for Windows x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). No SDK is needed to play.

1. Back up your saves and close the game. Download **AscensionMenu-1.0.2-win-x64.zip** from the link above. GitHub's automatic source archives are for developers.
2. **Upgrading?** Run the previous `Mod/Restore.cmd` first, copy the old Mod folder for safekeeping and preserve `Mod/Original`.
3. Extract the ZIP into the game directory. Check that `Mod` and `AscensionSandbox.exe` sit side by side. Merge the folder when upgrading.
4. Run `Mod/Install.cmd` and wait for **Installed** followed by a hash. Start the game normally.

## Controls and navigation

| Control | Action |
| :--- | :--- |
| <kbd>F1</kbd> | Open the character editor on the point-buy screen. |
| <kbd>Insert</kbd> | Open or close the main menu during play. Fresh installs start on **Essentials**. |
| <kbd>Shift</kbd> + <kbd>F2</kbd> | Open Quick Menu. Upgrades can retain plain **F2**. |
| <kbd>Ctrl</kbd> + <kbd>F</kbd> | Search the editor. Press **Enter** to open the selected result. |
| <kbd>Ctrl</kbd> + <kbd>Z</kbd> / <kbd>Y</kbd> | Undo or redo a supported build edit outside text fields. Reopen the editor after each restore. |
| Right-click | Pin a supported action to Home. |
| Shift + right-click | Add a supported action to an empty Quick Menu slot. |
| <kbd>Esc</kbd> | Close the in-game menu. |

Use **All Tools** to browse categories. Star a page to find it under **Favorites**. Open **System → Settings → Controls and keyboard shortcuts** to review bindings. Drag Quick Menu buttons to swap them or double-click the title to center the panel.

## Your first edit

1. Choose **point-buy** during character creation and press **F1**. Lock the attributes you want to keep, choose **Roll Unlocked** and expand **Live preview**. Pick gifts and press **Apply**. For an existing save, skip this step.
2. Close any game dialogs. Press **Insert** and choose **Backup** before editing. Open **Character**, change Luck and check the before-and-after values. **Discard Changes** returns to current values. **Reset to Original** stages the values from when the editor opened.
3. Click **Apply Attributes** to commit. To try a temporary override, search for **Auto Heal** and turn it on. Check **Active Cheats** to turn it off again.
4. Save to a separate slot. Build history excludes inventory, money, NPCs and world changes. For those changes, use an independent save or **All Tools → System → Archives → Restore to Empty Slot** and load that slot from the game.

![Essentials at 1280 × 720 with shortcuts and recent actions](overview.png)

## What you can do

| Area | Examples |
| :--- | :--- |
| Character creation | Ignore the point budget, roll unlocked stats, set root affinities, stack bloodlines and physiques, and preview gift bonuses. |
| Character | Compare attributes, discard pending edits, apply protection and treat bleeding, blood loss or injuries. |
| Cultivation and powers | Edit realms, stages, Dao concepts and Golden Core quality. |
| Combat | Scale damage and defense, enable infinite Qi, remove cooldowns or adjust Dharma XP and Weapon Body training. |
| Items and crafting | Spawn items, filter stacks by type and quality, compare gear, repair equipped items and multiply stackable craft output. |
| NPCs and relationships | Edit trust and opinion, copy builds, prevent aging for a chosen NPC or protect favorites. |
| Travel and world | Search destinations, name ten waypoints, revisit previous locations and advance time. |
| Automation | Schedule monthly care, maintain resources, adjust learning and travel rates or pause rules. |
| Active Cheats | Filter active changes, select several overrides, reset them or jump to related pages. |
| Builds and profiles | Compare profiles, selectively load switches, rates or rules, and undo up to 25 supported build edits. |
| Recovery | Create a snapshot, verify it and restore compatible data to an empty slot. |
| Interface | Choose a theme, remap supported actions and arrange 4, 6, 8 or 12 Quick Menu buttons. |

<details>
<summary><strong>Explore the changes in v1.0.2</strong></summary>

- **Creation** projects the seven starting attributes from the selected gifts and lists root affinities separately. Exact mode overrides ordinary starting bonuses. Stacked builds use the entered values as a base. Journey events, equipment and later effects can change the result.
- **Character** groups status recovery, attribute resets and combined protection edits behind optional sections. The timer switch applies to active Insight and Immortal pills. Undo covers the build portion of a combined edit.
- **Player → Automation → More rates** adjusts positive opinion toward your character, Dharma XP, Weapon Body training and stackable crafting output. Native limits still apply. Material discovery, combat material loot, gathering yield and art learning have separate controls.
- **NPCs** can keep their age at the monthly tick. This rule uses the selected NPC's ID and stays out of exported cheat profiles. Favorite protection guards the normal Kill routine. It cannot revive dead characters or guarantee survival through every scripted event.
- **Inventory** adds equipped repair, material stack actions and filters. **Teleport** offers ten named slots and an alphabetical list of saved destinations.
- **Profiles** previews differences. Save into a free slot or confirm Overwrite Profile. Loading replaces the selected categories. Quality of Life, Fast Progression and Sandbox are optional starting points.
- **Active Cheats** highlights modified rates, supports group resets and opens related pages where a match is available. Settings includes a shortcut reference and layout reset.


</details>

## Screenshots

<details>
<summary><strong>Quick Menu · 1280 × 720</strong></summary>

![Quick Menu during play](quick.png)

</details>

<details>
<summary><strong>Active Cheats · 2560 × 1600 fullscreen</strong></summary>

![Active Cheats and override controls](active.png)

</details>

## Download verification

The installer uses Mono.Cecil to patch two local game assemblies. The release contains the mod, its source, the installer and a file manifest. Game assemblies and player saves are excluded.

**[VirusTotal analysis of the release ZIP](https://www.virustotal.com/gui/file/af6935585ac21093562451a4a3d7fcfd28a23cd1a5a1b305863060f3d6d872eb)** · At upload, **0 of 41** reporting vendors flagged the ZIP. Webroot reported **Undetected**. Another 25 timed out, six could not process the format and two returned errors. Results can change. The report covers this archive. Extracted files have separate hashes.

<details>
<summary><strong>Compare your ZIP with the scanned file</strong></summary>

Run this command in PowerShell from your download folder.

```powershell
Get-FileHash .\AscensionMenu-1.0.2-win-x64.zip -Algorithm SHA256
```

Expected SHA-256

```text
af6935585ac21093562451a4a3d7fcfd28a23cd1a5a1b305863060f3d6d872eb
```

</details>

## Help and recovery

- **Menu missing?** Close dialogs, wait for saving to finish and press **Insert** outside a text field. Try **F2** for Quick Menu if you upgraded.
- **Want to uninstall?** Close the game, run `Mod/Restore.cmd` and wait for confirmation. This restores the assemblies. Changes already saved in the game persist.
- **Game updated?** Check [compatibility and test coverage](COMPATIBILITY.md) before reinstalling. The installer rejects unknown game files.
- **Found a bug?** [Open an issue](https://github.com/cobadevet/AscensionMenu/issues/new/choose) with the game and mod versions, display mode and steps to reproduce it. Remove personal paths from logs.

[Full guide](Mod/README.md) · [Changelog](CHANGELOG.md) · [Troubleshooting](TROUBLESHOOTING.md) · [Back to top](#ascension-menu)

*Unofficial single-player mod by cobadevet. Ascension Sandbox is required.*
