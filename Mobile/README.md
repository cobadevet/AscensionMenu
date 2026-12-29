# Ascension Menu Mobile • 1.1.1 Beta 1

For the original Ascension Sandbox 0.14.14 ARM64 Android APK from [itch.io](https://ascensionsandbox.itch.io/ascension-sandbox). The loader builds a separate game on your phone with its own saves. It checks the exact file hash. ARM32, split packages and other versions are unsupported.

1. Install the [Loader APK](https://github.com/cobadevet/AscensionMenu/releases/tag/mobile-v1.1.1-beta.1).
2. Tap **Build from installed game** or **Choose original APK**. If versions differ, the prompt links to itch.io. Download the supported file manually. You can keep your older game installed.
3. Tap **Install game copy** and confirm in Android. If prompted, allow installs for the loader and tap again. You can revoke that permission afterward.
4. Open **Play Ascension Menu**. Choose **Spend the points → Character Editor** during creation. During play, tap **AM** for your editor, hold for Quick Menu or drag to reposition. Use **Tabs** to hide navigation and **Help** to inspect actions.

## Hybrid Evolution · v1.1.1

Open **Player → Hybrid Lab** for personal traits, reusable templates, compatible four-arm anatomy and world peoples. **Powers → Weapon Mastery** covers 13 intent categories, hand mastery, secondary and flying weapons. Other Lives can access extra bloodlines and physiques.

Save separately before changing anatomy or creating a people. Personal undo excludes gear, world races and anatomy. Changing anatomy resets injuries. A form with no usable hands keeps that restriction.

## Living World

Open **All Tools**. Use **Player → Current Form** on a plant journey, **World → World & Time** for NPC difficulty, **People → Sects** for war and politics, or **Powers → Art Workshop** for techniques. [Feature guide](../README.md)

## Material Families

Open **Inventory → Items → Custom Material Maker** and set **Type → Herb**. Choose **Herb Family** to add a family name to your material. For example, naming a herb *Moonrise* and choosing *Moss* gives *Moonrise Moss*. Leave it on **Default** to keep the old naming rules. The family is part of the saved name. It does not change the grade or aspects, and choosing Seed does not make a plantable seed.

## Other Lives

**AM → All Tools → Player → Current Form** opens controls for special lives. Try **Powers → Fusion Lab** for combinations or **World → Realms & Travel** for the Deep. [Feature guide](../README.md)

Install the new loader over the existing one, choose the original **0.14.14 ARM64** APK and tap **Install game copy → Update**. Keep both apps installed.

[VirusTotal 0/69](https://www.virustotal.com/gui/file/bf8c6483b45dcfe0e75d98c72f13544a69447db87b693e62cf3c7b9ecd97e5b5) for the loader. See the JSON report for unsupported engines.

## Updating

Use **Back up private key** and store the unencrypted file privately offline. Never share it. Back up saves separately. Update the loader in place, rebuild from the supported original and install over the existing game copy. Restore the original key if reinstalling the loader. Removing the game copy can erase saves.

## Test coverage

Both Android editions updated in place from 1.1.0 on a Galaxy S23 Ultra. Each loaded an existing journey and opened Hybrid Lab and Weapon Mastery. Mobile testing covered navigation only. The Meridian button can overlap controls. Other devices and combinations with Heaven Defier remain unverified.

## Build

With .NET 10 Android tooling, Android SDK 36 and .NET 9 targeting packs, run from Mobile in PowerShell. Keep game files and private signing keys outside the repository.

    dotnet run --project Test -- C:/local/game.apk C:/local/refs
    dotnet build Menu -c Release -p:GameRefs=C:/local/refs
    dotnet publish Loader -c Release

Use your own release signing key for distribution.

## Credits

APK packaging incorporates [Saugataga’s Meridian.ApkPatch](https://github.com/Saugataga/Meridian-manager/tree/763a8b375208c62b83ca6d4db1bbcb335979a325/src/Meridian.ApkPatch) under the [MIT license](Core/Meridian/LICENSE). Core/Meridian retains the archive, manifest, sparse pack and signing code. We changed the payload, application identity and certificate organization. The loader UI and Ascension Menu integration are separate. [Mono.Cecil license](Core/CECIL-LICENSE.txt).
