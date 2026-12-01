using System;
using System.Collections.Generic;

namespace Wordbound.Core
{
    /// <summary>Per-word learning progress. Shown in the hub Library ("Word Records").</summary>
    [Serializable]
    public class WordProgress
    {
        public string word;
        public int timesCast;
        public int typos;
        public int challengesCorrect;
        public int challengesWrong;
        public long firstDiscoveredUnixSeconds;
        public long lastUsedUnixSeconds;
        public int mastery; // 0..3
    }

    [Serializable]
    public class WordJournalSave
    {
        public int version = 1;
        public WordProgress[] words;
    }

    /// <summary>What changed after recording a use of a word.</summary>
    public struct JournalUpdate
    {
        public bool NewlyDiscovered;
        public bool MasteryIncreased;
        public int Mastery;
    }

    /// <summary>
    /// Tracks which words the player has discovered and how well they know them. Mastery grows with
    /// correct, varied use (casts + challenge answers) and gives a small permanent power bonus.
    /// </summary>
    public sealed class WordJournal
    {
        /// <summary>Correct uses needed for mastery levels 1, 2 and 3.</summary>
        public static readonly int[] MasteryThresholds = { 3, 8, 15 };

        readonly Dictionary<string, WordProgress> _progress = new Dictionary<string, WordProgress>();
        readonly Func<long> _clock;

        public WordJournal(Func<long> unixSecondsClock = null)
        {
            _clock = unixSecondsClock ?? (() => DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        }

        public int DiscoveredCount => _progress.Count;
        public IEnumerable<WordProgress> All => _progress.Values;

        public bool IsDiscovered(string word) => _progress.ContainsKey(WordText.Normalize(word));
        public int MasteryOf(string word) => _progress.TryGetValue(WordText.Normalize(word), out var p) ? p.mastery : 0;
        public WordProgress Get(string word) => _progress.TryGetValue(WordText.Normalize(word), out var p) ? p : null;

        public JournalUpdate RecordCast(string word, bool wasTypo)
        {
            var p = GetOrCreate(word, out bool isNew);
            p.timesCast++;
            if (wasTypo) p.typos++;
            return Finish(p, isNew);
        }

        public JournalUpdate RecordChallenge(string word, bool correct)
        {
            var p = GetOrCreate(word, out bool isNew);
            if (correct) p.challengesCorrect++; else p.challengesWrong++;
            return Finish(p, isNew);
        }

        /// <summary>Mark a word as seen without using it (Word Chest, Dictionary lookups).</summary>
        public bool Discover(string word)
        {
            GetOrCreate(word, out bool isNew);
            return isNew;
        }

        public WordJournalSave ToSave() => new WordJournalSave { words = new List<WordProgress>(_progress.Values).ToArray() };

        public void Load(WordJournalSave save)
        {
            _progress.Clear();
            if (save?.words == null) return;
            foreach (var p in save.words)
                if (p != null && !string.IsNullOrEmpty(p.word))
                    _progress[WordText.Normalize(p.word)] = p;
        }

        WordProgress GetOrCreate(string word, out bool isNew)
        {
            string n = WordText.Normalize(word);
            isNew = !_progress.TryGetValue(n, out var p);
            if (isNew)
            {
                p = new WordProgress { word = n, firstDiscoveredUnixSeconds = _clock() };
                _progress[n] = p;
            }
            p.lastUsedUnixSeconds = _clock();
            return p;
        }

        static JournalUpdate Finish(WordProgress p, bool isNew)
        {
            // Correct casts count fully; challenge answers count double (they are deliberate practice).
            int score = (p.timesCast - p.typos) + p.challengesCorrect * 2;
            int level = 0;
            for (int i = 0; i < MasteryThresholds.Length; i++)
                if (score >= MasteryThresholds[i]) level = i + 1;
            bool up = level > p.mastery;
            if (up) p.mastery = level;
            return new JournalUpdate { NewlyDiscovered = isNew, MasteryIncreased = up, Mastery = p.mastery };
        }
    }
}
