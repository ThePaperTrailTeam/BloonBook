# BloonBook

BloonBook is a BTD6 mod. It shows your profile as a book that you can edit.
You can change your currencies, unlocks, maps, towers, powers, instas, medals, and stats.
You can export the profile to a file and import it again.
An agent or a script can also change the profile through the inbox folder.

Please support Ninja Kiwi. Buy the content that you use if you can.

## Features

- 19 categories: General, DLC, Towers, Heroes, Skins, Maps, Co-Op Maps, Powers, Instas,
  Trophy Store, Banners, Achievements, Artifacts, Social Season, Online Modes, Stats,
  Towers Placed, Tower Stats, and Legends Stats.
- A search field that finds entries by name or by id, in one category or in all categories.
- "Unlock all" and "Set all" for the entries that you see.
- Buttons on a row for frequent tasks, for example "All upgrades", "All medals", and "Add 1 each".
- An editor for each map mode, each insta tier set, and each tower stat.
- An automatic backup of the full profile before each import. The mod keeps the last 20 backups.
- A book file format that a person or an agent can write by hand. See [docs/file-format.md](docs/file-format.md).
- An inbox folder that the mod imports by itself. See [docs/agents.md](docs/agents.md).

## Install

1. Install [MelonLoader](https://melonwiki.xyz/#/?id=automated-installation).
2. Download `Btd6ModHelper.dll` from the [BTD Mod Helper releases](https://github.com/gurrenm3/BTD-Mod-Helper/releases/latest).
3. Download `BloonBook.dll` from the [BloonBook releases](https://github.com/ThePaperTrailTeam/BloonBook/releases/latest).
4. Put the two DLL files in the `Mods` folder of the game.
5. Start the game.

## Use

1. Open the settings from the main screen.
2. Click the BloonBook button in the bottom right corner.
3. Pick a category, or search.
4. Click the edit button of an entry to change it. Click the red button to reset it.

The mod writes its files in the `BloonBook` folder of the game folder:

| Path | Contents |
| --- | --- |
| `exports/` | The files that you export. |
| `backups/` | The backups that the mod writes before each import. |
| `inbox/` | Put a book file here. The mod imports it in 2 seconds, when you are not in a match. |
| `inbox/done/` | The imported inbox files and a result file for each one. |
| `state.json` | The full profile as a book file. The mod writes it at profile load, when the menu closes, and after each import. |
| `reference.md` | Each category and entry id, with the type and the current value. |

## Build

1. Install the .NET 8 SDK or later.
2. Install the BTD Mod Helper in the game. It writes `btd6.targets` in your mod sources folder.
3. Clone this repository into the mod sources folder.
4. Run `dotnet build -c Release`. The build copies `BloonBook.dll` into the `Mods` folder of the game.

To build without the game, put `btd6.targets` next to `BloonBook.csproj` and give the game folder:

```bash
dotnet build -c Release -p:BloonsTD6=/path/to/BloonsTD6
```

The tests need only the .NET 10 SDK:

```bash
dotnet test tests/BloonBook.Tests
```

## Credits

BloonBook has the same function as [EditPlayerData](https://github.com/MaliciousFiles/EditPlayerData) by MaliciousFiles.
BloonBook is a new program with new code.

## License

GPL-3.0. See [LICENSE](LICENSE).
