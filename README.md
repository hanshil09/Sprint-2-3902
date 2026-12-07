# Sprint 4 — Armadillo Platformer

Title music: [“Bama Country” by Kevin MacLeod](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1100359), licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Converted from MP3 to mono WAV for the game.

Key and door sound effects: [SpritePilot](https://spritepilot.com/free-game-assets/sound-effects), CC0.

Start in Command Hub, collect keys to unlock rooms, and defeat the eagle boss.
Touch the final beacon to win.

## Run the game

Install the .NET 9 SDK and run this from the repository root:

```powershell
dotnet run --project "3902 proj/3902 proj.csproj"
```

## Controls

| Key | Action |
|---|---|
| Enter | Start |
| A / D or Left / Right | Move |
| W / Up / Space | Jump |
| Shift | Switch forms |
| Tab | Pause, preview rooms, and select a weapon |
| Mouse / Left click | Aim / fire the equipped weapon |
| Right click | Next room (testing shortcut) |
| 1 / 2 / 3 / 4 | Equip boomerang / pistol / shotgun / molotov |
| C / V | Use med kit / shield |
| J (boss room) | Air boost once per jump; land to recharge |
| F1 / H | Show all controls |
| M / R / Q | Mute / reset / quit |

See the [gameplay guide](Documentation/GameplayGuide.md) for the other controls,
room and weapon details, and credits.

## Sprint 4 documentation

- [Reflection and burndown chart](Documentation/SprintReflection.md)
- [Code reviews](Documentation/CodeReviews/sprint4%20code%20rveiew)
- [Code quality changes](Documentation/CodeQuality/Sprint4-CodeQuality.md)
- [Strict .NET analyzer results](Documentation/CodeAnalyzer/Sprint4-Results.md)
- [Automated regression checks](RegressionChecks/README.md)

The team also playtested the game manually.

## Possible bugs

- Returning to the hub may fail if there’s no clear spot to the right of the door.
- The player may get stuck if they overlap multiple blocks at once.

## Sprint 5 planning

The current rooms have simple layouts. In Sprint 5, we plan to build more complex rooms and update combat, enemies, inventory, the HUD and menus, and Wild West audio.

## Eagle boss arena

Dodge the eagle's dives, marked falling barrels, and three small eagle helpers.
At half health, the eagle disappears and wooden ledges appear upward.
Use **J** for a short boost; land to recharge. Climb to the top for the final
fight, then touch the upper beacon. A hopping mushroom, shooting plant, and
slow slug also guard the lower ledges. The fire below is lethal. Ice briefly
freezes the boss and can freeze the small eagles.

[Boss arena preview](Documentation/BossArena-Preview.png) |
[Code quality changes](Documentation/CodeQuality/Sprint5-CodeQuality.md)
