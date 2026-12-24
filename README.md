<div align="center">

# Ascension Menu

**An English-language character editor and in-game toolkit for Ascension Sandbox**

![Release](https://img.shields.io/badge/Stable-v1.0.7-b9904e?style=flat-square) ![Game](https://img.shields.io/badge/Ascension_Sandbox-0.14.11-436857?style=flat-square) ![Platform](https://img.shields.io/badge/Windows-x64-395575?style=flat-square)

**[Download the Windows ZIP](https://github.com/cobadevet/AscensionMenu/releases/download/v1.0.7/AscensionMenu-1.0.7-win-x64.zip)** &nbsp; · &nbsp; [Release notes](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.7) &nbsp; · &nbsp; [VirusTotal report](https://www.virustotal.com/gui/file/f9877dd9aadc5470a626536d4ea525c8646963f29eb2bdbddd152d98cb4fcc19)

</div>

Build a character without the usual point budget, combine gifts or adjust a running single-player journey. **Essentials** keeps common actions in reach. **All Tools** opens the complete editor.

[Install or update](#install-or-update) · [Controls](#controls-and-navigation) · [First edit](#your-first-edit) · [Features](#what-you-can-do) · [Screenshots](#screenshots) · [Verification](#download-verification) · [Help](#help-and-recovery)

**[Android ARM64 • Mobile v1.0.7 Beta 1](https://github.com/cobadevet/AscensionMenu/releases/tag/mobile-v1.0.7-beta.1)** · [Install and update](Mobile/README.md) · [VirusTotal 0/69](https://www.virustotal.com/gui/file/7cde5afdf585f4a4103fc6ed168c41c4878c6795c308097ab9f443a5e2a06fe0)

## Meridian Manager users

**[Download Meridian Companion v1.0.7 Preview](https://github.com/cobadevet/AscensionMenu/releases/download/meridian-v1.0.7-preview/AscensionMenu-Meridian-1.0.7.zip)** · [Setup and removal order](Meridian/README.md) · [Meridian 0.3.3](https://github.com/Saugataga/Meridian-manager/releases/tag/v0.3.3)

**Companion only** · Import the outer ZIP with **Install from .zip**. During a journey open **Home → Ascension → Ascension Menu → Pill Management** to inspect pill effects, reset tolerance, set toxicity from 0 to 100 or purge it.

**With the full editor** · The included standalone v1.0.7 ZIP adds **No Pill Tolerance** and **No Pill Toxicity**. Both switches share settings with the Insert menu. Install the full editor **before** Meridian and keep Heaven Defier disabled due to a One Hit Kill conflict. Follow the [upgrade instructions](Meridian/README.md) if both are already installed.

[Companion release](https://github.com/cobadevet/AscensionMenu/releases/tag/meridian-v1.0.7-preview) · [VirusTotal report for the outer ZIP](https://www.virustotal.com/gui/file/bcbbb66b3fee95d11bd2f880e4c39d4c57fbdb446aaa6b738be41a408e001cca) · **0 of 68** reporting vendors flagged the Companion archive at verification. Six engines did not support the archive format.

## What's new in v1.0.7

Press **Insert → All Tools** during a journey. Expand a section when you need it. Hover over an option to see what it changes. The main tabs and F1 editor are in their usual places.

| Where to look | What you can do |
| --- | --- |
| Player → Physiques | Combine physique bonuses, preview the result and save up to four drafts. |
| Player → Bloodlines | Design a lineage, adjust purity and save reusable drafts. |
| Inventory → Bulk Inventory | Filter materials by grade, type or element, preview a batch and refill selected stocks. Add missing manuals in batches. |
| Inventory → Equipment | Forge nine kinds of items, including pills, talismans and puppets. Save blueprints or start from a copy. |
| Player → Cultivation | Manage enlightenment and prepare the Three Bodies for unification. |
| Powers → Golden Core or Dao | Adjust Dharma Image progression and insight. Find learning and copying rules under Inventory → Skills. |
| Player → Combat | Adjust accuracy, escape and spoils. Use Insert during combat for immediate actions. |
| World → Inner World | Develop land, adjust growth and manage disasters. |
| World → Events | Tune rare event weights or request an eligible event. Pending story events can take priority. |
| Player → Identity or People → NPCs | Edit titles, vows and destinies, or select an NPC for targeted edits. Check mutual bonds under Relationships. |
| People → Sects | Manage standing, contribution gains, exchanges and trials. |
| More → Minigames | Choose Normal, Assisted or Perfect. Assisted raises low scores without guaranteeing success. |

**Shortcuts and diagnostics** · Shift + right-click a supported action to add it to the Quick Menu. Six more actions are available. Under **System → Interface**, filter unavailable sections or export a compatibility report.

![Bulk Material Spawner on a 1280 × 720 display](bulk107.png)

### Pill Management

Open **Insert → Player → Character → Pill Management** or press **Ctrl + F** and search for `pill`. The section starts collapsed. Both switches start off.

| Control | What it does |
| --- | --- |
| **Reset Pill Tolerance** | Clear all stored dose counts once. The next eligible dose starts a new count. |
| **No Pill Tolerance** | Ignore existing counts and stop new ones. Switch off to resume from the stored counts. |
| **Purge Pill Toxicity** | Remove accumulated toxins once without changing tolerance. |
| **No Pill Toxicity** | Block new pill toxins and their penalties. Existing toxins still decay naturally. |
| **Pill Overview** | Check stored toxicity, its effect on potency and the breakthrough penalty. Expand **View Tolerance Details** for doses and potency by effect and grade. |

**Sustain pill buffs** now sits in the same section. Right-click either switch or either clearing action to pin it to Home. Shift + right-click assigns it to an empty Quick Menu slot. Reset and Purge apply immediately. Disabling a switch does not undo a reset or purge.

Tolerance and toxicity are separate. Other limits such as grade, affinity and strain still apply. The overview shows each modifier separately.

<details>
<summary>See Pill Management in game · 1280 × 720</summary>

![Pill switches, toxicity overview and dose counts in the Character tab](pills.png)

</details>

<details>
<summary>Previous update · v1.0.4</summary>


Open **Insert → All Tools** and expand the section you need. The new sections load on demand. Essentials and Quick Menu keep their existing layouts.

| Page | New tools |
| --- | --- |
| People → Relationships | Edit envy and years apart, reconnect, send letters or stop annual friendship drift. |
| Relationships → Secrets & trust | Inspect known secrets, confide under oath, divine information or prevent random leaks about you. |
| Relationships → Sworn circle & reunions | Found a circle with two companions, rename it, invite a member or bring a reunion forward. |
| World → Events | Adjust mourning, grant joy or prevent new mourning periods. |
| Events → Occasions & hosting | Preview upcoming occasions, travel to the venue, adjust your budget, gifts, attendance, trouble and quality. |
| Powers → Dao | Complete a path, open concepts, clear the queue, reset a discussion or guard seats against new challenges. |
| Powers → Avatars | Select an avatar before expanding realm controls. Sync its retained realm, reset the floor, clear queued study or restore carried Gu. |
| People → Sect Empire | As leader, edit a pending search, recruit immediately or change future search speed. |
| Sect Empire → House limits & tournaments | Manage kin rules, capacity, titles, protectors, consort slots and tournament prizes. |
| Inventory → Items and Crafting | Inspect or return keepsakes, assign a helper and filter carried materials by quality and element. Marked keepsakes are excluded from copying and bulk stack edits. |
| World → Simulation and Rumours & Quests | Change population rules, end a travel wait, visit tasks or extend requests and rumours. |
| Relationships → Closeness & pins | Copy game pins to Favorites or pin eligible favorites in the game. Both actions only add entries and run on demand. |

Game eligibility checks still apply to social actions. Reopen a section to refresh its preview after changing targets. Use a separate save slot before editing deadlines, memberships or titles.

</details>

**Still playing 0.14.9?** Use [v1.0.5](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.5) for that build.
**Still playing 0.14.8?** Use [Ascension Menu v1.0.2](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.2) for that build.

## Install or update

**Updating on 0.14.11?** Close the game and back up your saves and Mod folder. If Meridian is installed, uninstall it first. Merge the new Mod folder into the game directory and replace matching files. Keep Mod/Original, installed.txt, simulation.txt, settings.json, saved builds and snapshots. Run Mod/Install.cmd again.

**Coming from an older game build?** Use a clean 0.14.11 folder. Leave the old game DLLs, originals and installation records in the previous directory.

**Using Meridian?** Install the full editor first for F1 and Insert. Then install Meridian and import the new outer Companion ZIP. Keep Heaven Defier disabled with the full editor. See the [Companion guide](https://github.com/cobadevet/AscensionMenu/blob/main/Meridian/README.md).

### Fresh installation

**Supported build** · Ascension Sandbox **0.14.11** on **Windows x64**. The installer uses the [Microsoft .NET 10 Runtime for Windows x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). No SDK is needed to play.

1. Close the game and back up your saves. If you are moving from a previous game version, keep the old game directory and its entire `Mod` folder together as a backup.
2. Extract [Ascension Sandbox 0.14.11 for Windows](https://ascensionsandbox.itch.io/ascension-sandbox) into a fresh folder. If you already have a clean 0.14.11 installation, use it. Leave the old `Mod/Original`, DLLs and installation records in the old folder.
3. Download **AscensionMenu-1.0.7-win-x64.zip** above. Extract it so `Mod` sits beside `AscensionSandbox.exe`. GitHub's automatic source archives are for developers.
4. Run `Mod/Install.cmd` and wait for **Installed** followed by a hash. Launch the game normally. When opening an older save, keep the original and save to a separate slot.

## Controls and navigation

| Control | Action |
| :--- | :--- |
| <kbd>F1</kbd> | Open the character editor on the point-buy screen. |
| <kbd>Insert</kbd> | Open or close the main menu during play. Fresh installs start on **Essentials**. |
| <kbd>Shift</kbd> + <kbd>F2</kbd> | Open Quick Menu. Upgrades can retain plain **F2**. |
| <kbd>Ctrl</kbd> + <kbd>F</kbd> | Search the editor. Press **Enter** to open the selected result. |
| <kbd>Ctrl</kbd> + <kbd>Z</kbd> / <kbd>Y</kbd> | Undo or redo a supported build edit outside text fields. Reopen the editor after each restore. |
| Hover | Read the English description, input range or shortcut hint. |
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
| Pill Management | Reset tolerance, purge toxins, suspend either penalty or review doses by effect and grade. |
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

Earlier builds are shown for navigation. Version labels and available tools may differ.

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

**[VirusTotal analysis of the release ZIP](https://www.virustotal.com/gui/file/f9877dd9aadc5470a626536d4ea525c8646963f29eb2bdbddd152d98cb4fcc19)** · At the time of verification, **0 of 67** reporting vendors flagged the standalone ZIP. One engine failed to return a result and six did not support the archive format. Results can change. Extracted files have separate hashes.

<details>
<summary><strong>Compare your ZIP with the scanned file</strong></summary>

Run this command in PowerShell from your download folder.

```powershell
Get-FileHash .\AscensionMenu-1.0.7-win-x64.zip -Algorithm SHA256
```

Expected SHA-256

```text
f9877dd9aadc5470a626536d4ea525c8646963f29eb2bdbddd152d98cb4fcc19
```

</details>

## Help and recovery

- **Menu missing?** Close dialogs, wait for saving to finish and press **Insert** outside a text field. Try **F2** for Quick Menu if you upgraded.
- **Want to uninstall?** Close the game, run `Mod/Restore.cmd` and wait for confirmation. This restores the assemblies. Changes already saved in the game persist.
- **Game updated?** Check [compatibility and test coverage](COMPATIBILITY.md) before reinstalling. The installer rejects unknown game files.
- **Found a bug?** [Open an issue](https://github.com/cobadevet/AscensionMenu/issues/new/choose) with the game and mod versions, display mode and steps to reproduce it. Remove personal paths from logs.

[Full guide](Mod/README.md) · [Changelog](CHANGELOG.md) · [Troubleshooting](TROUBLESHOOTING.md) · [Back to top](#ascension-menu)

*Unofficial single-player mod by cobadevet. Ascension Sandbox is required.*

