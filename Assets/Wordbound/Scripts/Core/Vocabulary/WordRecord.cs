using System;

namespace Wordbound.Core
{
    /// <summary>
    /// Serialized shape of one word in a vocabulary JSON file. Field names are lower case so the
    /// files stay friendly to edit by hand and work with Unity's JsonUtility.
    /// </summary>
    [Serializable]
    public class WordRecord
    {
        public string word;
        public string pos;          // part of speech: noun, verb, adjective...
        public string definition;   // learner-friendly meaning
        public string example;      // optional example sentence
        public string[] synonyms;
        public string[] antonyms;
        public int difficulty;      // 1 (common) .. 5 (advanced)
        public string intent;       // SpellIntent name, e.g. "Attack"
        public string element;      // Element name, e.g. "Fire"
        public string modifier;     // ModifierKind name, only for intent "Modifier"
        public string[] tags;       // free-form: chapter names, topics, CEFR level...
        public TranslationRecord[] translations; // for the Translation Rune
    }

    [Serializable]
    public class TranslationRecord
    {
        public string lang; // ISO code, e.g. "vi", "es"
        public string text;
    }

    /// <summary>Top-level shape of a vocabulary JSON file.</summary>
    [Serializable]
    public class WordListFile
    {
        public string name;
        public int version;
        public WordRecord[] words;
    }
}
