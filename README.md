# Armadillo Platformer — Sprint 5

A Wild West themed platformer built with C# and MonoGame. Explore connected rooms, collect weapons and keys, switch between standing and ball forms, and defeat the eagle boss. Reach the final beacon to win.

## Sprint 5 features

- **Shooting and inventory:** Mouse aiming, selectable weapons, ammo pickups, medkits, and shields. The held shotgun sprite appears only when the shotgun is equipped and loaded.
- **Energon autopilot:** You can collect up to three charges per run from sources in Brick Stairway, Stone Switchbacks, and Burning Canyon. Spend one in standing form to aim and attack automatically for 2.5 seconds using your current weapon and ammo.
- **Campfire checkpoints:** Activate a camp to save a respawn point during the current run.
- **Final boss:** A Wanted poster cutscene introduces the eagle on your first entry to Burning Canyon. Press Enter or Escape to skip it. The staged fight features falling barrels, smaller eagle helpers, and platforms for climbing higher in the arena.
- **More enemies:** Mushroom, evil plant, and slug enemies in the final boss room.
- **HUD and menus:** The four-slot panel shows the equipped weapon, medkits, shields, and Energon. Item slots update as you collect or use items. The Tab menu previews rooms and lets you select a weapon.
- **Selfie mode:** Take pictures in the game and view them in the photo gallery.
- **Victory finale:** Reach the beacon after defeating the eagle to claim the bounty. Press P or click the victory photo button to save a commemorative shot, then F3 to open the gallery.

## How to run

Install the .NET 9 SDK. Open a terminal in the repository folder and run:

```powershell
dotnet run --project "3902 proj/3902 proj.csproj"
```

Press Enter to open the outfit screen. Click either arrow or press Left or Right to choose Classic, Blue, or Black & White, then start the game. The campaign starts in Command Hub.

## Controls

See the [gameplay guide](Documentation/GameplayGuide.md#controls) for the
current control mapping and gameplay details.

## Breakable crates

- Red crates: break with weapon attacks.
- Green crates: break by rolling into them in ball form.
- The foggy Crate Workshop uses green crates only.

## Current verification status

The latest full automated regression run passed 20 of 28 modes; the eight
remaining failures and their classifications are listed in the
[regression-check documentation](RegressionChecks/README.md#current-full-suite-baseline).
These failures do not all establish gameplay defects or intended behavior.
Manual gameplay testing was not performed as part of this documentation update.

## Tools and documentation

We use .NET code analyzers to find code quality issues and automated regression checks to check game behavior. Analyzer findings, fixes, and suppression reasons are documented separately.

Commit `69c44c3` aligns `Game1.cs` with the current rendering, HUD, weapon unlock, and cutscene APIs. The regression commands below cover the current campaign.

Run the code analyzer with the game closed:

```powershell
dotnet build "3902 proj/3902 proj.csproj" -c Strict
```

### Regression checks

With the game closed, run these from the repository folder:

```powershell
# Safe spawning, block overlaps, sliders, and elevators
dotnet run --project RegressionChecks -- --collision-reliability

# Boss stages, half-health disappearance, and climbing platforms
dotnet run --project RegressionChecks -- --boss-stages

# Restart after death and victory
dotnet run --project RegressionChecks -- --restart

# Red weapon-only and green ball-only crates
dotnet run --project RegressionChecks -- --crate-colors
```

Run all 28 modes and print their individual results and failure output with:

```powershell
# PowerShell 7 (Windows, macOS, or Linux)
pwsh -NoProfile -File RegressionChecks/run-all.ps1

# Windows PowerShell 5.1
powershell -NoProfile -File RegressionChecks/run-all.ps1
```

The aggregate runner exits unsuccessfully if the build or any mode fails. It
preserves the existing generated arena preview while running `--arena-render`.
Automated checks support, but do not replace, manual gameplay testing. The
`--crumbling` suite currently fails its randomized-layout check because
crumbling-platform generation is disabled.

- [Analyzer results](Documentation/CodeAnalyzer/Sprint5-Results.md)
- [Gameplay guide](Documentation/GameplayGuide.md)
- [Code quality changes](Documentation/CodeQuality/Sprint5-CodeQuality.md)
- [Sprint 5 code reviews](Documentation/CodeReviews/sprint5%20code%20review/)
- [Regression check commands](RegressionChecks/README.md)

## Sprint 5 burndown

![Sprint 5 burndown showing recorded commits remaining and an ideal pace from November 17 to December 9](Documentation/Sprint5-Burndown.png)

The chart uses GitHub commit activity as a proxy for sprint progress. The dashed line shows an even pace, and the solid line tracks how many commits from the snapshot had yet to be recorded by each date.

- **November 17–23.** We updated the room layouts, added mouse aiming and selectable weapons, and redesigned the title screen and HUD. We also added shadows, film grain, and new title and door sounds.
- **November 24–December 2.** We added campfire checkpoints, improved selfie placement, and built the staged eagle fight and climbing route. We also fixed room transitions, widened a tight platform gap, and cleaned up the room parser and collision code.
- **December 7–9.** The final drop from 23 to zero includes the boss intro, victory screen and photo, Energon autopilot, outfit selection, ammo display, and weapon unlock tutorials. It also includes the Crate Workshop fog, shotgun display fix, Game1 integration fixes, regression checks, and sprint documentation.

The line stayed flat between the December 2 and December 6 snapshots. The final drop shows when the last batch of commits was recorded. Zero means the chart has counted every commit in the snapshot. The chart measures commit activity, so it gives no estimate of hours worked or tasks remaining.

## Credits

Title music: ["Bama Country" by Kevin MacLeod](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1100359), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).

Key and door sounds: [SpritePilot](https://spritepilot.com/free-game-assets/sound-effects), CC0.

Weapon unlock cheer: "scottstoked_yeehaw.wav" by shawshank73, [Freesound](https://freesound.org/people/shawshank73/sounds/102437/), [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/). Trimmed, normalized, and mixed with weapon effects.

Weapon unlock reload effects: [Shotgun Reload Sound effects](https://opengameart.org/content/shotgun-reload-sound-effects), CC0. Trimmed and mixed into the pistol and shotgun unlock sounds and the boomerang impact.
