# Ascension Menu Mobile • 1.0.7 Beta 2

For the original Ascension Sandbox 0.14.11 ARM64 Android APK from [itch.io](https://ascensionsandbox.itch.io/ascension-sandbox). The loader builds a separate game on your phone with its own saves. It checks the exact file hash. ARM32, split packages and other versions are unsupported.

1. Install the [Loader APK](https://github.com/cobadevet/AscensionMenu/releases/tag/mobile-v1.0.7-beta.2).
2. Tap **Build from installed game** or **Choose original APK**. If versions differ, the prompt links to itch.io. Download the supported file manually. You can keep your older game installed.
3. Tap **Install game copy** and confirm in Android. If prompted, allow installs for the loader and tap again. You can revoke that permission afterward.
4. Open **Play Ascension Menu**. Choose **Spend the points → Character Editor** during creation. During play, tap **AM** for your editor, hold for Quick Menu or drag to reposition. Use **Tabs** to hide navigation and **Help** to inspect actions.

## Beta 2 changes

Larger editor controls (17 → 20) and a narrower compact layout. Existing size 17 moves to 20, including manually selected 17. Other saved sizes are preserved. Adjust **Control text size** in Settings, save and reopen the editor.

Back up saves and your loader key. Install Beta 2 over Beta 1, choose the original 0.14.11 ARM64 APK again, then tap **Install game copy → Update**. Keep both apps installed. Updating the loader alone does not update the in-game menu. No Meridian required.

[VirusTotal 0/68](https://www.virustotal.com/gui/file/80b2642afb51913f39b149fd3a4cb1a39b01d1503502016fde3e883a11c9990b) for the loader APK. One engine failed and five did not support the file type.

## Updating

Use **Back up private key** and store the unencrypted file privately offline. Never share it. Back up saves separately. Update the loader in place, rebuild from the supported original and install over the existing game copy. Restore the original key if reinstalling the loader. Removing the game copy can erase saves.

## Test coverage

Beta 2 was installed over Beta 1 on one ARM64 phone. The existing journey loaded and System → Settings showed control text size 20. Some sidebar labels remain small in portrait.

The shared Windows editor and simulation code power the mobile build. Tested on one ARM64 phone through creation, multiple gifts, saving, updating the app, loading, portrait layout, Quick Menu and a currency edit. Some desktop hints remain and dense pages can have small controls. Other screens, performance on older devices, key recovery and every gameplay combination have not been verified.

## Build

With .NET 10 Android tooling, Android SDK 36 and .NET 9 targeting packs, run from Mobile in PowerShell. Keep game files and private signing keys outside the repository.

    dotnet run --project Test -- C:/local/game.apk C:/local/refs
    dotnet build Menu -c Release -p:GameRefs=C:/local/refs
    dotnet publish Loader -c Release

Use your own release signing key for distribution.

## Credits

APK packaging incorporates [Saugataga’s Meridian.ApkPatch](https://github.com/Saugataga/Meridian-manager/tree/763a8b375208c62b83ca6d4db1bbcb335979a325/src/Meridian.ApkPatch) under the [MIT license](Core/Meridian/LICENSE). Core/Meridian retains the archive, manifest, sparse pack and signing code. We changed the payload, application identity and certificate organization. The loader UI and Ascension Menu integration are separate. [Mono.Cecil license](Core/CECIL-LICENSE.txt).
