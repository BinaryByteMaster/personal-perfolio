using System.Collections.Generic;

namespace Wordbound.Core
{
    /// <summary>Everything the game needs to play out one cast. Produced by <see cref="SpellComposer"/>.</summary>
    public sealed class SpellResult
    {
        public bool Success;
        public ParseStatus ParseStatus;
        /// <summary>Player-facing reason when <see cref="Success"/> is false.</summary>
        public string FizzleReason;

        public WordEntry Core;
        public readonly List<WordEntry> Modifiers = new List<WordEntry>();
        public SpellIntent Intent;
        public Element Element;

        public float Power;
        public float ManaCost;

        // Shape (from modifiers)
        public float AreaRadius;         // 0 = single target
        public float SpeedMultiplier = 1f;
        public bool Piercing;
        public int ProjectileCount = 1;
        public float DurationMultiplier = 1f;

        // Learning feedback
        public bool IsDiscovery;          // first time this word was ever cast
        public int SynonymChain;          // 0 = none
        public int RepeatCount;           // times in recent history before this cast
        /// <summary>Corrections like "blizard → blizzard" so players see the right spelling.</summary>
        public readonly List<string> SpellingCorrections = new List<string>();
        /// <summary>Short celebratory lines: "Synonym chain x2!", "New word!".</summary>
        public readonly List<string> Bonuses = new List<string>();

        /// <summary>The words as the game will display them, e.g. "fierce blaze".</summary>
        public string DisplayPhrase
        {
            get
            {
                if (Core == null) return "";
                var parts = new List<string>();
                foreach (var m in Modifiers) parts.Add(m.Word);
                parts.Add(Core.Word);
                return string.Join(" ", parts);
            }
        }

        public static SpellResult Fizzle(ParseStatus status, string reason) =>
            new SpellResult { Success = false, ParseStatus = status, FizzleReason = reason };
    }
}
