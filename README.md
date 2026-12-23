<p align="center">
  <img src="Assets/Art/AppIcon.png" width="160" alt="Kara Pati'nin İksir Dükkânı app icon">
</p>

<h1 align="center">Kara Pati'nin İksir Dükkânı</h1>

<p align="center">
  <i>A cozy, cat-themed merge &amp; story game for mobile, built in Unity 6.</i><br>
  <i>Kedi temalı, hikâyeli bir mobil birleştirme (merge) oyunu.</i>
</p>

<p align="center">
  Unity 6.6 · C# · uGUI · URP 2D · Android (IL2CPP / ARM64)
</p>

---

## About

Kara Pati is a black cat who runs a witch's potion shop. Ghost customers place
orders, and the player merges herbs, mushrooms, crystals and yarn on a 7×9 board,
brews potions in an alchemy pot and repairs the shop chapter by chapter. Mischievous
kittens wander the board and nap on items. A kitten that comes to visit first shows once what its colour likes to do. The game is in Turkish and English.

**Hand-drawn art on a code-built game.** The cats, customers, items, icons and the shop room
are drawings by Ege Oral. The interface is built from C#, the pieces that have no drawing yet
are painted at runtime with signed distance field shapes, and the sound effects and music are
synthesized by a Python script.

## Features

- **Merge board.** 7×9 grid with drag-and-drop merging, generators (cauldron and
  chest) that can be upgraded to level 5 for better drop chances, a storage box
  and an item info screen that shows the full level chain and where each item comes from.
- **Kara Pati at the counter.** She watches the customers, is glad with you, dozes off when nothing happens,
  and shows the next useful job when you tap her (`CounterCat.cs`, `NextJob.cs`).
- **Alchemy pot.** Drop two ingredients into the pot to brew one of six potion
  recipes. Brewing runs on a real-time timer and continues while the app is closed.
- **Ghost orders.** Ghost customers ask for specific items and potions and pay out
  gold and stamps.
- **Story.** Twelve chapters with restorable scenes, hands-on repairs in every chapter
  (rub, drag, turn, trace, find, repeat a tune; no timer, no fail), hidden clues, a case file,
  chapter reward chests, an open question at the end of chapters 1 to 11 and an ending after chapters 6, 9 and 12. After the last one the list shows the nearest friendship and the next unfinished job. XP comes only from the story, never from
  merging, so the economy stays balanced.
- **Witch's Tower.** A six-floor tower that scrolls vertically. Floors are unlocked
  with gold. You feed Kara Pati and give her water; a happy cat earns 10% bonus gold.
- **Free decoration.** Buy ornaments from the shop, then place, drag, flip and
  layer them anywhere on a floor. Your inventory and layout are saved.
- **Live systems.** Daily reward calendar, a seven-day Pumpkin Festival event with
  a reward track, ghost bubbles and an energy system that regenerates over time.
- **Balance.** All numbers stand in `Core/Economy.cs` (energy, Paw Seals, first five orders
  of a day, bowls, Night Basket, Big Wish) and beside the repairs in `Core/GameData.cs`.
  Counters for tuning are kept in the save and never leave the device.
- **Onboarding.** A four-step first-run tutorial with a pointing paw.
- **Sound.** Eight-voice SFX pool with per-sound volume and slight pitch variation,
  plus a looping music-box waltz. Three sound modes: all on, music off, silent.
- **Reduce motion.** A setting that stops shaking, springing and swaying; everything that carries information stays.
- **Save safety.** Saves are JSON in PlayerPrefs with an automatic backup slot and
  validation, and the game refuses to overwrite a save with an empty board.

## Technical highlights

| Area | Approach |
| --- | --- |
| UI | The whole interface is built from C# at runtime with uGUI on a 1080×2060 reference canvas. There are no prefabs or scene-authored UI. |
| Art | Drawings are loaded from `Assets/Resources`. Where one is missing, `ProcArt*.cs` rasterizes SDF shapes (circles, ellipses, rounded boxes, rings, polygons, line segments) into a sprite instead. The adaptive app icon is generated the same way. |
| Audio | `Tools/make_sounds.py` synthesizes every WAV (envelopes, FM bells, noise bursts, a 16-bar waltz). |
| Time | Brewing, energy and the cat's bowls store UTC ticks, so progress continues offline. |
| Animation | A small custom tween runner (`Tween.cs`) drives screen cross-fades, pops and the chapter curtain. `Feel.cs` is the one place for how merging, serving, a fulfilled wish and a refusal feel. |
| Input | Ornaments in the tower implement the drag handlers themselves, so dragging an ornament wins over scrolling the tower. |
| Tooling | An editor menu (`KaraPatiSetup.cs`) builds the Android APK (adaptive icons, IL2CPP ARM64) and adds debug cheats for testing. |

About 26,100 lines of C# across 74 scripts.

## Project structure

```
Assets/
  Scripts/
    Core/     data model, save format, procedural art, sound, tweening, languages, UI helpers
    Game/     board, orders, story scenes, tower, panels, tutorial
    Editor/   build menu and test tools
  Resources/
    Cats/ Customers/ Items/ Icons/ Rooms/ UI/   drawings
    Audio/   generated WAV files
    Fonts/   Sour Gummy, Nunito, Baloo 2 (SIL Open Font License)
    Lang/    strings.csv, one column per language
  Tests/Editor/      the tests (see below)
Docs/                story notes and the balance sheet (DengeSayilari.md)
ArtRaw/              the original drawing sheets
Tools/
  make_sounds.py     sound and music generator
  loc_extract.py     collects the game texts into strings.csv
  slice_customers.py cuts the customer sheets into sprites
  scene-cut/         cut.js: a room and one patch per task from the before/after drawings; pieces.js: the loose pieces
  serve-web.js       serves the web build on this computer
  pack-web.js        packs the web build for a private page
```

## Running it

1. Install **Unity 6.6** (6000.6.x) with Android Build Support.
2. Open the project folder in Unity Hub and open `Assets/Scenes/SampleScene`.
3. Press Play. Use a portrait Game view (for example 1080×1920).
4. To build for a phone, use **KaraPati → Android APK Oluştur**.
5. To try it in a phone browser, copy the project and run **KaraPati → Web Sürümü Oluştur** in the copy.

## Tests

**Window → General → Test Runner → EditMode → Run All** plays the real game: old saves are loaded, the 96 tasks are done one
after the other, the Night Basket and the bowls meet a moved clock, and every balance number is compared with
`Docs/DengeSayilari.md`. A run takes about eight minutes. `AllTasksByFinger` does every task with a simulated finger (about
ten minutes) and runs only when it is selected itself.

The same from a command line, with the editor closed:

```
Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml -logFile test.log
```

The tests never touch your own save. While they run, `Core/Prefs.cs` gives every PlayerPrefs key another name; after a crash
that switch is gone and there is nothing to restore. The tests are editor code, so none of this is in a build.

## Development

This is a personal project. I designed the game and its systems, directed the
features, and playtested and balanced every build. The code was written in
collaboration with Claude (Anthropic), which I used as an AI pair programmer.

## Status

Work in progress. Planned next: a more
interactive story.
