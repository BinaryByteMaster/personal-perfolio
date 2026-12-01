using UnityEngine;

namespace Wordbound
{
    /// <summary>Rest-hub fountain: stand near it to recover health and mana.</summary>
    public class HealingFountain : MonoBehaviour
    {
        public float radius = 3f;
        public float healthPerSecond = 15f;
        public float manaPerSecond = 25f;

        void Update()
        {
            var progress = PlayerProgress.Instance;
            if (progress == null) return;
            if (Vector3.Distance(progress.transform.position, transform.position) > radius) return;
            progress.GetComponent<Health>()?.Heal(healthPerSecond * Time.deltaTime);
            progress.GetComponent<Mana>()?.Restore(manaPerSecond * Time.deltaTime);
        }
    }
}
