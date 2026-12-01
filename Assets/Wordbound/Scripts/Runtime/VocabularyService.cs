using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// Loads every vocabulary list under Resources/Vocabulary, owns the shared casting engine and the
    /// player's word journal (saved as JSON in persistentDataPath).
    /// Add a new chapter's words by dropping another JSON file into Resources/Vocabulary.
    /// </summary>
    public static class VocabularyService
    {
        public const string ResourcesFolder = "Vocabulary";
        const string JournalFile = "word_journal.json";

        static WordCastingEngine _engine;

        public static WordCastingEngine Engine
        {
            get
            {
                if (_engine == null) Load();
                return _engine;
            }
        }

        public static WordDatabase Database => Engine.Database;
        public static WordJournal Journal => Engine.Journal;
        public static CastingRules Rules => Engine.Rules;

        /// <summary>Language code shown by the Translation Rune; empty = first translation available.</summary>
        public static string TranslationLanguage = "";

        static string JournalPath => Path.Combine(Application.persistentDataPath, JournalFile);

        public static void Load(CastingRules rules = null)
        {
            var db = new WordDatabase();
            var warnings = new List<string>();
            foreach (var asset in Resources.LoadAll<TextAsset>(ResourcesFolder))
            {
                try
                {
                    var list = JsonUtility.FromJson<WordListFile>(asset.text);
                    db.AddRange(list?.words, warnings);
                }
                catch (Exception e)
                {
                    warnings.Add($"{asset.name}: {e.Message}");
                }
            }
            foreach (var w in warnings) Debug.LogWarning($"[Wordbound] Vocabulary: {w}");
            Debug.Log($"[Wordbound] Loaded {db.Count} castable words.");

            var journal = new WordJournal();
            try
            {
                if (File.Exists(JournalPath))
                    journal.Load(JsonUtility.FromJson<WordJournalSave>(File.ReadAllText(JournalPath)));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Wordbound] Could not read word journal, starting fresh: {e.Message}");
            }

            _engine = new WordCastingEngine(db, journal, rules ?? new CastingRules());
        }

        public static void SaveJournal()
        {
            if (_engine == null) return;
            try
            {
                File.WriteAllText(JournalPath, JsonUtility.ToJson(_engine.Journal.ToSave(), true));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Wordbound] Could not save word journal: {e.Message}");
            }
        }

        public static void ResetJournal()
        {
            if (File.Exists(JournalPath)) File.Delete(JournalPath);
            _engine = null;
        }

        public static string TranslationOf(WordEntry entry)
        {
            if (entry == null || entry.Translations.Count == 0) return null;
            foreach (var t in entry.Translations)
                if (string.IsNullOrEmpty(TranslationLanguage) || t.lang == TranslationLanguage)
                    return $"{t.text} ({t.lang})";
            return null;
        }

        // Domain reload may be disabled in Enter Play Mode settings: reset statics on play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => _engine = null;
    }
}
