using System;
using System.Collections.Generic;

namespace Wordbound.Core
{
    public enum ChallengeType
    {
        DefinitionToWord, // "Very large fire that destroys a lot" -> type "inferno"
        PickSynonym,      // "Which word means the same as BLAZE?" (4 options)
        PickAntonym,      // "Which word is the opposite of FREEZE?"
        MissingLetters    // "b l _ z z _ r d" -> type "blizzard"
    }

    /// <summary>One vocabulary question, as asked by the Contract Demon or a Contract Scroll.</summary>
    public sealed class Challenge
    {
        public ChallengeType Type;
        public WordEntry Subject;
        public string Prompt;
        /// <summary>Accepted answers (normalized).</summary>
        public readonly List<string> Answers = new List<string>();
        /// <summary>Multiple-choice options, or empty for typed answers.</summary>
        public readonly List<string> Options = new List<string>();
        /// <summary>Letter pattern shown to the player, e.g. "b _ _ z _ a r d". Letter Crystals reveal more.</summary>
        public char[] Pattern;
        public float TimeLimitSeconds;
        /// <summary>Wrong answers forgiven (Grammar Shield).</summary>
        public int ShieldCharges;

        public bool IsMultipleChoice => Options.Count > 0;
        public string PatternText => Pattern == null ? "" : string.Join(" ", Pattern);

        public bool Check(string answer)
        {
            string n = WordText.Normalize(answer);
            foreach (var a in Answers) if (a == n) return true;
            return false;
        }

        /// <summary>Letter Crystal: reveal one hidden letter. Returns false if nothing is hidden.</summary>
        public bool RevealLetter(Random rng)
        {
            if (Pattern == null || Subject == null) return false;
            var hidden = new List<int>();
            for (int i = 0; i < Pattern.Length; i++) if (Pattern[i] == '_') hidden.Add(i);
            if (hidden.Count == 0) return false;
            int pick = hidden[rng.Next(hidden.Count)];
            Pattern[pick] = Subject.Word[pick];
            return true;
        }
    }

    /// <summary>Builds vocabulary challenges from the word database.</summary>
    public sealed class ChallengeGenerator
    {
        readonly WordDatabase _db;
        readonly Random _rng;

        public float TypedTimeLimit = 20f;
        public float ChoiceTimeLimit = 12f;

        public ChallengeGenerator(WordDatabase db, Random rng = null)
        {
            _db = db;
            _rng = rng ?? new Random();
        }

        /// <summary>Random challenge type, picking a subject word within the difficulty range.</summary>
        public Challenge Next(int minDifficulty = 1, int maxDifficulty = 5)
        {
            var types = (ChallengeType[])Enum.GetValues(typeof(ChallengeType));
            // Try types in random order until one has enough data (e.g. antonyms exist).
            var order = new List<ChallengeType>(types);
            Shuffle(order);
            foreach (var t in order)
            {
                var c = Create(t, minDifficulty, maxDifficulty);
                if (c != null) return c;
            }
            return null;
        }

        public Challenge Create(ChallengeType type, int minDifficulty = 1, int maxDifficulty = 5)
        {
            var pool = _db.Where(e => !e.IsModifier && e.Difficulty >= minDifficulty && e.Difficulty <= maxDifficulty
                                      && !string.IsNullOrEmpty(e.Definition));
            switch (type)
            {
                case ChallengeType.PickSynonym:
                    pool = pool.FindAll(e => e.Synonyms.Count > 0);
                    break;
                case ChallengeType.PickAntonym:
                    pool = pool.FindAll(e => e.Antonyms.Count > 0);
                    break;
                case ChallengeType.MissingLetters:
                    pool = pool.FindAll(e => e.Word.Length >= 4);
                    break;
            }
            if (pool.Count == 0) return null;
            var subject = pool[_rng.Next(pool.Count)];
            return Build(type, subject);
        }

        public Challenge Build(ChallengeType type, WordEntry subject)
        {
            var c = new Challenge { Type = type, Subject = subject };
            switch (type)
            {
                case ChallengeType.DefinitionToWord:
                    c.Prompt = $"Which word means: \"{subject.Definition}\"?";
                    c.Answers.Add(subject.Word);
                    c.Pattern = MakePattern(subject.Word, revealFraction: 0f);
                    c.Pattern[0] = subject.Word[0]; // first letter as a gentle hint
                    c.TimeLimitSeconds = TypedTimeLimit;
                    break;

                case ChallengeType.MissingLetters:
                    c.Prompt = $"Fill in the missing letters. Hint: {subject.Definition}";
                    c.Answers.Add(subject.Word);
                    c.Pattern = MakePattern(subject.Word, revealFraction: 0.5f);
                    c.TimeLimitSeconds = TypedTimeLimit;
                    break;

                case ChallengeType.PickSynonym:
                case ChallengeType.PickAntonym:
                {
                    bool syn = type == ChallengeType.PickSynonym;
                    var correctList = syn ? subject.Synonyms : subject.Antonyms;
                    if (correctList.Count == 0) return null;
                    string correct = correctList[_rng.Next(correctList.Count)];
                    c.Prompt = syn
                        ? $"Which word means the SAME as \"{subject.Word.ToUpperInvariant()}\"?"
                        : $"Which word is the OPPOSITE of \"{subject.Word.ToUpperInvariant()}\"?";
                    c.Answers.Add(correct);
                    c.Options.Add(correct);
                    foreach (var d in PickDistractors(subject, 3)) c.Options.Add(d);
                    Shuffle(c.Options);
                    c.TimeLimitSeconds = ChoiceTimeLimit;
                    break;
                }
            }
            return c;
        }

        /// <summary>Words that are clearly neither synonyms nor antonyms of the subject.</summary>
        List<string> PickDistractors(WordEntry subject, int count)
        {
            var candidates = _db.Where(e => !e.IsModifier && e.Word != subject.Word
                                            && !subject.HasSynonym(e.Word) && !subject.HasAntonym(e.Word)
                                            && !e.HasSynonym(subject.Word) && !e.HasAntonym(subject.Word));
            Shuffle(candidates);
            var result = new List<string>();
            foreach (var e in candidates)
            {
                if (result.Count >= count) break;
                result.Add(e.Word);
            }
            return result;
        }

        char[] MakePattern(string word, float revealFraction)
        {
            var p = new char[word.Length];
            for (int i = 0; i < p.Length; i++) p[i] = '_';
            int reveal = (int)Math.Round(word.Length * revealFraction);
            var indices = new List<int>();
            for (int i = 0; i < word.Length; i++) indices.Add(i);
            Shuffle(indices);
            for (int i = 0; i < reveal && i < indices.Count; i++) p[indices[i]] = word[indices[i]];
            // Never give the whole word away.
            if (reveal >= word.Length) p[indices[0]] = '_';
            return p;
        }

        void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                var tmp = list[i]; list[i] = list[j]; list[j] = tmp;
            }
        }
    }
}
