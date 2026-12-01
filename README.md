# Wordbound

A cute low-poly 3D action RPG / dungeon crawler where **your English vocabulary is your spellbook**.
Type a word, and it becomes an attack, a shield, a heal or a curse. Harder words hit harder,
synonyms chain into combos, and when a monster shouts its attack word you counter it by casting
the **opposite** word.

This repository is a Unity 6 project. Right now it holds the language-gameplay foundation and a
greybox test room built from placeholder primitives (no art yet).

## Open it

1. Unity Hub → **Add** → **Add project from disk** → pick this folder. Choose any Unity **6000.0 LTS**
   (or newer Unity 6) editor when Hub asks for a version.
2. When Unity asks to enable the new Input System backend and restart, click **Yes**.
3. Menu **Wordbound → Create Prototype Scene**, then press **Play**.

## Play the prototype

| Input | Action |
|---|---|
| WASD / arrows | Move |
| Mouse | Aim |
| **Enter** (or Tab) | Start typing a word. Time slows down while you type. |
| **Enter** again | Cast it. Esc cancels. |
| Right-click | Recast your last phrase |
| Space | Dodge roll (brief invulnerability) |
| E | Talk to the Contract Demon (vocabulary challenge) |
| 1–9, 0 | Use vocabulary items |
| F1 | Toggle the help panel |

Try: `blaze`, `frost`, `zap`, `douse`, `shield`, `mend`, `slow`, `focus`, then phrases like
`fierce blaze`, `vast frost`, `twin bolt`, `swift lasting shield`.

## How word casting works

See [Docs/WordCasting.md](Docs/WordCasting.md) for the full design. In short:

- Every castable word lives in a JSON vocabulary list with its meaning, part of speech, synonyms,
  antonyms, difficulty (1–5), **intent** (Attack, Defend, Heal, Hinder, Empower, Modifier) and
  **element** (Fire, Ice, Water, Storm, Earth, Nature, Light, Shadow, Arcane).
- **Power** grows with difficulty tier and word length. A tier-5 word is ~3× a tier-1 word.
- **Variety**: repeating a word fades its power; casting a synonym of your last word builds a chain bonus.
- **Typos** on longer words still cast (weaker) and show the correct spelling. Short words must be exact.
- **Describing words** (`fierce`, `vast`, `swift`, `piercing`, `lasting`, `twin`) shape the spell.
- **Counters**: enemies telegraph attacks with a word. Cast its antonym for a Perfect Counter
  (big damage + stun), or a stronger element for a normal counter.
- **Learning**: first casts show the definition, mastery grows with use, and the Contract Demon asks
  definition / synonym / antonym / missing-letter questions. Progress is saved in a word journal.

## Project layout

```
Assets/Wordbound/
  Resources/Vocabulary/starter_words.json   136 starter words. Add more JSON files here.
  Scripts/Core/      Pure C# rules (no Unity): vocabulary, parser, power formula, counters,
                     word journal, challenges. Unit tested.
  Scripts/Runtime/   MonoBehaviours: WordCaster (typing + casting), combat, enemies, items,
                     Contract Demon, IMGUI placeholder HUD, PrototypeBootstrap (greybox room).
  Scripts/Editor/    "Wordbound" menu: create the prototype scene, validate vocabulary, reset journal.
  Tests/EditMode/    NUnit tests for the core rules (Window → General → Test Runner).
Docs/WordCasting.md  Design of the word-casting system and tuning knobs.
```

## Adding words

Drop a new `.json` file into `Assets/Wordbound/Resources/Vocabulary/` with the same shape as
`starter_words.json`, then run **Wordbound → Validate Vocabulary**. Later files override earlier
words with the same spelling, so a chapter can re-tune a word. All balance numbers live in
`Scripts/Core/Casting/CastingRules.cs`.
