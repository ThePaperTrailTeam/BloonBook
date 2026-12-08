# The book file format

A book file is a JSON file. The mod writes it when you export, and in `state.json`.
The mod reads it when you import, and from the inbox folder.

## Shape

```json
{
  "format": "bloonbook",
  "version": 1,
  "game": "52.1",
  "categories": {
    "General": {
      "monkey_money": 50000,
      "btd6_doublecashmode": true,
      "rank": 160
    },
    "Maps": {
      "Logs": {
        "Hard/Clicks": { "wins": 1, "best_round": 100, "exitless": true }
      }
    }
  }
}
```

- `format` must be `bloonbook`.
- `version` is the version of the file format. The mod refuses a version that is newer than it knows.
- `game` is the game version that wrote the file. The mod does not read it.
- `categories` has an object for each category. Each object has a value for each entry id.

A file can have only some categories and only some entries.
The mod changes only the entries that the file has.
The mod skips an id that it does not know, and tells you in the result.

## Values

The `reference.md` file lists each id, its type, and its current value.

| Type | Value |
| --- | --- |
| `number` | A whole number. Text such as `"1,000"` also works. |
| `toggle` | `true` or `false`. Text such as `"yes"` and `"off"` also works. |
| `choice` | The save value of one option. The reference lists the options. |
| `knowledge` | `{ "points": 10, "owned": ["knowledge id"] }`. A number sets only the points. |
| `tower` | `{ "xp": 1000, "upgrades": ["upgrade id"] }`. A number sets only the XP. |
| `power` | `{ "count": 10 }`. A number sets the count. |
| `power_pro` | `{ "count": 10, "pro_tier": 3 }`. The tier is from 0 to 3. |
| `instas` | `{ "5-2-0": 3, "0-0-0": 1 }`. One count for each tier set. |
| `map` | `{ "Easy/Standard": { "wins": 1, "best_round": 40, "exitless": false } }`. |
| `stats` | `{ "totalPopCount": 1000 }`. One number for each stat key. |

### Lists in an object

In `owned` and `upgrades`, the list is the full set.
The mod adds each id in the list, and removes each known id that is not in the list.
To change only the number, leave out the list.

### Locked entries

Some entries are locked, for example a tower that you did not unlock.
A locked entry has the value `"locked"` in an export.
When you import `"locked"`, the entry does not change.
When you import any other value, the mod unlocks the entry first.

## Map modes

The map mode keys are:
`Easy/Standard`, `Easy/PrimaryOnly`, `Easy/Deflation`,
`Medium/Standard`, `Medium/MilitaryOnly`, `Medium/Reverse`, `Medium/Apopalypse`,
`Hard/Standard`, `Hard/MagicOnly`, `Hard/AlternateBloonsRounds`, `Hard/DoubleMoabHealth`,
`Hard/HalfCash`, `Hard/Impoppable`, `Hard/Clicks`.

`Hard/Clicks` is CHIMPS. `exitless` is true when you won without a load of a save.

## Insta tier sets

A tier set is three numbers, one for each upgrade path, for example `5-2-0`.
Only two paths can have upgrades, and only one path can be above tier 2.
Each tower has 64 tier sets.
