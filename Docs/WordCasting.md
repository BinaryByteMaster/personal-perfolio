# Word casting design

Goal: **fun first**. The player should feel like a wizard whose vocabulary is their power, and
learning should happen because it makes you stronger, not because a quiz interrupts the game.

## Typing, not menus

Players **type** words (Enter → type → Enter). Typing is the fantasy ("I said *inferno* and the
room caught fire") and it is what actually builds spelling and recall. To keep the action fair:

- Time slows to 20% while the prompt is open, for up to 6 real seconds (Hourglass adds 3).
- Right-click recasts your last phrase, so you are not forced to type every single attack.
- Movement is locked while typing, so letters never move the wizard.

A choose-from-a-wheel mode (for gamepad / Steam Deck / younger players) can sit on top of the same
engine later: it would call `WordCastingEngine.Evaluate` with the chosen word.

## From word to spell

1. **Parse** (`SpellParser`): split into words, match each against the vocabulary. One *core* word
   plus up to two *describing* words (modifiers), in any order. Unknown words fizzle with a hint;
   no mana is spent.
2. **Compose** (`SpellComposer`): compute power and shape.
3. **Commit** (`WordCastingEngine.Commit`): after mana is paid, record history and the word journal.
4. **Execute** (`SpellEffects`): spawn the projectile, shield, heal, debuff or buff.

### Intents

| Intent | Effect | Examples |
|---|---|---|
| Attack | Projectile of the word's element | blaze, frost, zap, douse, thorn, smite |
| Defend | Shield that absorbs damage | shield, guard, barrier, fortify, sanctuary |
| Heal | Restore health | heal, mend, soothe, restore, rejuvenate |
| Hinder | Slow + expose enemies in an area | slow, snare, entangle, dazzle, paralyze |
| Empower | Boost your spell power (Storm words also add speed) | focus, rally, hasten, inspire |
| Modifier | Shapes the core word | fierce, vast, swift, piercing, lasting, twin |

### Power formula (all numbers in `CastingRules`)

```
power = 10 × tier(difficulty) × (1 + 0.04 × letters beyond 4)
      × repeat penalty        (1.0, 0.75, 0.55, 0.4 for 0/1/2/3+ uses in the last 6 casts)
      × synonym chain bonus   (+25% per link, max 3; Synonym Scroll doubles it)
      × discovery bonus       (+20% the first time you ever cast a word)
      × mastery bonus         (+5% per mastery level, 0–3)
      × typo penalty          (×0.7 unless Grammar Shield)
      × modifiers             (Mighty ×1.35, Area ×0.8 + radius, Twin ×0.65 each ×2)
      × outside buffs         (Empower, Fluency Potion, pet resonance +15%)
tier = 1.0, 1.35, 1.8, 2.4, 3.2
mana = 4 + 0.35 × power before buffs + 4 per modifier
```

Why: harder words are worth learning; repeating "zap" forever is weak; knowing synonyms is a combo
system; typos still work (no frustration) but the correct spelling is always shown.

### Elements

Water > Fire, Earth · Fire > Ice, Nature · Ice > Water · Nature > Earth · Earth > Storm ·
Storm > Water · Light ⇄ Shadow · Arcane is neutral. Strong ×1.5, weak ×0.6, same element ×0.5.

### Counters (the antonym loop)

Enemies shout their attack word during a wind-up ("IGNITE!", "SHATTER!", "DRAIN!"). Casting:

- an **antonym** of that word → **Perfect Counter**: 2× power damage and a 2s stun
  (`ignite` ↔ `douse`/`extinguish`, `shatter` ↔ `mend`/`restore`, `freeze` ↔ `melt`/`thaw`,
  `drain` ↔ `replenish`/`restore`, `wither` ↔ `bloom`/`flourish`, `darken` ↔ `illuminate`/`shine`).
  Even a heal word counts, because the *meaning* is what matters.
- a spell of a **stronger element** → normal Counter: interrupt + short stun.

Slowing an enemy (Hinder) stretches its wind-up, buying time to type the counter. Every enemy word
in the vocabulary must have at least one castable antonym (a unit test enforces this).

## Learning layer

- **Word journal** (`WordJournal`): discovered words, casts, typos, challenge results, mastery 0–3.
  Saved to `persistentDataPath/word_journal.json`. This is the data for the hub **Library**.
- **First cast** of any word posts its definition to the feed.
- **Contract Demon / Contract Scroll** (`ChallengeGenerator`): definition → word, pick the synonym,
  pick the antonym, fill missing letters. Wrong answers always show the right answer and meaning.

## Vocabulary items

| Item | In combat | In a challenge |
|---|---|---|
| Dictionary | Defines the enemy's attack word and lists castable opposites (or teaches 2 new words) | Shows first letter, part of speech and meaning |
| Synonym Scroll | Lists synonyms of your last word; chain bonus ×2 for 20s | — |
| Antonym Mirror | Auto-reflects the next attack word and names its opposites | — |
| Grammar Shield | Next 3 typos cast at full power | Forgives one wrong answer |
| Letter Crystal | Shows a letter pattern of a counter word | Reveals a missing letter |
| Hourglass | +3s typing time for 30s | +10s |
| Fluency Potion | +30% word power for 30s | — |
| Experience Tome | +50% XP for 60s | — |
| Phoenix Feather | Revives once at 50% health (automatic) | — |
| Contract Scroll | Starts a 3-question challenge anywhere (harder words, bigger reward) | — |
| Translation Rune | New words also show a translation (needs `translations` in the word data) | — |
| Word Chest | Teaches a new word + gives a random item | — |

## Next steps

- Replace IMGUI with the real UI and primitives with the low-poly art.
- Word wheel input mode for controllers and accessibility settings (typing time, dyslexia-friendly font).
- Bigger vocabulary per chapter (tags `ch1`…`ch5` are already in the data) and translations.
- Pets with word-triggered skills; Library screen reading the word journal; shop and rest hub.
- Optionally accept *any* real English word as a weak Arcane bolt via a general dictionary list.
