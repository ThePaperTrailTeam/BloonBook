<div align="center">

<img src="assets/brand/banner.png" alt="BloonBook: an open book with balloons that rise out of its pages, in a dark sky" width="760">

### Your profile is a book. Open it and edit it.

_A BTD6 mod that edits the player profile, for players and for agents_

**BloonBook shows your BTD6 profile as a book that you can edit.** Change
your currencies, unlocks, maps, towers, powers, instas, medals, and stats.
Export the profile to a file and import it again. An agent or a script can
also read and change the profile through files, while the game runs.

| 19 | 20 | 2 |
|:---:|:---:|:---:|
| categories | backups that the mod keeps | seconds between two checks of the inbox |

![BTD6](https://img.shields.io/badge/btd6-58-d8261c?style=for-the-badge)
![MelonLoader](https://img.shields.io/badge/melonloader-mod-5586a4?style=for-the-badge)
![BTD Mod Helper](https://img.shields.io/badge/btd_mod_helper-needed-6d83a2?style=for-the-badge)
![C#](https://img.shields.io/badge/c%23-.net_6-512bd4?style=for-the-badge&logo=dotnet&logoColor=ffffff)
[![GPL-3.0 licence](https://img.shields.io/badge/gpl--3.0_licence-3a3f47?style=for-the-badge)](LICENSE)
[![Release](https://img.shields.io/github/v/release/ThePaperTrailTeam/BloonBook?style=for-the-badge&label=release&color=16181c)](https://github.com/ThePaperTrailTeam/BloonBook/releases/latest)
[![Ko-fi](https://img.shields.io/badge/ko--fi-support_this_project-f26a1b?style=for-the-badge&logo=ko-fi&logoColor=ffffff)](https://ko-fi.com/stivengjekaj)

<p align="center">
  <a href="#overview"><b>Overview</b></a> |
  <a href="#features"><b>Features</b></a> |
  <a href="#install"><b>Install</b></a> |
  <a href="#use"><b>Use</b></a> |
  <a href="#for-agents-and-scripts"><b>Agents</b></a> |
  <a href="#build"><b>Build</b></a> |
  <a href="docs/file-format.md"><b>File format</b></a>
</p>

</div>

---

> [!NOTE]
> **Version 1.0.0 is out.** Download it from the
> [release page](https://github.com/ThePaperTrailTeam/BloonBook/releases/tag/v1.0.0).
> It works on BTD6 version 58.

> [!IMPORTANT]
> This is a fan project. It is not from Ninja Kiwi. Please support Ninja
> Kiwi. Buy the content that you use if you can.

---

## Overview

**BloonBook** puts each part of your BTD6 profile on a page of a book. Pick
a category, find an entry, and change its value. A reset button gives an
entry the value of a new profile.

The mod writes your profile to a book file. A book file is a JSON file that
a person or an agent can read and write by hand. You export a book file
from the menu and import it again later. Before each import, the mod writes
a backup of the full profile.

The mod also checks an inbox folder. Put a book file in it, and the mod
imports it by itself. The mod writes the full profile and a list of each
entry to two files, so that an agent can read the profile without the game.

## Features

- 19 categories: General, DLC, Towers, Heroes, Skins, Maps, Co-Op Maps,
  Powers, Instas, Trophy Store, Banners, Achievements, Artifacts, Social
  Season, Online Modes, Stats, Towers Placed, Tower Stats, and Legends Stats
- A search field that finds entries by name or by id, in one category or in
  all categories
- "Unlock all" and "Set all" for the entries that you see
- Buttons on a row for frequent tasks, for example "All upgrades", "All
  medals", and "Add 1 each"
- An editor for each map mode, each insta tier set, and each tower stat
- Export to a file and import from a file. The mod asks before an export
  replaces an earlier export.
- An automatic backup of the full profile before each import. The mod keeps
  the last 20 backups.
- A book file format that a person or an agent can write by hand. See
  [docs/file-format.md](docs/file-format.md).
- An inbox folder that the mod imports by itself. See
  [docs/agents.md](docs/agents.md).

## Install

1. Install [MelonLoader](https://melonwiki.xyz/#/?id=automated-installation).
2. Download `Btd6ModHelper.dll` from the
   [BTD Mod Helper releases](https://github.com/gurrenm3/BTD-Mod-Helper/releases/latest).
3. Download `BloonBook.dll` from the
   [BloonBook releases](https://github.com/ThePaperTrailTeam/BloonBook/releases/latest).
4. Put the two DLL files in the `Mods` folder of the game.
5. Start the game.

## Use

1. Open the settings from the main screen.
2. Click the BloonBook button in the top left corner, below the back button.
3. Pick a category, or search.
4. Click the edit button of an entry to change it. Click the red button to
   reset it.

The mod writes its files in the `BloonBook` folder of the game folder:

| Path | Contents |
| --- | --- |
| `exports/` | The files that you export. |
| `backups/` | The backups that the mod writes before each import. |
| `inbox/` | Put a book file here. The mod imports it in 2 seconds, when you are not in a match. |
| `inbox/done/` | The imported inbox files and a result file for each one. |
| `state.json` | The full profile as a book file. The mod writes it at profile load, when the menu closes, and after each import. |
| `reference.md` | Each category and entry id, with the type and the current value. |

The Import button shows the files in `exports/` and in `backups/`, the
newest first. To undo an import, import a backup.

## For agents and scripts

An agent can read and change the profile while the game runs. It does not
need to click in the game.

1. Read `state.json` and `reference.md` to see the current profile and each
   entry id.
2. Write a book file with only the entries to change.
3. Write it to a temporary name, then rename it into `inbox/` with the
   `.json` extension.
4. Read the result file in `inbox/done/`.

This file gives 100000 monkey money and all medals of CHIMPS on Logs:

```json
{
  "format": "bloonbook",
  "version": 1,
  "categories": {
    "General": { "monkey_money": 100000 },
    "Maps": { "Logs": { "Hard/Clicks": { "wins": 1, "best_round": 100, "exitless": true } } }
  }
}
```

[docs/agents.md](docs/agents.md) tells the full steps, the result file, and
the rules.

## Build

1. Install the .NET 8 SDK or later.
2. Install the BTD Mod Helper in the game. It writes `btd6.targets` in your
   mod sources folder.
3. Clone this repository into the mod sources folder.
4. Run `dotnet build -c Release`. The build copies `BloonBook.dll` into the
   `Mods` folder of the game.

To build without the game, put `btd6.targets` next to `BloonBook.csproj`
and give the game folder:

```bash
dotnet build -c Release -p:BloonsTD6=/path/to/BloonsTD6
```

The tests need only the .NET 10 SDK:

```bash
dotnet test tests/BloonBook.Tests
```

| Command | Result |
| ------- | ------ |
| `dotnet build -c Release` | `BloonBook.dll` in the `Mods` folder of the game |
| `dotnet test tests/BloonBook.Tests` | The tests of the code that does not need the game |

The `Build` workflow runs the tests and builds the mod on each push. For a
tag, it also attaches `BloonBook.dll` to the GitHub release.

## Credits

BloonBook has the same function as
[EditPlayerData](https://github.com/MaliciousFiles/EditPlayerData) by
MaliciousFiles. BloonBook is a new program with new code.

## Support

If you find BloonBook useful, you can support its development here.

[![ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/stivengjekaj)

## Licence

The code is under the GPL-3.0 licence. See [LICENSE](LICENSE). This is not
an official BTD6 product. Ninja Kiwi does not approve it, and it has no
connection with Ninja Kiwi.
