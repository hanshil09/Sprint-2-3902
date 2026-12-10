# Regression checks

## Audio events

`dotnet run --project RegressionChecks -c Debug -- --audio`

Checks accepted vs. rejected shots, airborne jumps, transformations, bomb fuse
timing, and inventory-use sounds without opening an audio device. Listening and
music/mute controls still need manual gameplay verification.

Run commands from the repository folder.

## Run every regression mode

From the repository root, run with PowerShell 7 and the .NET 9 SDK:

```powershell
pwsh -NoProfile -File RegressionChecks/run-all.ps1
```

On Windows PowerShell 5.1, use `powershell` instead of `pwsh`. The script
resolves the repository root from its own location.

The script builds the solution in Strict configuration, then invokes all 28
regression modes individually. The game project builds as Strict; the solution
intentionally maps RegressionChecks to Debug because applying `latest-all`
with warnings as errors currently reports 31 pre-existing analyzer errors.
The runner prints each mode's output, totals passing and failing modes, repeats
failure output in its summary, and exits nonzero if the build or any mode fails.
The `--arena-render` mode normally writes `Documentation/BossArena-Preview.png`;
the aggregate runner restores the original file after the suite.

## Basic room checks (default)

`dotnet run --project RegressionChecks -c Debug`

Program.cs parses every room file and checks room data, player spawn, enemies,
pickups, doors or goals, elevated exits, and simulated exit reachability. The
suite stops on its first failed assertion. The movement checks use
MovementProbe, a headless body routed through the game's current Physics and
CollisionManager APIs. ParkourCheck uses the actual safe spawn, sprite
dimensions, and form speeds. It searches in robot form, then tries the smaller
transformed form if needed. It assumes blocking crates have been cleared and
excludes combat, springs, and dynamic platform behavior. This is a limited
reachability search, not a full game simulation.

Historical October 26 verification reported 43 basic, 129 extended, 51
crumbling, 23 crate-drop, and 32 pickup assertions. Those totals predate later
checks and do not describe the current suite.

## Current full-suite baseline

The full run during this update (December 9, 2026) passed 20 of 28 modes. The
eight failing modes are:

- `--energon`: source-count expectation differs from four placed sources; the
  run still limits collection to three charges. Assertion: `the campaign has
  three Energon pickups`.
- `--boss-enemies`: the safe-placement assertion fails for arena residents.
  Assertion: `all three spawn clear of blocks on supported ledges`.
- `--eagle`: the fire assertion expects damage to defeat a shielded,
  invincible player; design intent needs confirmation. Assertion: `fire defeats
  even a shielded invincible player`.
- `--pickups`: the assertion expects 120 maximum health after an upgrade,
  while the implementation starts at 50 and caps maximum health at 100.
  Assertion: `health upgrade collects at full starting health`.
- `--crate-drops`: the test expects the fixed Level 1 crate to break by rolling
  right from spawn within its fixed frame budget. Assertion: `the fixed Level 1
  crate can be broken by rolling right from spawn`.
- `--crumbling`: generation is disabled in level construction, so the
  randomized-layout assertion fails. Assertion: `crates-05.room has 2-3
  distinct variants, safe spawn and unchanged floor for 24 seeds`.
- `--extended`: the pickup-density expectation does not include crate
  rewards; whether it should is a requirements question. Assertion:
  `focused pickup density 3902 proj/Content/Levels\crates-05.room`.
- Default room checks: the return-route expectation rejects the fortress route
  through Room 6 to the hub. Assertion: `fortress-07: returns to the hub`.

These are observed test failures, not a declaration that each behavior is a
confirmed gameplay defect or an approved design choice. In particular,
crumbling generation is confirmed disabled, while the intended treatment of
the other mismatches needs test/design review. No manual gameplay testing is
claimed.

## Pickup checks (optional)

`dotnet run --project RegressionChecks -c Debug -- --pickups`

Checks capped pickups staying available, later collection after damage or shield
time elapses, exact healing/timer caps, inventory items at full health, decorator
forwarding, and repeated temporary power-up refreshes.

## Supply crate checks (optional)

`dotnet run --project RegressionChecks -c Debug -- --crate-drops`

Checks room-file contents, shot and bomb destruction, exactly one pickup per
crate, Morph Ball-only crate access, collection effects, and empty/indestructible blocks.

## Room progress checks (optional)

`dotnet run --project RegressionChecks -c Debug -- --room-progress`

Checks collected pickup persistence, opened-crate state and drops, defeated boss
state, and clearing room progress when a new game starts.

## Crumbling platform checks (optional)

`dotnet run --project RegressionChecks -c Debug -- --crumbling`

Covers platform phases, player contact, restoration safety, and randomized layouts
across all rooms. These assertions are separate from the basic and extended totals.

## Original extended checks (optional)

`dotnet run --project RegressionChecks -c Debug -- --extended`

ExtendedChecks.cs preserves the original full suite, including floor themes, physics, projectiles, mouse input, and bombs. These checks are not included in the basic total. Existing historical full-suite results do not describe the smaller default run.

Each individual mode stops at its first failed assertion. Parkour simulation is
simplified and does not replace manual visual/combat playtesting.

Eagle boss arena checks (boost, warned dives, ice resistance, fire, and beacon):

```powershell
dotnet run --project RegressionChecks -- --eagle
```

Staged boss fight, barrel warnings, crows, safe platform appearance, and real climbing movement:

```powershell
dotnet run --project RegressionChecks -- --boss-stages
```

Render the compiled boss sprites and arena phases (requires a graphics device):

```powershell
dotnet run --project RegressionChecks -- --arena-render
```

This writes `Documentation/BossArena-Preview.png` and exits. It does not replace manual playtesting.

New boss artwork and ground enemies (placement, movement, shooting, freeze, and cleanup):

```powershell
dotnet run --project RegressionChecks -- --boss-enemies
```

Boss and movement reliability checks (run from the repository root):

```powershell
dotnet run --project RegressionChecks -- --collision-reliability
dotnet run --project RegressionChecks -- --boss-stages
dotnet run --project RegressionChecks -- --restart
```
