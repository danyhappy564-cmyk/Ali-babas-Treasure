<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

# Ali Baba's Treasure (알리바바의 보물)

Open sesame!

**Author:** R_F · **Repository:** [danyhappy564-cmyk/Ali-babas-Treasure](https://github.com/danyhappy564-cmyk/Ali-babas-Treasure) · **License:** MIT ([LICENSE](LICENSE))
**Concept reference:** TheBoogle — [SkeletonKeySPT](https://github.com/TheBoogle/SkeletonKeySPT) (an “opens every door” key mod for SPT 3.x).
No code was reused; this was written from scratch for SPT 4.1 (the unlocking method also differs—see “How it works” below).

## Changelog

The full changelog (8 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

---

## What's included

| | Install location | Purpose |
|---|---|---|
| **Server mod** | `SPT_Runtime\user\mods\AlibabaTreasure` | Item registration, flea market offers, spawn rolls, and saved settings (`config\config.json`) |
| **Client plugin** | `BepInEx\plugins\AlibabaTreasure` | Makes doors/card readers accept these items; **BepInEx Configuration Manager (F12) settings** |

**Install both.** With only the server mod, you can buy items but cannot unlock doors; with only the client, the items do not exist.

## Items

| | 알리바바의 키카드 (Ali Baba's Keycard) | 알리바바의 열쇠 (Ali Baba's Key) | 알리바바의 마크방 열쇠 (Ali Baba's Marked Room Key) | 알리바바의 연구소 출입증 (Ali Baba's Labs Pass) | 알리바바의 래버린스 출입증 (Ali Baba's Labyrinth Pass) |
|---|---|---|---|---|---|
| Unlocks | All doors with card readers (colored Labs doors, storage rooms, etc.) and all keycard-operated locks | All mechanical locks **except marked rooms**: regular doors, car trunks, locked boxes, switches | **Marked rooms only**: Customs dorm room 314; Reserve RB-BK, RB-VO, RB-PKPM; Lighthouse shared bedroom; Streets of Tarkov abandoned factory and mysterious room | None (cannot open doors) | None (cannot open doors) |
| Extractions | Exits requiring a keycard | Exits requiring a key | Exits requiring a marked key (if any) | — | — |
| Entry | — (cannot enter Labs) | — | — | **Labs entry**, one use per entry | **Labyrinth entry**, one use per entry |
| Model | Interchange Object #11SR keycard | KIBA Arms outer door key | Dorm room 314 marked key | Labs black keycard | Labrys access keycard |
| Default price | 5,000,000₽ | 3,000,000₽ | 8,000,000₽ | 2,000,000₽ | 1,500,000₽ |
| Default uses | 10 | 10 | 10 | 10 (= 10 entries) | 10 (= 10 entries) |
| Availability | **Flea market only** | **Flea market only** | **Flea market only** | **Flea market only** | **Flea market only** |

- Uses existing game models, so **no separate asset bundles are distributed** (the same approach as the Nocturne injector).
- If you also carry the real key, **the real key is used first**. Ali Baba items lose uses only when there is no other option.
- At card readers, `알리 카드` (Ali card) appears in the usual “Try keycard” list.
- **Which item works depends on the type of key the lock originally requires**: keycards use the keycard, keys with “marked” in their name use the marked room key, and other keys use the regular key.
  The same rules therefore cover doors requiring **keys/keycards added by mods such as WTT-Backport** (e.g. Admin's key, Icebreaker's Boreas keycard, Armory key), without a separate list.
  The server finds modded keys whose English name contains “marked” and assigns them to the marked room key (server log: `marked-room key covers N key(s)`).
- **Extractions**: Ali Baba items substitute for keys/keycards that must be in your possession. Since real keys are not consumed by extracting, Ali Baba items are not consumed either.
- **Labs entry**: Carry the Labs Pass **in your equipped inventory (pockets, special slots, etc.)**. **One use is consumed per entry**; the item disappears when exhausted (unlimited items do not lose uses).
  If you also carry a real single-use access card, the game uses whichever it finds first.
- **Labyrinth entry**: Works the same with the Labyrinth Pass, in place of the Labrys access keycard. Labs and Labyrinth passes cannot be used for each other's map.
- **Tooltips**: Passes show 남은 입장 횟수 3/10회 (“Entries left 3/10” in English); other items use the game's normal remaining-uses text. Unlimited items show 무제한 (Unlimited).
  Changing uses/unlimited in F12 immediately updates items you already own.
- Passes are also keycards and appear in card readers' “Try keycard” list, but do not open doors when tried, like any incorrect card.
- Under SPT defaults, the flea market unlocks at **level 15**.

### Preventing free sources

With the default spawn chance of 0%, items do not appear in any of these sources:

- Loose map loot, all containers (including marked rooms), and bot inventories (Scavs, PMCs, bosses): at 0%, they are not added to loot tables at all.
- Fence, airdrops, Scav Case, and random PMC loot: always on SPT's reward blacklist, regardless of spawn chances.
- Quest rewards and hideout crafts: not present to begin with.

## BepInEx Configuration Manager (F12) settings

In-game, press **F12** → `Ali Baba's Treasure`. Choose Korean/English under **`00. Language · 언어`** at the top (Auto = Korean on Korean Windows, English otherwise). After changing language, **close and reopen the F12 window**.
This setting always shows both languages, so English users can find it even while the UI is Korean.
Check **`모든 등장 확률 0으로 · Reset spawn chances`** in the same category to reset all items' spawn chances to 0 (it unchecks itself).

### Debug mode (testing and issue reports)

Enable **`디버그 모드 · Debug mode`** in the same category to log the decision process. Keep it off normally (performance impact is minimal, but logs grow longer).

| Location | Logged information (line prefix) |
|---|---|
| `BepInEx/LogOutput.log` | `[Alibaba] Lock '…' wants …` — required key, substitute Ali Baba item, and whether you carry it |
| | `[Alibaba] Unlock '…' … accepted / rejected` and `-> after use 9/10 left` — unlock acceptance/rejection, uses before/after, and disappearance when exhausted |
| | `[Alibaba] Extract '…' wants …` — whether the Ali Baba item satisfied an extraction condition |
| | `[Alibaba] … max uses set to …`, `Sending settings…`, `Server answered…` — use limits applied and settings exchanged with the server |
| Server console/log | `[AlibabaTreasure] [debug] <맵>: N loose-loot spot(s) that can hold keys now include …` — number of spots added to that map's table |
| | `[debug] <맵>: no treasure drawn into this raid's loot` — none rolled this raid (if rolled, `this raid's loot holds …` appears regardless of debug mode) |

- Repeated identical results, such as continuing to look at the same door, are logged only once.
- Labs/Labyrinth entry consumption has no separate log. After entering, check 남은 입장 횟수 (Entries left) in the pass tooltip.

Each item (`01. 알리바바의 키카드` (Ali Baba's Keycard), `02. 알리바바의 열쇠` (Ali Baba's Key), `03. 알리바바의 마크방 열쇠` (Ali Baba's Marked Room Key), `04. 알리바바의 연구소 출입증` (Ali Baba's Labs Pass), `05. 알리바바의 래버린스 출입증` (Ali Baba's Labyrinth Pass)) has the same six settings.
For passes, 사용 가능 횟수 (Available uses) means **number of entries**.

| Setting | Range | Default | Applies |
|---|---|---|---|
| 플리마켓 가격 (₽) (Flea market price) | 10,000 ~ 50,000,000 | 5,000,000 / 3,000,000 / 8,000,000 / 2,000,000 / 1,500,000 | Immediately: replaces existing offers at the new price |
| 사용 가능 횟수 (Available uses) | 1 ~ 100 | 10 | Immediately, starting with the next door unlocked |
| 무제한 사용 (Unlimited uses) | On/Off | Off | Immediately (ignores use count when enabled) |
| 맵 바닥 등장 확률 (%) (Loose loot spawn chance) | 0 ~ 100, **0.1 increments** | **0 (never)** | Next raid |
| 컨테이너 등장 확률 (%) (Container spawn chance) | 0 ~ 100, **0.1 increments** | **0 (never)** | Next raid |
| 봇 소지 확률 (%) (Bot possession chance) | 0 ~ 100, **0.1 increments** | **0 (never)** | Newly generated bots |

- **What chances mean** (LotsofLoot-style weights in map loot tables)
  - Loose loot: whenever an item is selected at **a spot capable of spawning keys/keycards** (including marked rooms), this item has that chance. It is not added to spots that cannot spawn keys.
  - Containers: whenever **a container type that can contain keys** (jackets, drawers, duffle bags, dead Scavs) fills a slot, this item has that chance.
  - Bots: **each bot** has that chance to carry one. With dozens of bots per raid, even 1% appears fairly often. Player Scavs are excluded.
- **Approximate frequency** (expected items per raid from default SPT 4.1.6 map data, per item type; loot mods such as LotsofLoot increase this)

  | Map | Loose 0.1% | Loose 1% | Containers 0.1% | Containers 1% |
  |---|---|---|---|---|
  | Customs | 0.01 (1 per 100 raids) | 0.09 (1 per 11 raids) | 0.11 (1 per 9 raids) | 1.1 |
  | Reserve | 0.01 | 0.05 (1 per 20 raids) | 0.37 (1 per 3 raids) | 3.7 |
  | Streets of Tarkov | 0.01 | 0.15 (1 per 7 raids) | 0.65 (1 per 2 raids) | 6.5 |

  Containers yield items much more often than loose loot (100~650 key-capable container slots per raid versus 5~15 loose-loot selections).
- For small values such as 0.1%, **type the number directly** into the box beside the slider.
- Settings are **saved in the server's `config\config.json`**, persisting across server restarts. Starting the game reads the server values into F12.

## Installation

1. Extract the server ZIP (`AlibabaTreasure-Server-1.5.0.zip`) and client ZIP (`AlibabaTreasure-Client-1.5.0.zip`) directly into `E:\SPT 4.1` (the ZIP folder structures are `SPT_Runtime\user\mods\...` and `BepInEx\plugins\...`).
2. Start the server once to create `SPT_Runtime\user\mods\AlibabaTreasure\config\config.json`.
3. Server log lines resembling `[AlibabaTreasure] registered 5 item(s)` and `Raid entry accepted on: laboratory, labyrinth` indicate normal setup.
4. Updating older versions: new item sections (marked room key, Labs Pass, Labyrinth Pass) are added automatically to `config.json` with defaults. The regular key price saved by 1.0.0 (6,000,000) remains unchanged; adjust it in F12.

## How it works (optional reading)

- **Items**: At server startup (`Preload`), clones Interchange's #11SR card, KIBA Arms key, 314 marked key, Labs black card, and Labrys card into five new items. Names/descriptions are Korean when the game is Korean, otherwise English.
- **Unlocking**: The game checks whether “carried key ID == required door ID”. Only when using an Ali Baba item, the client plugin briefly changes the door's required ID to that Ali Baba item's ID **at the moment of this check**, then restores it. **The game's original code** handles use consumption and disappearance when exhausted. (The original SkeletonKey inserted a comparison into the middle of game code.)
- **Extractions**: Post-processes the game's item-possession extraction check (`HasItemRequirement`): if the required item is a key/keycard and you have the corresponding Ali Baba substitute, the check passes.
- **Labs/Labyrinth entry**: The server adds the Labs Pass to the entry-key list for maps accepting single-use Labs access cards (Labs), and the Labyrinth Pass for maps accepting the Labrys card (Labyrinth). The game uses this list both for menu entry checks and use consumption at raid start, so its original code also handles consumption.
- **Map spawns**: Uses the same approach as LotsofLoot's extra marked-room loot. Whenever the server reads map loot tables (through a converter), it adds Ali Baba items to existing key/keycard loose-loot candidate lists and container-type lists with weight `원래 합계 × p / (100 − p)` (original total × p / (100 − p)), giving exactly p% of that draw. The original generator handles placement and slot fitting, preventing overlap; LotsofLoot remains compatible and its multipliers still apply. Changing chances in F12 clears cached tables to use new values next raid. Server logs report actual appearances with `this raid's loot holds …`.
- **Bots**: During inventory generation, while slot calculation is active, inserts into free space in pockets → rig → backpack order. If no space exists, nothing is added.

## Known limitations / Verification status

- 2026-10-10 21:51: The author tested 1.5.0 in-game and reported it “works well” (the publicly released version). “Unverified” statements below are historical records from each version.
- As of 2026-10-10, **the build passed, but in-game behavior was unverified**. Server loot replacement and settings communication JSON were checked with container harness runs; door unlocking, bot possession, and the F12 UI were expected from code but unverified.
- 2026-10-10 1.5.0: Harness-checked loot-table injection (only key-capable spots, exact proportions, no duplication on regeneration) and appearance reporting; actual raid spawns unverified.
- 2026-10-10 1.3.0: Harness-checked settings communication for five items and Labyrinth entry-list addition; actual entry and tooltips unverified.
- 2026-10-10 1.2.0: Harness-checked four-item settings, old-config compatibility, and Labs entry list (Labs only, not Labyrinth); actual entry/consumption unverified.
- 2026-10-10 1.1.0: Harness-checked three-item settings, 1.0.0 config compatibility, and entry-key list addition; extractions, Labs entry, and marked-room classification expected from code but unverified.
- Most key-required extractions are simply behind locked doors and are **handled through unlocking**. Possession-only key extraction requirements are defined in map files, not SPT server data, so their maps/counts were not established. If present, the post-processing above should allow them (unverified). Hand-over-item requirements, such as money for vehicle extractions, are not covered.
- If F12 lowers a pass's use limit below its current consumed count, entry will no longer remove the card, because the game's entry consumption code removes it only on exact equality (door use still removes it normally).
- If another mod uses the same item ID, the server logs a warning and skips registration.

## Building from source

```
dotnet build server -c Release      # 서버 모드 + release\AlibabaTreasure-Server-1.5.0.zip
dotnet build client -c Release      # 클라 플러그인 + release\AlibabaTreasure-Client-1.5.0.zip
```

- Default game path: `E:\SPT 4.1` (`Directory.Build.props`). Override with `-p:SptRoot=경로` (path) or `local.props`.
- Windows builds copy output directly to the install locations above (use `-p:SkipDeploy=true` if the game/server is running).
- Server: `net10.0`; client: `netstandard2.1`. The client references the game's `Assembly-CSharp`, `Comfort`, `ItemComponent.Types`, `Sirenix.Serialization`, and BepInEx/Harmony.

## License

MIT — see [LICENSE](LICENSE). Thanks to the concept reference, TheBoogle's SkeletonKeySPT.
