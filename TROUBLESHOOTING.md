# Troubleshooting

**Moving from an earlier game?** Keep that game folder and its mod together. Install 1.0.6 in a clean 0.14.11 directory. Using older game files in the new installation will fail the build check.

**Snapshot missing?** Open All Tools → System → Archives and choose Refresh Archives. Clear the search field to see the newest snapshot first.

**Install stopped.** Check the game version, the x64 .NET 10 runtime and the folder layout. Mod and AscensionSandbox.exe belong in the same folder. Keep Mod/Original intact. An unknown assembly hash stops installation.

**No menu.** Use F1 during point-buy creation or Insert after loading a character. Leave text fields first. Check Settings for remapped actions. Upgrades can retain F2 for Quick Menu.

**An edit looks wrong.** Try Ctrl+Z for supported character changes. For inventory, money, NPC or world changes, load a separate backup. To recover a compatible snapshot, choose All Tools > System > Archives, select Restore to Empty Slot, confirm and load the new slot.

**Remove the mod.** Close the game and run Mod/Restore.cmd. This restores game files. Saved changes persist.

**Reporting a problem.** Include game and menu versions, display mode, steps and the exact error. Remove personal paths from logs and keep saves private.
