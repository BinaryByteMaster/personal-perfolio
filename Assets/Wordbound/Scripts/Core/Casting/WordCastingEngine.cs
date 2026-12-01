namespace Wordbound.Core
{
    /// <summary>
    /// One-stop facade for the game layer: preview what a phrase would do, then commit the cast
    /// once mana has been paid. Owns the cast history; shares the journal with the rest of the game.
    /// </summary>
    public sealed class WordCastingEngine
    {
        public WordDatabase Database { get; }
        public WordJournal Journal { get; }
        public CastingRules Rules { get; }
        public CastHistory History { get; }

        readonly SpellParser _parser;
        readonly SpellComposer _composer;

        public WordCastingEngine(WordDatabase db, WordJournal journal, CastingRules rules = null)
        {
            Database = db;
            Journal = journal ?? new WordJournal();
            Rules = rules ?? CastingRules.Default;
            History = new CastHistory(Rules.historySize);
            _parser = new SpellParser(db, Rules);
            _composer = new SpellComposer(db, Rules);
        }

        /// <summary>Work out what a phrase would do. Does not change any state.</summary>
        public SpellResult Evaluate(string input, CastModifiers mods = null) =>
            _composer.Compose(_parser.Parse(input), History, Journal, mods);

        /// <summary>Call after the spell was actually cast (mana paid).</summary>
        public JournalUpdate Commit(SpellResult spell)
        {
            if (spell == null || !spell.Success) return default;
            History.Record(spell.Core.Word, spell.SynonymChain);
            var update = Journal.RecordCast(spell.Core.Word, spell.SpellingCorrections.Count > 0);
            foreach (var m in spell.Modifiers) Journal.RecordCast(m.Word, false);
            return update;
        }
    }
}
