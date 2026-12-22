# Ascension Menu for Meridian

**Community preview · Windows x64 · Ascension Sandbox 0.14.9 · Meridian 0.3.3**

[Download v1.0.5 Preview](https://github.com/cobadevet/AscensionMenu/releases/tag/meridian-v1.0.5-preview) · [VirusTotal · Companion ZIP](https://www.virustotal.com/gui/file/ff0423757384bfb408ec710effcdaa5c44cbaaaae85dfe965e87dfaaa6f66cb1) · [VirusTotal · bundled editor](https://www.virustotal.com/gui/file/dabb779c885188695121370f64eba05890dfa9ae71faa4fe67e67e0e0e2fcef2)

At verification, 0 of 68 reporting vendors flagged the Companion ZIP. Six engines did not support the file type. Results may change.

Companion SHA-256 `ff0423757384bfb408ec710effcdaa5c44cbaaaae85dfe965e87dfaaa6f66cb1`

Choose one setup. Back up your saves and close the game before changing installations.

### Companion only

1. Install [Meridian Manager](https://github.com/Saugataga/Meridian-manager/releases/tag/v0.3.3) on a clean game copy.
2. In Mods, choose **Install from .zip** and select **AscensionMenu-Meridian-1.0.5.zip** without extracting it.
3. Enable **Ascension Menu Companion**, start a journey and press **Home**. Open **Ascension → Ascension Menu**.
4. Enter a number and press **Set**. Use a separate save slot. Disabling the plugin does not undo saved edits.

The native page edits seven base attributes within game limits, spirit stones, Dao heart, karma, fame and infamy. It can maximize existing root purity, master a Dao, clear the study queue and end mourning. It adds no recurring simulation job or global hotkey.

### Pill Management in 1.0.5

Open **Home → Ascension → Ascension Menu → Pill Management** during a journey. The overview, **Reset Pill Tolerance** and **Purge Pill Toxicity** work with the Companion alone. The two switches share the full editor's saved rules when v1.0.5 is installed. Open the Insert menu for per-grade details.

To upgrade a combined v1.0.4 installation on the same game build, back up saves and close the game. Uninstall Meridian first. Merge the new inner ZIP into the game folder, keep Mod/Original and the installation records, then run Mod/Install.cmd. Reinstall Meridian, import the new outer ZIP and check that Heaven Defier remains disabled.

### Full editor with Meridian

The point-buy editor, stacked bloodlines and physiques, and full in-game menu require the separate patch included in the **inner** ZIP. Meridian cannot add the save properties that the full editor needs by loading a plugin after startup.

1. Start with a clean 0.14.9 folder. If Meridian is installed, uninstall it first while retaining mods and settings. Keep your own copies of both ZIPs outside the game folder.
2. Open the outer ZIP and extract **AscensionMenu-1.0.5-win-x64.zip** separately. Extract that inner archive beside AscensionSandbox.exe, then run **Mod/Install.cmd** with the .NET 10 x64 Runtime installed. Skip this step if the full 1.0.5 editor is already installed on a fresh copy before Meridian.
3. Install Meridian second. Import the outer ZIP as above. **Disable Heaven Defier before playing with the full editor.** One Hit Kill failed a combat check with both trainers loaded.
4. Press **F1** on point-buy or **Insert** during play. The Companion page also offers **Open** for the full editor. Close other game dialogs first.

**Removal order matters.** Uninstall Meridian first, then run **Mod/Restore.cmd**. Never run the standalone installer or restore while Meridian is installed. Turning off the Companion in the Manager only disables its page. Keep both backups until you verify restoration.

### Updates and support

Import new Companion ZIPs manually. The Manager reads the first ZIP from a repository's latest release, which currently serves standalone users. This package does not register an automatic update feed. The standalone ZIP and its VirusTotal report cover only the inner package. Verify the outer ZIP using its own SHA-256 file.

[Full editor, controls and support](https://github.com/cobadevet/AscensionMenu) · [Meridian by Saugataga](https://github.com/Saugataga/Meridian-manager)

Build the Companion from this directory with `dotnet build -c Release -p:GameDir="C:\Games\AscensionSandbox"` against a Meridian installation. Package the plugin DLL and manifest at the ZIP root. This distribution also includes this guide and the unchanged standalone ZIP. No game or Meridian binaries are included.
