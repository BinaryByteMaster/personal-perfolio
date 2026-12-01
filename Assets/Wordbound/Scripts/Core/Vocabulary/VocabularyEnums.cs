namespace Wordbound.Core
{
    /// <summary>What a word does when it is cast.</summary>
    public enum SpellIntent
    {
        Attack,   // damage: projectiles, blasts
        Defend,   // shields that absorb damage
        Heal,     // restore health
        Hinder,   // slow, stun, weaken or expose enemies
        Empower,  // buff the caster (power, speed)
        Modifier  // adjectives like "fierce" or "vast" that shape the next core word
    }

    /// <summary>Elemental flavour of a spell or creature. See <see cref="ElementChart"/>.</summary>
    public enum Element
    {
        Arcane,
        Fire,
        Ice,
        Water,
        Storm,
        Earth,
        Nature,
        Light,
        Shadow
    }

    /// <summary>How a modifier word changes the core word it is paired with.</summary>
    public enum ModifierKind
    {
        None,
        Mighty,   // more power
        Area,     // explodes / affects a radius
        Swift,    // faster projectile, cheaper to cast quickly
        Piercing, // passes through enemies
        Lasting,  // longer shields, heals over time, longer debuffs
        Twin      // two projectiles
    }
}
