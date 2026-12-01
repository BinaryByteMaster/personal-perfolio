using System;
using System.Collections.Generic;

namespace Wordbound.Core
{
    /// <summary>
    /// All castable words, keyed by normalized spelling. Built from one or more <see cref="WordListFile"/>s
    /// so chapters, DLC or teacher-made lists can add words without touching code.
    /// </summary>
    public sealed class WordDatabase
    {
        readonly Dictionary<string, WordEntry> _words = new Dictionary<string, WordEntry>();
        readonly List<WordEntry> _ordered = new List<WordEntry>();

        public int Count => _words.Count;
        public IReadOnlyList<WordEntry> All => _ordered;

        /// <summary>Add every record; bad records are skipped and described in <paramref name="warnings"/>.</summary>
        public void AddRange(IEnumerable<WordRecord> records, List<string> warnings = null)
        {
            if (records == null) return;
            foreach (var r in records)
            {
                try
                {
                    Add(WordEntry.FromRecord(r));
                }
                catch (Exception e)
                {
                    warnings?.Add(e.Message);
                }
            }
        }

        /// <summary>Adds a word. A later list can override an earlier one (e.g. a chapter re-tuning a word).</summary>
        public void Add(WordEntry entry)
        {
            if (entry == null) throw new ArgumentNullException(nameof(entry));
            if (_words.TryGetValue(entry.Word, out var existing))
                _ordered.Remove(existing);
            _words[entry.Word] = entry;
            _ordered.Add(entry);
        }

        public bool TryGet(string word, out WordEntry entry) =>
            _words.TryGetValue(WordText.Normalize(word), out entry);

        public WordEntry Get(string word) => TryGet(word, out var e) ? e : null;

        /// <summary>
        /// Finds the word the player most likely meant. Returns null when nothing is close enough
        /// (see <see cref="WordText.AllowedTypos"/>).
        /// </summary>
        public WordEntry FindClosest(string typed, out int distance)
        {
            distance = int.MaxValue;
            string n = WordText.Normalize(typed);
            if (n.Length == 0) return null;
            if (_words.TryGetValue(n, out var exact)) { distance = 0; return exact; }

            WordEntry best = null;
            foreach (var e in _ordered)
            {
                int allowed = WordText.AllowedTypos(e.Word.Length);
                if (allowed == 0 || Math.Abs(e.Word.Length - n.Length) > allowed) continue;
                int d = WordText.EditDistance(n, e.Word);
                if (d <= allowed && d < distance) { distance = d; best = e; }
            }
            return best;
        }

        /// <summary>True when either word lists the other as a synonym.</summary>
        public bool AreSynonyms(string a, string b)
        {
            string na = WordText.Normalize(a), nb = WordText.Normalize(b);
            if (na.Length == 0 || na == nb) return false;
            return (TryGet(na, out var ea) && ea.HasSynonym(nb)) || (TryGet(nb, out var eb) && eb.HasSynonym(na));
        }

        /// <summary>True when either word lists the other as an antonym.</summary>
        public bool AreAntonyms(string a, string b)
        {
            string na = WordText.Normalize(a), nb = WordText.Normalize(b);
            if (na.Length == 0 || na == nb) return false;
            return (TryGet(na, out var ea) && ea.HasAntonym(nb)) || (TryGet(nb, out var eb) && eb.HasAntonym(na));
        }

        /// <summary>Castable words that are antonyms of <paramref name="word"/> (used for counter hints).</summary>
        public List<WordEntry> CastableAntonymsOf(string word)
        {
            var result = new List<WordEntry>();
            string n = WordText.Normalize(word);
            foreach (var e in _ordered)
                if (!e.IsModifier && AreAntonyms(n, e.Word)) result.Add(e);
            return result;
        }

        public List<WordEntry> Where(Func<WordEntry, bool> predicate)
        {
            var result = new List<WordEntry>();
            foreach (var e in _ordered) if (predicate(e)) result.Add(e);
            return result;
        }
    }
}
