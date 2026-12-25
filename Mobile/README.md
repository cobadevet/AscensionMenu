# Ascension Menu Mobile • 1.0.8 Beta 1

For the original Ascension Sandbox 0.14.13 ARM64 Android APK from [itch.io](https://ascensionsandbox.itch.io/ascension-sandbox). The loader builds a separate game on your phone with its own saves. It checks the exact file hash. ARM32, split packages and other versions are unsupported.

1. Install the [Loader APK](https://github.com/cobadevet/AscensionMenu/releases/tag/mobile-v1.0.8-beta.1).
2. Tap **Build from installed game** or **Choose original APK**. If versions differ, the prompt links to itch.io. Download the supported file manually. You can keep your older game installed.
3. Tap **Install game copy** and confirm in Android. If prompted, allow installs for the loader and tap again. You can revoke that permission afterward.
4. Open **Play Ascension Menu**. Choose **Spend the points → Character Editor** during creation. During play, tap **AM** for your editor, hold for Quick Menu or drag to reposition. Use **Tabs** to hide navigation and **Help** to inspect actions.

## Other Lives update

**AM → All Tools → Player → Current Form** opens controls for special lives. Try **Powers → Fusion Lab** for combinations or **World → Realms & Travel** for the Deep. [Feature guide](../README.md)

Install the new loader over the existing one, choose the original **0.14.13 ARM64** APK and tap **Install game copy → Update**. Keep both apps installed.

[VirusTotal 0/66](https://www.virustotal.com/gui/file/c9c3f3949b3827d4b82cb2f39cd227aabeb91bf2ec2979bdfe7c2198a424f0c2) for the loader. One timeout, two failures and five unsupported engines.

## Updating

Use **Back up private key** and store the unencrypted file privately offline. Never share it. Back up saves separately. Update the loader in place, rebuild from the supported original and install over the existing game copy. Restore the original key if reinstalling the loader. Removing the game copy can erase saves.

## Test coverage

Installed over 1.0.7 Beta 3 on one ARM64 phone, rebuilt the game, loaded an existing journey and opened Fusion Lab. Other devices, key recovery and every gameplay combination remain unverified.

## Build

With .NET 10 Android tooling, Android SDK 36 and .NET 9 targeting packs, run from Mobile in PowerShell. Keep game files and private signing keys outside the repository.

    dotnet run --project Test -- C:/local/game.apk C:/local/refs
    dotnet build Menu -c Release -p:GameRefs=C:/local/refs
    dotnet publish Loader -c Release

Use your own release signing key for distribution.

## Credits

APK packaging incorporates [Saugataga’s Meridian.ApkPatch](https://github.com/Saugataga/Meridian-manager/tree/763a8b375208c62b83ca6d4db1bbcb335979a325/src/Meridian.ApkPatch) under the [MIT license](Core/Meridian/LICENSE). Core/Meridian retains the archive, manifest, sparse pack and signing code. We changed the payload, application identity and certificate organization. The loader UI and Ascension Menu integration are separate. [Mono.Cecil license](Core/CECIL-LICENSE.txt).
