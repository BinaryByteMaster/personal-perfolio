using UnityEngine;

namespace Wordbound
{
    /// <summary>XP orbs and item pickups dropped by enemies and crates.</summary>
    public static class Loot
    {
        public static void DropXp(Vector3 at, float total, int orbs = 3)
        {
            if (total <= 0f) return;
            for (int i = 0; i < orbs; i++)
            {
                var pos = at + new Vector3(Random.Range(-0.8f, 0.8f), 0.6f, Random.Range(-0.8f, 0.8f));
                var go = Prim.Make(PrimitiveType.Sphere, "XP Orb", pos, Vector3.one * 0.3f,
                    new Color(0.5f, 1f, 1f), keepCollider: false);
                go.AddComponent<XpOrb>().amount = total / orbs;
            }
        }

        public static void DropRandomItem(Vector3 at)
        {
            var values = (VocabItemType[])System.Enum.GetValues(typeof(VocabItemType));
            DropItem(at, values[Random.Range(0, values.Length)]);
        }

        public static void DropItem(Vector3 at, VocabItemType type)
        {
            var go = Prim.Make(PrimitiveType.Cube, type.ToString(), at + Vector3.up * 0.5f, Vector3.one * 0.45f,
                VocabItemCatalog.Get(type).color, keepCollider: false);
            go.AddComponent<ItemPickup>().type = type;
        }
    }
}
