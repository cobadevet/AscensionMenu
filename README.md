<div align="center">

# Ascension Menu

**An English-language character editor and in-game toolkit for Ascension Sandbox**

![Release](https://img.shields.io/badge/Stable-v1.0.3-b9904e?style=flat-square) ![Game](https://img.shields.io/badge/Ascension_Sandbox-0.14.9-436857?style=flat-square) ![Platform](https://img.shields.io/badge/Windows-x64-395575?style=flat-square)

**[Download the Windows ZIP](https://github.com/cobadevet/AscensionMenu/releases/download/v1.0.3/AscensionMenu-1.0.3-win-x64.zip)** &nbsp; · &nbsp; [Release notes](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.3) &nbsp; · &nbsp; [VirusTotal report](https://www.virustotal.com/gui/file/7b2d2da00fcf7433a40c343070db0a21413a2e92f3f0b8cdbde702d6fb85aa5e)

</div>

Build a character without the usual point budget, combine gifts or adjust a running single-player journey. **Essentials** keeps common actions in reach. **All Tools** opens the complete editor.

[Install or update](#install-or-update) · [Controls](#controls-and-navigation) · [First edit](#your-first-edit) · [Features](#what-you-can-do) · [Screenshots](#screenshots) · [Verification](#download-verification) · [Help](#help-and-recovery)

## What's new in v1.0.3

- **Game compatibility** — The installer verifies both Windows x64 assemblies from Ascension Sandbox 0.14.9. It preserves the original ReadyToRun files and writes managed copies for the mod. The first launch may take longer. Run `Mod/Restore.cmd` to restore the original files.
- **Avatars** — The realm override applies to the shared calculation. The game still applies its rule for each avatar's retained realm.
- **Archives** — The newest snapshots appear first. Opening Archives refreshes the list, even when it was empty when you opened the menu. Use **Refresh Archives** to update the list without switching pages.
- **Settings** — Installation diagnostics now identify 0.14.9. **Public Releases** opens the GitHub releases page.

**Still playing 0.14.8?** Use [Ascension Menu v1.0.2](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.2) for that build.

## Install or update

**Supported build** · Ascension Sandbox **0.14.9** on **Windows x64**. The installer uses the [Microsoft .NET 10 Runtime for Windows x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). No SDK is needed to play.

1. Close the game and back up your saves. If you are moving from 0.14.8, keep the old game directory and its entire `Mod` folder together as a backup.
2. Extract [Ascension Sandbox 0.14.9 for Windows](https://ascensionsandbox.itch.io/ascension-sandbox) into a fresh folder. If you already have a clean 0.14.9 installation, use it. Leave the old `Mod/Original`, DLLs and installation records in the old folder.
3. Download **AscensionMenu-1.0.3-win-x64.zip** above. Extract it so `Mod` sits beside `AscensionSandbox.exe`. GitHub's automatic source archives are for developers.
4. Run `Mod/Install.cmd` and wait for **Installed** followed by a hash. Launch the game normally. When opening an older save, keep the original and save to a separate slot.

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

![Essentials at 1920 × 1080 with shortcuts and recent actions](overview.png)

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

[View the full changelog](CHANGELOG.md)

## Screenshots

<details>
<summary><strong>Quick Menu · 1366 × 768</strong></summary>

![Quick Menu during play](quick.png)

</details>

<details>
<summary><strong>Active Cheats · 2560 × 1600 fullscreen</strong></summary>

![Active Cheats and override controls](active.png)

</details>

## Download verification

The installer uses Mono.Cecil to patch two local game assemblies. The release contains the mod, its source, the installer and a file manifest. Game assemblies and player saves are excluded.

**[VirusTotal analysis of the release ZIP](https://www.virustotal.com/gui/file/7b2d2da00fcf7433a40c343070db0a21413a2e92f3f0b8cdbde702d6fb85aa5e)** · At upload, **0 of 68** reporting vendors flagged the ZIP. Webroot reported **Undetected**. Six additional vendors could not process this file type. Results can change. The report covers this archive. Extracted files have separate hashes.

<details>
<summary><strong>Compare your ZIP with the scanned file</strong></summary>

Run this command in PowerShell from your download folder.

```powershell
Get-FileHash .\AscensionMenu-1.0.3-win-x64.zip -Algorithm SHA256
```

Expected SHA-256

```text
7b2d2da00fcf7433a40c343070db0a21413a2e92f3f0b8cdbde702d6fb85aa5e
```

</details>

## Help and recovery

- **Menu missing?** Close dialogs, wait for saving to finish and press **Insert** outside a text field. Try **F2** for Quick Menu if you upgraded.
- **Want to uninstall?** Close the game, run `Mod/Restore.cmd` and wait for confirmation. This restores the assemblies. Changes already saved in the game persist.
- **Game updated?** Check [compatibility and test coverage](COMPATIBILITY.md) before reinstalling. The installer rejects unknown game files.
- **Found a bug?** [Open an issue](https://github.com/cobadevet/AscensionMenu/issues/new/choose) with the game and mod versions, display mode and steps to reproduce it. Remove personal paths from logs.

[Full guide](Mod/README.md) · [Changelog](CHANGELOG.md) · [Troubleshooting](TROUBLESHOOTING.md) · [Back to top](#ascension-menu)

*Unofficial single-player mod by cobadevet. Ascension Sandbox is required.*
