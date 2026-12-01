using System.Collections.Generic;
using UnityEngine;

namespace Wordbound
{
    /// <summary>The vocabulary special items from the concept board.</summary>
    public enum VocabItemType
    {
        Dictionary,      // look up meaning
        SynonymScroll,   // find similar words; synonym chains count double
        AntonymMirror,   // find opposite words; reflects the next enemy attack word
        GrammarShield,   // blocks wrong answers / typos
        LetterCrystal,   // reveal missing letters
        Hourglass,       // extend answer time
        FluencyPotion,   // increase word attack
        ExperienceTome,  // gain more XP
        PhoenixFeather,  // revive once (passive)
        ContractScroll,  // special word challenge anywhere
        TranslationRune, // show meaning in another language
        WordChest        // random vocabulary reward
    }

    public struct VocabItemInfo
    {
        public string displayName;
        public string description;
        public Color color;
        public bool passive;
    }

    /// <summary>
    /// Display data for items. Kept in code for the prototype; move to ScriptableObjects when icons,
    /// prices and shop data arrive.
    /// </summary>
    public static class VocabItemCatalog
    {
        static readonly Dictionary<VocabItemType, VocabItemInfo> Info = new Dictionary<VocabItemType, VocabItemInfo>
        {
            { VocabItemType.Dictionary, I("Dictionary", "Look up the meaning of the word an enemy is shouting, and its opposites.", new Color(0.9f, 0.75f, 0.5f)) },
            { VocabItemType.SynonymScroll, I("Synonym Scroll", "Shows synonyms of your last word. Synonym chains count double for 20s.", new Color(1f, 0.9f, 0.6f)) },
            { VocabItemType.AntonymMirror, I("Antonym Mirror", "Reflects the next enemy attack word and teaches its opposite.", new Color(0.6f, 0.85f, 1f)) },
            { VocabItemType.GrammarShield, I("Grammar Shield", "Your next 3 typos cast at full power. Forgives one wrong challenge answer.", new Color(0.6f, 0.4f, 1f)) },
            { VocabItemType.LetterCrystal, I("Letter Crystal", "Reveals a missing letter in a challenge, or spells out a counter word's pattern.", new Color(0.8f, 0.5f, 1f)) },
            { VocabItemType.Hourglass, I("Hourglass", "+3s typing time for 30s, or +10s on a challenge.", new Color(1f, 0.7f, 0.4f)) },
            { VocabItemType.FluencyPotion, I("Fluency Potion", "Word attacks are 30% stronger for 30s.", new Color(0.9f, 0.5f, 1f)) },
            { VocabItemType.ExperienceTome, I("Experience Tome", "+50% XP for 60s.", new Color(0.6f, 0.4f, 0.9f)) },
            { VocabItemType.PhoenixFeather, I("Phoenix Feather", "Revives you once with half health. Works automatically.", new Color(1f, 0.55f, 0.2f), passive: true) },
            { VocabItemType.ContractScroll, I("Contract Scroll", "Start a special word challenge anywhere for big rewards.", new Color(0.95f, 0.85f, 0.7f)) },
            { VocabItemType.TranslationRune, I("Translation Rune", "New words show their meaning in another language for 60s.", new Color(0.5f, 0.85f, 1f)) },
            { VocabItemType.WordChest, I("Word Chest", "Opens into a random item and teaches you a new word.", new Color(1f, 0.8f, 0.2f)) },
        };

        static VocabItemInfo I(string name, string desc, Color c, bool passive = false) =>
            new VocabItemInfo { displayName = name, description = desc, color = c, passive = passive };

        public static VocabItemInfo Get(VocabItemType type) => Info[type];
    }
}
