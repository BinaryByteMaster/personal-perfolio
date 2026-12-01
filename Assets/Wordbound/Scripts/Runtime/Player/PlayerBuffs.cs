using UnityEngine;

namespace Wordbound
{
    /// <summary>Timed effects from vocabulary items and Contract Demon deals.</summary>
    public class PlayerBuffs : MonoBehaviour
    {
        public float fluencyMultiplier = 1.3f;
        public float hourglassExtraSeconds = 3f;
        public float xpTomeMultiplier = 1.5f;

        [HideInInspector] public float fluencyUntil;
        [HideInInspector] public float synonymScrollUntil;
        [HideInInspector] public float hourglassUntil;
        [HideInInspector] public float xpTomeUntil;
        [HideInInspector] public float translationUntil;
        /// <summary>Grammar Shield: typos cast at full power while charges last.</summary>
        [HideInInspector] public int grammarCharges;
        /// <summary>Antonym Mirror: the next enemy attack word is reflected automatically.</summary>
        [HideInInspector] public int mirrorCharges;

        public bool Fluent => Time.time < fluencyUntil;
        public bool SynonymScroll => Time.time < synonymScrollUntil;
        public bool Hourglass => Time.time < hourglassUntil;
        public bool XpTome => Time.time < xpTomeUntil;
        public bool Translating => Time.time < translationUntil;

        public float PowerMultiplier => Fluent ? fluencyMultiplier : 1f;
        public float TypingWindowBonus => Hourglass ? hourglassExtraSeconds : 0f;
        public float XpMultiplier => XpTome ? xpTomeMultiplier : 1f;

        /// <summary>Short labels for the HUD, e.g. "Fluency 12s".</summary>
        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            Add(sb, "Fluency", fluencyUntil);
            Add(sb, "Synonym Scroll", synonymScrollUntil);
            Add(sb, "Hourglass", hourglassUntil);
            Add(sb, "XP Tome", xpTomeUntil);
            Add(sb, "Translation", translationUntil);
            if (grammarCharges > 0) sb.Append($"Grammar Shield x{grammarCharges}   ");
            if (mirrorCharges > 0) sb.Append($"Antonym Mirror x{mirrorCharges}   ");
            return sb.ToString();
        }

        static void Add(System.Text.StringBuilder sb, string name, float until)
        {
            float left = until - Time.time;
            if (left > 0f) sb.Append($"{name} {Mathf.CeilToInt(left)}s   ");
        }
    }
}
