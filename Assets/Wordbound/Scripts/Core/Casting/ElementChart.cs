using System.Collections.Generic;

namespace Wordbound.Core
{
    /// <summary>
    /// Which element beats which. Kept small and readable so players can learn it:
    /// Water douses Fire, Fire melts Ice, Ice freezes Water, Fire burns Nature, Nature roots Earth,
    /// Water erodes Earth, Earth grounds Storm, Storm whips Water, Light and Shadow beat each other.
    /// Arcane is neutral.
    /// </summary>
    public static class ElementChart
    {
        static readonly Dictionary<Element, Element[]> Beats = new Dictionary<Element, Element[]>
        {
            { Element.Water,  new[] { Element.Fire, Element.Earth } },
            { Element.Fire,   new[] { Element.Ice, Element.Nature } },
            { Element.Ice,    new[] { Element.Water } },
            { Element.Nature, new[] { Element.Earth } },
            { Element.Earth,  new[] { Element.Storm } },
            { Element.Storm,  new[] { Element.Water } },
            { Element.Light,  new[] { Element.Shadow } },
            { Element.Shadow, new[] { Element.Light } },
            { Element.Arcane, new Element[0] },
        };

        public static bool IsStrongAgainst(Element attacker, Element defender)
        {
            if (!Beats.TryGetValue(attacker, out var list)) return false;
            foreach (var e in list) if (e == defender) return true;
            return false;
        }

        /// <summary>Damage multiplier for an attack of <paramref name="attacker"/> element hitting a <paramref name="defender"/>.</summary>
        public static float DamageMultiplier(Element attacker, Element defender, CastingRules rules = null)
        {
            rules = rules ?? CastingRules.Default;
            if (attacker == defender && attacker != Element.Arcane) return rules.sameElementMultiplier;
            if (IsStrongAgainst(attacker, defender)) return rules.strongElementMultiplier;
            if (IsStrongAgainst(defender, attacker)) return rules.weakElementMultiplier;
            return 1f;
        }

        public static IEnumerable<Element> CountersOf(Element defender)
        {
            foreach (var kv in Beats)
                foreach (var e in kv.Value)
                    if (e == defender) yield return kv.Key;
        }
    }
}
