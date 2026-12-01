using UnityEngine;

namespace Wordbound
{
    /// <summary>Experience and level. Levels raise max health and mana.</summary>
    public class PlayerProgress : MonoBehaviour
    {
        public static PlayerProgress Instance { get; private set; }

        public int Level { get; private set; } = 1;
        public float Xp { get; private set; }
        public float XpToNext => 40f + (Level - 1) * 25f;

        Health _health;
        Mana _mana;
        PlayerBuffs _buffs;

        void Awake()
        {
            Instance = this;
            _health = GetComponent<Health>();
            _mana = GetComponent<Mana>();
            _buffs = GetComponent<PlayerBuffs>();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void AddXp(float amount)
        {
            amount *= _buffs != null ? _buffs.XpMultiplier : 1f;
            Xp += amount;
            while (Xp >= XpToNext)
            {
                Xp -= XpToNext;
                Level++;
                if (_health != null) _health.SetMaxHealth(_health.maxHealth + 10f, refill: true);
                if (_mana != null) _mana.SetMax(_mana.maxMana + 10f, refill: true);
                MessageFeed.Post($"Level up! You are now level {Level}.", MessageFeed.Good);
                WorldLabels.Spawn(transform.position + Vector3.up * 2.5f, "LEVEL UP", MessageFeed.Good);
            }
        }
    }
}
