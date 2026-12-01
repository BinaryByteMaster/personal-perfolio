using System;

namespace Wordbound.Core
{
    /// <summary>Things outside the typed words that change a cast (items, buffs, pets).</summary>
    public sealed class CastModifiers
    {
        /// <summary>Fluency Potion, Empower spells, Contract skills. 1 = no change.</summary>
        public float PowerMultiplier = 1f;
        /// <summary>Grammar Shield: typos cast at full power.</summary>
        public bool ForgiveTypos;
        /// <summary>Synonym Scroll: chain bonus counts double.</summary>
        public bool DoubleSynonymBonus;
        /// <summary>Element of the active pet companion, if any.</summary>
        public Element? CompanionElement;

        public static readonly CastModifiers None = new CastModifiers();
    }

    /// <summary>
    /// Pure function from a parsed phrase + history to a <see cref="SpellResult"/>.
    /// No Unity types here so it can be unit tested and balanced in isolation.
    /// </summary>
    public sealed class SpellComposer
    {
        readonly WordDatabase _db;
        readonly CastingRules _rules;

        public SpellComposer(WordDatabase db, CastingRules rules = null)
        {
            _db = db;
            _rules = rules ?? CastingRules.Default;
        }

        public SpellResult Compose(ParsedSpell parsed, CastHistory history, WordJournal journal, CastModifiers mods = null)
        {
            mods = mods ?? CastModifiers.None;
            if (parsed == null || !parsed.Ok) return Fizzle(parsed);

            var core = parsed.Core.Entry;
            var r = new SpellResult
            {
                Success = true,
                ParseStatus = ParseStatus.Ok,
                Core = core,
                Intent = core.Intent,
                Element = core.Element,
            };

            // 1. Base power: harder and longer words hit harder.
            float power = _rules.basePower * _rules.TierMultiplier(core.Difficulty);
            int extraLetters = Math.Max(0, core.Word.Length - _rules.lengthBonusFrom);
            power *= 1f + extraLetters * _rules.lengthBonusPerLetter;

            // 2. Variety: repeating the same word fades; synonyms chain upward.
            r.RepeatCount = history?.TimesRecentlyCast(core.Word) ?? 0;
            power *= _rules.RepeatMultiplier(r.RepeatCount);
            if (r.RepeatCount >= 2) r.Bonuses.Add($"'{core.Word}' is wearing out. Try a synonym!");

            string last = history?.LastWord;
            if (last != null && _db.AreSynonyms(last, core.Word))
            {
                r.SynonymChain = Math.Min(_rules.maxSynonymChain, (history?.CurrentChain ?? 0) + 1);
                float bonus = _rules.synonymChainBonus * r.SynonymChain * (mods.DoubleSynonymBonus ? 2f : 1f);
                power *= 1f + bonus;
                r.Bonuses.Add($"Synonym chain x{r.SynonymChain}! ({last} ~ {core.Word})");
            }

            // 3. Learning progress.
            if (journal != null)
            {
                if (!journal.IsDiscovered(core.Word))
                {
                    r.IsDiscovery = true;
                    power *= 1f + _rules.discoveryBonus;
                    r.Bonuses.Add($"New word: {core.Word}!");
                }
                power *= 1f + _rules.masteryBonusPerLevel * journal.MasteryOf(core.Word);
            }

            // 4. Typos: still works (fun first), but weaker, and we show the right spelling.
            if (parsed.Core.IsTypo) r.SpellingCorrections.Add($"{parsed.Core.Typed} → {core.Word}");
            foreach (var m in parsed.Modifiers)
                if (m.IsTypo) r.SpellingCorrections.Add($"{m.Typed} → {m.Entry.Word}");
            if (parsed.HasTypo && !mods.ForgiveTypos) power *= _rules.typoMultiplier;

            // 5. Modifiers shape the spell.
            foreach (var m in parsed.Modifiers)
            {
                r.Modifiers.Add(m.Entry);
                ApplyModifier(m.Entry.Modifier, r, ref power);
            }

            // Mana is paid for the words themselves; potions and pets are a free bonus on top.
            float manaPower = power;

            // 6. Outside influences.
            power *= mods.PowerMultiplier;
            if (mods.CompanionElement.HasValue && mods.CompanionElement.Value == core.Element)
            {
                power *= 1f + _rules.companionResonance;
                r.Bonuses.Add("Pet resonance!");
            }

            r.Power = (float)Math.Round(power, 1);
            r.ManaCost = (float)Math.Round(
                _rules.manaBase + manaPower * _rules.manaPerPower + r.Modifiers.Count * _rules.manaPerModifier, 1);
            return r;
        }

        void ApplyModifier(ModifierKind kind, SpellResult r, ref float power)
        {
            switch (kind)
            {
                case ModifierKind.Mighty:
                    power *= _rules.mightyMultiplier;
                    break;
                case ModifierKind.Area:
                    r.AreaRadius = Math.Max(r.AreaRadius, _rules.areaRadius);
                    power *= _rules.areaPowerMultiplier;
                    break;
                case ModifierKind.Swift:
                    r.SpeedMultiplier *= _rules.swiftSpeedMultiplier;
                    break;
                case ModifierKind.Piercing:
                    r.Piercing = true;
                    break;
                case ModifierKind.Lasting:
                    r.DurationMultiplier *= _rules.lastingDurationMultiplier;
                    break;
                case ModifierKind.Twin:
                    r.ProjectileCount = 2;
                    power *= _rules.twinPowerMultiplier;
                    break;
            }
        }

        SpellResult Fizzle(ParsedSpell parsed)
        {
            if (parsed == null) return SpellResult.Fizzle(ParseStatus.Empty, "Nothing was cast.");
            switch (parsed.Status)
            {
                case ParseStatus.Empty:
                    return SpellResult.Fizzle(parsed.Status, "Type a word to cast it.");
                case ParseStatus.UnknownWord:
                    return SpellResult.Fizzle(parsed.Status, $"'{parsed.ProblemToken}' has no magic in it yet.");
                case ParseStatus.NoCoreWord:
                    return SpellResult.Fizzle(parsed.Status,
                        "Describing words need a spell word, like 'fierce blaze' or 'vast frost'.");
                case ParseStatus.TooManyCoreWords:
                    return SpellResult.Fizzle(parsed.Status, "One spell word at a time!");
                case ParseStatus.TooManyModifiers:
                    return SpellResult.Fizzle(parsed.Status, $"Too many describing words (max {_rules.maxModifiers}).");
                default:
                    return SpellResult.Fizzle(parsed.Status, "The spell fizzled.");
            }
        }
    }
}
