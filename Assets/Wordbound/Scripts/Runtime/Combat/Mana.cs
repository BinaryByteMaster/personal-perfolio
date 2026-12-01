using UnityEngine;

namespace Wordbound
{
    /// <summary>Spell resource. Regenerates in game time, so it also slows while you type.</summary>
    public class Mana : MonoBehaviour
    {
        public float maxMana = 100f;
        public float regenPerSecond = 7f;

        public float Current { get; private set; }

        void Awake() => Current = maxMana;

        void Update() => Current = Mathf.Min(maxMana, Current + regenPerSecond * Time.deltaTime);

        public bool TrySpend(float amount)
        {
            if (Current < amount) return false;
            Current -= amount;
            return true;
        }

        public void Restore(float amount) => Current = Mathf.Min(maxMana, Current + amount);

        public void SetMax(float value, bool refill)
        {
            maxMana = value;
            Current = refill ? maxMana : Mathf.Min(Current, maxMana);
        }
    }
}
