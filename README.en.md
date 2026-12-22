<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (current)" src="https://img.shields.io/badge/English-Current-1f6feb?style=for-the-badge"></a>
</p>

# Ali Baba's Treasure

Adds a keycard and keys that open every door, plus reusable passes for The Lab and The Labyrinth, to the flea market.

**Built for SPT 5.0** · **Author:** R_F · **License:** MIT ([LICENSE](LICENSE))

On SPT 4.1, use the [previous release (1.5.0)](https://github.com/danyhappy564-cmyk/Ali-babas-Treasure/releases/tag/1.5.0). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/Ali-babas-Treasure/tree/refs/heads/4.1).

**Concept:** TheBoogle — [SkeletonKeySPT](https://github.com/TheBoogle/SkeletonKeySPT). Written from scratch, no code was taken from it.

## Changelog

The full changelog (8 entries) is in the [`changelog/`](changelog/) folder (latest file: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md), Korean).

## Items

| | Ali Baba's Keycard | Ali Baba's Key | Ali Baba's Marked Key | Ali Baba's Labs Pass | Ali Baba's Labyrinth Pass |
|---|---|---|---|---|---|
| Opens | Doors with a card reader and every lock that takes a keycard | Every mechanical lock except marked rooms (doors, car trunks, locked boxes, switches) | The 7 marked rooms | Nothing | Nothing |
| Entry | — | — | — | The Lab | The Labyrinth |
| Default price | 5,000,000₽ | 3,000,000₽ | 8,000,000₽ | 2,000,000₽ | 1,500,000₽ |
| Default uses | 10 | 10 | 10 | 10 entries | 10 entries |

- All five are sold **on the flea market only**. The flea opens at the level the game sets.
- As with any other item, offers vary by up to 20% around the price you set.
- If you carry the real key, the real key is used first.
- Which item opens a lock depends on the kind of key the lock asks for, so doors for keys added by other mods follow the same rule. Modded keys with `marked` in their English name count as marked room keys.
- Carry a pass **on you** (pockets, special slots) to enter. Each entry takes one use, and the pass disappears after the last one.
- Extracts that require you to hold a key accept these items too. That does not take a use.
- At 0% they never appear on maps, in containers or on bots. Fence, airdrops and the scav case never hand them out, whatever the chance.

## F12 settings

Press **F12** in game → `Ali Baba's Treasure`. Pick Korean or English in `00. Language · 언어` at the top, then close and reopen the F12 window.

Every item has the same six settings.

| Setting | Range | Default | Applies |
|---|---|---|---|
| Flea market price (₽) | 10,000 – 50,000,000 | see above | At once (offers are relisted) |
| Number of uses | 1 – 100 | 10 | At once |
| Unlimited uses | on/off | off | At once |
| Map floor chance (%) | 0 – 100, steps of 0.1 | 0 | Next raid |
| Container chance (%) | 0 – 100, steps of 0.1 | 0 | Next raid |
| Bot carry chance (%) | 0 – 100, steps of 0.1 | 0 | Next bot that spawns |

- **Map floor**: the chance each time a floor spot that can hold a key picks its item.
- **Containers**: the chance each time a container that can hold keys fills a slot. There are many slots, so this gives far more than the floor does. Start at 0.1%.
- **Bots**: the chance for each bot to carry one. Player scavs are left out.
- Icebreaker has no spot that holds keys, so floor and container chances do nothing there.
- `Reset all spawn chances` sets the chances of all five items to 0.
- `Debug mode` writes what each lock decided and the uses left to `BepInEx/LogOutput.log`, and the number of map spots to the server log.
- Settings are saved on the server in `user\mods\AlibabaTreasure\config\config.json`.

## Installation

Unpack `AlibabaTreasure-2.0.0.zip` into your SPT folder. It holds both the server and the client part, and **both are needed**.

| Part | Location |
|---|---|
| Client | `BepInEx\plugins\AlibabaTreasure` |
| Server | `SPT_Runtime\user\mods\AlibabaTreasure` |

The server log shows `[AlibabaTreasure] registered 5 item(s)` when it is working.

## What has been checked

- In game: a marked room door, a normal door (the key disappears after its last use), a card reader, uses saved after the raid, F12 settings saved on the server.
- On the server: flea offers and prices of all five items, floor and container spawns on 12 maps, bots carrying them, nothing at 0%, changed settings applying at once.
- Not yet checked in game: entering The Lab or The Labyrinth with a pass, and extracts that require a key.

## Known limits

- If you lower the number of uses below what a pass has already used, that pass no longer disappears by itself on entry.
- If another mod uses the same item ID, the server log shows a warning and that item is skipped.

## Build

```
dotnet build client/AlibabaTreasure.Client.csproj -c Release
dotnet build server/AlibabaTreasure.Server.csproj -c Release
```

Building the server project creates `release/AlibabaTreasure-<version>.zip` with the client included. No game install is needed.

## License

MIT. See [LICENSE](LICENSE).
