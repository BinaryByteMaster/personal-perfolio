using System.Collections.Generic;

namespace Wordbound.Core
{
    public enum ParseStatus
    {
        Ok,
        Empty,
        UnknownWord,     // a token matches nothing in the vocabulary
        NoCoreWord,      // only modifiers, e.g. "fierce"
        TooManyCoreWords,// e.g. "blaze frost"
        TooManyModifiers
    }

    /// <summary>One typed token and what it resolved to.</summary>
    public sealed class ResolvedToken
    {
        public string Typed;
        public WordEntry Entry;
        public int TypoDistance; // 0 = spelled correctly
        public bool IsTypo => TypoDistance > 0;
    }

    public sealed class ParsedSpell
    {
        public ParseStatus Status;
        public string Input;
        public ResolvedToken Core;
        public readonly List<ResolvedToken> Modifiers = new List<ResolvedToken>();
        /// <summary>The token that failed, for feedback ("'blazee'? Did you mean...").</summary>
        public string ProblemToken;

        public bool Ok => Status == ParseStatus.Ok;
        public bool HasTypo
        {
            get
            {
                if (Core != null && Core.IsTypo) return true;
                foreach (var m in Modifiers) if (m.IsTypo) return true;
                return false;
            }
        }
    }

    /// <summary>
    /// Turns what the player typed ("fierce blaze", "mend", "vast swift frost") into a core word plus
    /// up to <see cref="CastingRules.maxModifiers"/> modifier words. Grammar is deliberately loose:
    /// modifiers can come before or after the core word.
    /// </summary>
    public sealed class SpellParser
    {
        readonly WordDatabase _db;
        readonly CastingRules _rules;

        public SpellParser(WordDatabase db, CastingRules rules = null)
        {
            _db = db;
            _rules = rules ?? CastingRules.Default;
        }

        public ParsedSpell Parse(string input)
        {
            var result = new ParsedSpell { Input = input ?? "" };
            var tokens = WordText.Tokenize(input);
            if (tokens.Count == 0) { result.Status = ParseStatus.Empty; return result; }

            foreach (var t in tokens)
            {
                var entry = _db.FindClosest(t, out int distance);
                if (entry == null)
                {
                    result.Status = ParseStatus.UnknownWord;
                    result.ProblemToken = t;
                    return result;
                }

                var resolved = new ResolvedToken { Typed = t, Entry = entry, TypoDistance = distance };
                if (entry.IsModifier)
                {
                    result.Modifiers.Add(resolved);
                }
                else if (result.Core == null)
                {
                    result.Core = resolved;
                }
                else
                {
                    result.Status = ParseStatus.TooManyCoreWords;
                    result.ProblemToken = t;
                    return result;
                }
            }

            if (result.Core == null) { result.Status = ParseStatus.NoCoreWord; return result; }
            if (result.Modifiers.Count > _rules.maxModifiers)
            {
                result.Status = ParseStatus.TooManyModifiers;
                result.ProblemToken = result.Modifiers[_rules.maxModifiers].Typed;
                return result;
            }
            result.Status = ParseStatus.Ok;
            return result;
        }
    }
}
