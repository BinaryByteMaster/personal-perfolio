namespace Wordbound.Core
{
    public enum CounterKind
    {
        None,
        /// <summary>The spell's element beats the attack's element (Water vs a Fire attack).</summary>
        Element,
        /// <summary>The spell word is an antonym of the enemy's attack word ("mend" vs "shatter"). The big one.</summary>
        Antonym
    }

    /// <summary>
    /// Enemies telegraph attacks with a word floating over their head ("IGNITE!").
    /// Casting the opposite word during the wind-up interrupts it. This is the core
    /// "vocabulary as reflexes" loop and the main way antonyms get practised.
    /// </summary>
    public static class CounterJudge
    {
        public static CounterKind Judge(SpellResult spell, WordEntry enemyAttackWord, WordDatabase db)
        {
            if (spell == null || !spell.Success || enemyAttackWord == null) return CounterKind.None;
            if (db != null && db.AreAntonyms(spell.Core.Word, enemyAttackWord.Word)) return CounterKind.Antonym;

            // Element counters need an offensive or protective spell; a heal does not interrupt anything.
            bool canClash = spell.Intent == SpellIntent.Attack || spell.Intent == SpellIntent.Defend
                            || spell.Intent == SpellIntent.Hinder;
            if (canClash && ElementChart.IsStrongAgainst(spell.Element, enemyAttackWord.Element))
                return CounterKind.Element;
            return CounterKind.None;
        }
    }
}
