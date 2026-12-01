using System.IO;
using Wordbound.Core;

namespace Wordbound.Tests
{
    /// <summary>Small hand-made vocabulary plus a loader for the shipped starter list.</summary>
    static class TestWords
    {
        public static WordDatabase Small()
        {
            var db = new WordDatabase();
            db.Add(W("blaze", SpellIntent.Attack, Element.Fire, 2, new[] { "inferno", "flare" }, new[] { "extinguish" }));
            db.Add(W("inferno", SpellIntent.Attack, Element.Fire, 3, new[] { "blaze" }, null));
            db.Add(W("flare", SpellIntent.Attack, Element.Fire, 1, new[] { "blaze" }, null));
            db.Add(W("blizzard", SpellIntent.Attack, Element.Ice, 3, null, null));
            db.Add(W("douse", SpellIntent.Attack, Element.Water, 2, null, new[] { "ignite" }));
            db.Add(W("ignite", SpellIntent.Attack, Element.Fire, 2, null, new[] { "douse" }));
            db.Add(W("mend", SpellIntent.Heal, Element.Light, 1, null, new[] { "shatter" }));
            db.Add(W("shatter", SpellIntent.Attack, Element.Earth, 2, null, null));
            db.Add(W("shield", SpellIntent.Defend, Element.Arcane, 1, null, null));
            db.Add(W("zap", SpellIntent.Attack, Element.Storm, 1, null, null));
            db.Add(new WordEntry("fierce", "adjective", "strong and violent", "", null, null, 2,
                SpellIntent.Modifier, Element.Arcane, ModifierKind.Mighty));
            db.Add(new WordEntry("vast", "adjective", "very big", "", null, null, 2,
                SpellIntent.Modifier, Element.Arcane, ModifierKind.Area));
            db.Add(new WordEntry("twin", "adjective", "one of two", "", null, null, 1,
                SpellIntent.Modifier, Element.Arcane, ModifierKind.Twin));
            return db;
        }

        static WordEntry W(string w, SpellIntent intent, Element el, int diff, string[] syn, string[] ant) =>
            new WordEntry(w, "noun", "definition of " + w, "", syn, ant, diff, intent, el, ModifierKind.None);

        public static string StarterJsonPath()
        {
            string[] candidates =
            {
                "Assets/Wordbound/Resources/Vocabulary/starter_words.json", // Unity: cwd is the project root
                Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "starter_words.json"),
            };
            foreach (var c in candidates) if (File.Exists(c)) return c;
            return null;
        }

        public static WordListFile ParseList(string json)
        {
#if UNITY_5_3_OR_NEWER
            return UnityEngine.JsonUtility.FromJson<WordListFile>(json);
#else
            return System.Text.Json.JsonSerializer.Deserialize<WordListFile>(json,
                new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
#endif
        }
    }
}
