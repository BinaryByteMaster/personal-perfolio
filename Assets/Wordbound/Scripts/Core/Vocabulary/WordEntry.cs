using System;
using System.Collections.Generic;

namespace Wordbound.Core
{
    /// <summary>A validated, castable vocabulary word.</summary>
    public sealed class WordEntry
    {
        public string Word { get; }
        public string PartOfSpeech { get; }
        public string Definition { get; }
        public string Example { get; }
        public IReadOnlyList<string> Synonyms { get; }
        public IReadOnlyList<string> Antonyms { get; }
        public int Difficulty { get; }
        public SpellIntent Intent { get; }
        public Element Element { get; }
        public ModifierKind Modifier { get; }
        public IReadOnlyList<string> Tags { get; }
        public IReadOnlyList<TranslationRecord> Translations { get; }

        public bool IsModifier => Intent == SpellIntent.Modifier;

        public WordEntry(
            string word, string partOfSpeech, string definition, string example,
            IEnumerable<string> synonyms, IEnumerable<string> antonyms, int difficulty,
            SpellIntent intent, Element element, ModifierKind modifier,
            IEnumerable<string> tags = null, IEnumerable<TranslationRecord> translations = null)
        {
            if (string.IsNullOrWhiteSpace(word)) throw new ArgumentException("word is empty");
            Word = WordText.Normalize(word);
            PartOfSpeech = partOfSpeech ?? "";
            Definition = definition ?? "";
            Example = example ?? "";
            Synonyms = NormalizeAll(synonyms);
            Antonyms = NormalizeAll(antonyms);
            Difficulty = Math.Max(1, Math.Min(5, difficulty));
            Intent = intent;
            Element = element;
            Modifier = intent == SpellIntent.Modifier ? modifier : ModifierKind.None;
            Tags = new List<string>(tags ?? Array.Empty<string>());
            Translations = new List<TranslationRecord>(translations ?? Array.Empty<TranslationRecord>());
        }

        public static WordEntry FromRecord(WordRecord r)
        {
            if (r == null) throw new ArgumentNullException(nameof(r));
            if (!Enum.TryParse(r.intent ?? "", true, out SpellIntent intent))
                throw new FormatException($"'{r.word}': unknown intent '{r.intent}'");
            Element element = Element.Arcane;
            if (!string.IsNullOrEmpty(r.element) && !Enum.TryParse(r.element, true, out element))
                throw new FormatException($"'{r.word}': unknown element '{r.element}'");
            ModifierKind modifier = ModifierKind.None;
            if (intent == SpellIntent.Modifier && !Enum.TryParse(r.modifier ?? "", true, out modifier))
                throw new FormatException($"'{r.word}': modifier words need a modifier kind, got '{r.modifier}'");

            return new WordEntry(r.word, r.pos, r.definition, r.example, r.synonyms, r.antonyms,
                r.difficulty <= 0 ? 1 : r.difficulty, intent, element, modifier, r.tags, r.translations);
        }

        public bool HasSynonym(string other) => Contains(Synonyms, other);
        public bool HasAntonym(string other) => Contains(Antonyms, other);

        public override string ToString() => $"{Word} ({Element} {Intent}, tier {Difficulty})";

        static bool Contains(IReadOnlyList<string> list, string other)
        {
            string n = WordText.Normalize(other);
            for (int i = 0; i < list.Count; i++)
                if (list[i] == n) return true;
            return false;
        }

        static IReadOnlyList<string> NormalizeAll(IEnumerable<string> words)
        {
            var result = new List<string>();
            if (words == null) return result;
            foreach (var w in words)
            {
                if (string.IsNullOrWhiteSpace(w)) continue;
                string n = WordText.Normalize(w);
                if (!result.Contains(n)) result.Add(n);
            }
            return result;
        }
    }
}
