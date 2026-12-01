using System.Collections.Generic;

namespace Wordbound.Core
{
    /// <summary>Recent core words, for the repeat penalty and synonym chains.</summary>
    public sealed class CastHistory
    {
        readonly int _capacity;
        readonly LinkedList<string> _recent = new LinkedList<string>();

        public CastHistory(int capacity = 6) { _capacity = capacity < 1 ? 1 : capacity; }

        public string LastWord => _recent.Last?.Value;
        /// <summary>How many synonym-chain links the last cast had (0 = no chain).</summary>
        public int CurrentChain { get; private set; }

        public int TimesRecentlyCast(string word)
        {
            string n = WordText.Normalize(word);
            int count = 0;
            foreach (var w in _recent) if (w == n) count++;
            return count;
        }

        public void Record(string word, int chainLength)
        {
            _recent.AddLast(WordText.Normalize(word));
            while (_recent.Count > _capacity) _recent.RemoveFirst();
            CurrentChain = chainLength;
        }

        public void Clear()
        {
            _recent.Clear();
            CurrentChain = 0;
        }
    }
}
