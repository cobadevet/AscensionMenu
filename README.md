# Ascension Menu 1.0.0

English single-player character creator and in-game editor.

[Download the pre-release](https://github.com/cobadevet/AscensionMenu/releases/tag/v1.0.0) · [Installation, upgrades and feature guide](Mod/README.md)

![Essentials at 2560×1600](overview.png)

**[VirusTotal report for the Windows ZIP](https://www.virustotal.com/gui/file/9e748cf59f282637cc0fdd854eb9f2480d1b0530d130f904b7eb920652eb0691)** · 0 of 67 vendors flagged the archive at upload. Webroot reported **Undetected**. Results can change.

**Ascension Sandbox 0.14.8 · Windows x64 · .NET 10 Runtime**

Back up saves and close the game. When upgrading, run the previous Restore.cmd first and preserve Mod/Original. Extract the release ZIP beside AscensionSandbox.exe, then run Mod/Install.cmd. The installer modifies two local assemblies. No game DLLs or saves are included.

| Control | Action |
| --- | --- |
| F1 | Character editor on the point-buy screen |
| Insert | Open Essentials during play |
| Shift + F2 | Quick Menu on fresh installs. Upgrades can retain F2 |
| Ctrl + F | Search the editor |
| Ctrl + Z / Y | Undo or redo supported build edits outside text fields |

### Changes in 1.0

- Save five creation templates, lock individual attributes before rolling and preview stat changes.
- Use grouped navigation, favorite pages, page history and a Quick Menu with 4, 6, 8 or 12 slots.
- Pause player overrides, switch profiles or adjust learning, recovery, damage taken, crafting quality and breakthrough rates.
- Repair gear, protect stacks by name, repeat a spawn, visit characters and manage waypoints.
- Keep up to 25 supported build edits in memory. Restore compatible world snapshots into empty slots. Test recovery on a separate save first.

### Test coverage and limits

Automated in-game scenarios passed at 1280×720, 1366×768, 1600×900, 1920×1080, 1920×1200 and 2560×1440 in a window, plus 2560×1600 fullscreen at 144 DPI. Windows limited larger windows. Native 3440×1440, 4K, other DPI settings and live display changes remain unverified. Recovery was exercised with isolated files. The tests do not cover every page or combination.

Direct hotkeys use F3–F12 with a shared modifier. NPC stat copying does not clone a full build. Build history excludes currency, inventory and world changes. Some editors need reopening after edits.

![Quick Menu at 1280×720](quick.png)

### Troubleshooting

If the menu will not open, finish saving, close dialogs and try Insert. If installation rejects an unknown build, check the game version and other installed DLL mods. Use Mod/Restore.cmd to uninstall before a game update. Settings can export a local diagnostic report.
