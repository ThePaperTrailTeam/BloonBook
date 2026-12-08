# Use BloonBook from an agent or a script

An agent can read and change the profile while the game runs. It does not need to click in the game.

## Read the profile

1. Read `BloonBook/state.json`. It is the full profile as a book file.
2. Read `BloonBook/reference.md`. It lists each category, each id, the type, and the current value.

The mod writes these two files at profile load, when the menu closes, and after each import.

## Change the profile

1. Write a book file with only the entries to change. See [file-format.md](file-format.md).
2. Write it to a temporary name, then rename it into `BloonBook/inbox/` with the `.json` extension.
   A rename makes sure that the mod does not read a half-written file.
3. Wait. The mod checks the inbox each 2 seconds, when the profile is loaded and the player is not in a match.
4. Read the result file in `BloonBook/inbox/done/`. Its name is `<name>.<time>.result.json`.

The mod moves the imported file to `inbox/done/` too.
Before each import, the mod writes a backup of the full profile in `BloonBook/backups/`.

### Example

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

### Result file

```json
{
  "succeeded": true,
  "applied": 2,
  "skipped": [],
  "failed": []
}
```

- `applied` is the number of entries that changed.
- `skipped` lists the ids that this version does not know.
- `failed` lists the ids that the mod knows, but with a value that it cannot use. Each item has a message.
- `succeeded` is false if `failed` is not empty.

## Undo a change

Copy a file from `BloonBook/backups/` into `BloonBook/inbox/`. The mod imports the full backup.

## Rules

- Do not change the profile files of the game directly. Use the inbox.
- Do not change the profile during a match. The mod waits until the match ends.
- Find ids in `reference.md`. Do not guess them. An id does not change between versions of the mod.
