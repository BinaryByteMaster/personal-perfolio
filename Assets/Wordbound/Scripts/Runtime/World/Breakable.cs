using UnityEngine;

namespace Wordbound
{
    /// <summary>Destructible crates and XP boxes. Any player spell breaks them.</summary>
    [RequireComponent(typeof(Health))]
    public class Breakable : MonoBehaviour
    {
        public float xpReward = 4f;
        [Range(0f, 1f)] public float itemDropChance = 0.2f;
        [Tooltip("Word Chest style crates always drop this item, if set.")]
        public bool guaranteedItem;
        public VocabItemType guaranteedItemType = VocabItemType.WordChest;

        void Awake()
        {
            var h = GetComponent<Health>();
            h.team = Team.Neutral;
            h.Died += OnBroken;
        }

        void OnBroken()
        {
            Loot.DropXp(transform.position, xpReward, xpReward > 10f ? 5 : 2);
            if (guaranteedItem) Loot.DropItem(transform.position, guaranteedItemType);
            else if (Random.value < itemDropChance) Loot.DropRandomItem(transform.position);
            VfxPulse.Spawn(transform.position, 1.2f, new Color(0.8f, 0.6f, 0.3f));
            Destroy(gameObject);
        }
    }
}
