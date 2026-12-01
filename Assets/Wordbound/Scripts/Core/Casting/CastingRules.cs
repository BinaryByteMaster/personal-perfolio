using System;

namespace Wordbound.Core
{
    /// <summary>
    /// Every tuning number for word casting in one place. Fields are public so a Unity
    /// ScriptableObject or a JSON file can override them for balancing without code changes.
    /// </summary>
    [Serializable]
    public class CastingRules
    {
        public static readonly CastingRules Default = new CastingRules();

        // ---- Base power -------------------------------------------------------------------
        /// <summary>Power of a tier-1 word before any bonus.</summary>
        public float basePower = 10f;
        /// <summary>Multiplier per difficulty tier 1..5. Harder words hit much harder: learning pays.</summary>
        public float[] tierMultipliers = { 1.0f, 1.35f, 1.8f, 2.4f, 3.2f };
        /// <summary>Extra power per letter beyond <see cref="lengthBonusFrom"/>.</summary>
        public float lengthBonusPerLetter = 0.04f;
        public int lengthBonusFrom = 4;

        // ---- Variety (keeps players from spamming one word) --------------------------------
        /// <summary>How many recent casts are remembered for the repeat penalty.</summary>
        public int historySize = 6;
        /// <summary>Power multiplier by how many times the word appears in recent history (0, 1, 2, 3+).</summary>
        public float[] repeatMultipliers = { 1.0f, 0.75f, 0.55f, 0.4f };
        /// <summary>Bonus per synonym-chain step: "blaze" then "inferno" then "flare".</summary>
        public float synonymChainBonus = 0.25f;
        public int maxSynonymChain = 3;
        /// <summary>First time a word is ever cast: celebrate it.</summary>
        public float discoveryBonus = 0.2f;
        /// <summary>Permanent bonus per mastery level (0..3) of the word.</summary>
        public float masteryBonusPerLevel = 0.05f;

        // ---- Typos -------------------------------------------------------------------------
        /// <summary>Typos still cast (and teach the right spelling) but weaker.</summary>
        public float typoMultiplier = 0.7f;

        // ---- Modifiers ---------------------------------------------------------------------
        public int maxModifiers = 2;
        public float mightyMultiplier = 1.35f;
        public float areaPowerMultiplier = 0.8f;
        public float areaRadius = 3.5f;
        public float swiftSpeedMultiplier = 1.7f;
        public float lastingDurationMultiplier = 1.8f;
        public float twinPowerMultiplier = 0.65f; // per projectile

        // ---- Mana --------------------------------------------------------------------------
        public float manaBase = 4f;
        public float manaPerPower = 0.35f;
        public float manaPerModifier = 4f;

        // ---- Elements ----------------------------------------------------------------------
        public float strongElementMultiplier = 1.5f;
        public float weakElementMultiplier = 0.6f;
        public float sameElementMultiplier = 0.5f;
        /// <summary>A pet companion of the same element boosts the spell.</summary>
        public float companionResonance = 0.15f;

        // ---- Counters ----------------------------------------------------------------------
        public float elementCounterDamageMultiplier = 1.25f;
        public float antonymCounterDamageMultiplier = 2.0f;
        public float antonymCounterStunSeconds = 2.0f;
        public float elementCounterStunSeconds = 0.8f;

        // ---- Effects (power -> gameplay numbers) -------------------------------------------
        public float shieldPerPower = 1.5f;
        public float shieldSeconds = 6f;
        public float healPerPower = 1.0f;
        public float hinderSlowPerPower = 0.015f; // 20 power = 30% slow
        public float hinderMaxSlow = 0.7f;
        public float hinderSeconds = 4f;
        public float empowerPerPower = 0.01f;     // 20 power = +20% spell power
        public float empowerSeconds = 10f;

        public float TierMultiplier(int difficulty)
        {
            int i = Math.Max(1, Math.Min(tierMultipliers.Length, difficulty)) - 1;
            return tierMultipliers[i];
        }

        public float RepeatMultiplier(int timesInHistory)
        {
            int i = Math.Max(0, Math.Min(repeatMultipliers.Length - 1, timesInHistory));
            return repeatMultipliers[i];
        }
    }
}
