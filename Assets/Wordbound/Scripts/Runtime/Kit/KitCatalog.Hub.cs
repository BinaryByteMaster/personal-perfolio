using UnityEngine;

namespace Wordbound.Kit
{
    // Rest Room / Safe Hub props from the concept board: healing fountain, library, shop, pet station, sofa.
    public static partial class KitCatalog
    {
        static void AddHub()
        {
            var fountain = Add("healing_fountain", "Healing Fountain", KitCategory.Hub, b =>
            {
                b.Prism(KitSlot.StoneDark, Vector3.zero, 0.98f, 0.98f, 0.12f, 8, 22.5f);
                b.Ring(KitSlot.StoneLight, new Vector3(0f, 0.12f, 0f), 0.78f, 0.95f, 0.42f, 8, 22.5f);
                b.Prism(KitSlot.Liquid, new Vector3(0f, 0.12f, 0f), 0.8f, 0.8f, 0.28f, 8, 22.5f, false);
                b.Prism(KitSlot.Stone, new Vector3(0f, 0.12f, 0f), 0.2f, 0.16f, 0.85f, 6);
                b.Prism(KitSlot.StoneLight, new Vector3(0f, 0.95f, 0f), 0.2f, 0.48f, 0.16f, 8, 22.5f, true, false);
                b.Ring(KitSlot.StoneLight, new Vector3(0f, 1.1f, 0f), 0.4f, 0.48f, 0.08f, 8, 22.5f);
                b.Prism(KitSlot.Liquid, new Vector3(0f, 1.05f, 0f), 0.41f, 0.41f, 0.1f, 8, 22.5f, false);
                // floating crystal (two pyramids)
                b.Prism(KitSlot.Liquid, new Vector3(0f, 1.45f, 0f), 0.16f, 0f, 0.3f, 6, 0f, false);
                b.Prism(KitSlot.Liquid, new Vector3(0f, 1.45f, 0f), 0.16f, 0f, -0.25f, 6, 0f, false);
                // water spouts
                for (int i = 0; i < 4; i++)
                {
                    b.Push(new Vector3(0f, 1.05f, 0f), i * 90f + 45f, 35f);
                    b.Box(KitSlot.Liquid, new Vector3(0f, -0.1f, 0.55f), new Vector3(0.06f, 0.06f, 0.4f));
                    b.Pop();
                }
            }, "Rest-hub fountain. Stand next to it to recover health and mana (HealingFountain component).");
            fountain.collider = KitColliderShape.Custom;
            fountain.setup = (root, mesh) =>
            {
                var c = root.AddComponent<BoxCollider>();
                c.center = new Vector3(0f, 0.45f, 0f);
                c.size = new Vector3(1.9f, 0.9f, 1.9f);
                root.AddComponent<HealingFountain>().radius = 2.6f;
                AddLight(root, new Vector3(0f, 1.8f, 0f), KitSlot.Liquid, 6f, 1.4f, false);
            };

            var shelf = Add("bookshelf", "Library Bookshelf", KitCategory.Hub, b =>
            {
                const float w = 1.8f, h = 2.4f, d = 0.5f, back = -0.95f;
                float zc = back + d * 0.5f;
                b.Box(KitSlot.WoodDark, new Vector3(0f, h * 0.5f, back + 0.03f), new Vector3(w, h, 0.06f));
                for (int s = -1; s <= 1; s += 2)
                    b.Box(KitSlot.Wood, new Vector3(s * (w * 0.5f - 0.05f), h * 0.5f, zc), new Vector3(0.1f, h, d), 0.02f);
                b.Box(KitSlot.Wood, new Vector3(0f, h - 0.05f, zc), new Vector3(w + 0.1f, 0.12f, d + 0.06f), 0.03f);
                var bookSlots = new[] { KitSlot.Cloth, KitSlot.ClothTrim, KitSlot.Accent, KitSlot.Leaf, KitSlot.BodyLight, KitSlot.Pot };
                for (int shelfIndex = 0; shelfIndex < 4; shelfIndex++)
                {
                    float y = 0.08f + shelfIndex * 0.58f;
                    b.Box(KitSlot.Wood, new Vector3(0f, y, zc), new Vector3(w - 0.1f, 0.06f, d - 0.02f));
                    if (shelfIndex == 3) break;
                    float x = -w * 0.5f + 0.13f;
                    while (x < w * 0.5f - 0.2f)
                    {
                        float bw = b.Rand(0.07f, 0.13f);
                        float bh = b.Rand(0.32f, 0.46f);
                        float lean = b.Rand(0f, 1f) < 0.12f ? 12f : 0f;
                        b.Box(bookSlots[(int)b.Rand(0f, bookSlots.Length - 0.01f)], new Vector3(x + bw * 0.5f, y + 0.03f + bh * 0.5f, zc + 0.02f),
                            new Vector3(bw, bh, d * 0.75f), 0.01f, 0f, 0f, lean);
                        x += bw + 0.01f + (lean > 0f ? 0.05f : 0f);
                    }
                }
            }, "Word Records library shelf. Back it onto a wall: the back of the piece is the cell edge. Press E to read your word journal.");
            shelf.setup = (root, mesh) => root.AddComponent<KitHubStation>().kind = KitHubStation.Kind.Library;

            var desk = Add("reading_desk", "Reading Desk", KitCategory.Hub, b =>
            {
                b.Box(KitSlot.Wood, new Vector3(0f, 0.72f, 0f), new Vector3(1.4f, 0.08f, 0.75f), 0.02f);
                for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    b.Box(KitSlot.WoodDark, new Vector3(sx * 0.6f, 0.34f, sz * 0.28f), new Vector3(0.08f, 0.68f, 0.08f));
                // open book
                b.Box(KitSlot.Cloth, new Vector3(0f, 0.78f, 0.02f), new Vector3(0.6f, 0.03f, 0.4f));
                b.Box(KitSlot.Horn, new Vector3(-0.14f, 0.81f, 0.02f), new Vector3(0.27f, 0.03f, 0.36f), 0f, 0f, 0f, 6f);
                b.Box(KitSlot.Horn, new Vector3(0.14f, 0.81f, 0.02f), new Vector3(0.27f, 0.03f, 0.36f), 0f, 0f, 0f, -6f);
                // purple word crystal + candle
                b.Prism(KitSlot.StoneDark, new Vector3(0.5f, 0.76f, -0.15f), 0.1f, 0.08f, 0.06f, 6);
                Crystal(b, new Vector3(0.5f, 0.82f, -0.15f), 0.07f, 0.3f, 0f, 0f);
                b.Prism(KitSlot.Horn, new Vector3(-0.5f, 0.76f, -0.15f), 0.04f, 0.04f, 0.18f, 6);
                Flame(b, new Vector3(-0.5f, 0.94f, -0.15f), 0.08f);
            }, "Desk with an open dictionary, a word crystal and a candle. Press E for a vocabulary tip.");
            desk.snap = KitSnap.Half;
            desk.setup = (root, mesh) =>
            {
                root.AddComponent<KitHubStation>().kind = KitHubStation.Kind.Library;
                AddLight(root, new Vector3(-0.5f, 1.3f, -0.15f), KitSlot.Glow, 3f, 0.8f);
            };

            var shop = Add("shop_counter", "Shop Counter", KitCategory.Hub, b =>
            {
                b.Box(KitSlot.Wood, new Vector3(0f, 0.5f, -0.1f), new Vector3(1.8f, 1.0f, 0.7f), 0.04f);
                b.Box(KitSlot.WoodDark, new Vector3(0f, 1.04f, -0.08f), new Vector3(1.95f, 0.1f, 0.82f), 0.03f);
                for (int i = -1; i <= 1; i++)
                    b.Box(KitSlot.WoodDark, new Vector3(i * 0.6f, 0.5f, 0.26f), new Vector3(0.5f, 0.75f, 0.04f), 0.02f);
                b.Box(KitSlot.Cloth, new Vector3(0f, 0.88f, 0.27f), new Vector3(1.8f, 0.14f, 0.04f));
                // goods: potions, a scroll, coins
                for (int i = 0; i < 3; i++)
                {
                    var p = new Vector3(-0.6f + i * 0.2f, 1.09f, -0.05f);
                    var slot = i == 1 ? KitSlot.Liquid : KitSlot.Accent;
                    b.Blob(slot, p + Vector3.up * 0.1f, new Vector3(0.09f, 0.1f, 0.09f), 6, 4);
                    b.Prism(KitSlot.Eye, p + Vector3.up * 0.18f, 0.03f, 0.03f, 0.08f, 5);
                    b.Prism(KitSlot.WoodDark, p + Vector3.up * 0.26f, 0.035f, 0.035f, 0.03f, 5);
                }
                b.PrismX(KitSlot.Horn, new Vector3(0.15f, 1.15f, 0f), 0.06f, 0.4f, 6);
                b.Box(KitSlot.Cloth, new Vector3(0.15f, 1.15f, 0f), new Vector3(0.06f, 0.13f, 0.13f));
                for (int i = 0; i < 5; i++)
                    b.Prism(KitSlot.Gold, new Vector3(0.6f + b.Rand(-0.1f, 0.1f), 1.09f + i * 0.03f, b.Rand(-0.1f, 0.05f)), 0.07f, 0.07f, 0.025f, 8);
                // little sign
                b.Box(KitSlot.WoodDark, new Vector3(-0.85f, 1.45f, -0.35f), new Vector3(0.05f, 0.7f, 0.05f));
                b.Box(KitSlot.ClothTrim, new Vector3(-0.85f, 1.75f, -0.32f), new Vector3(0.4f, 0.25f, 0.04f), 0.02f);
            }, "Shop for special vocabulary items. Customers stand on the +Z side. Press E.");
            shop.setup = (root, mesh) => root.AddComponent<KitHubStation>().kind = KitHubStation.Kind.Shop;

            var pet = Add("pet_station", "Pet Station", KitCategory.Hub, b =>
            {
                b.Ring(KitSlot.Cloth, new Vector3(-0.2f, 0f, -0.1f), 0.45f, 0.7f, 0.25f, 10);
                b.Blob(KitSlot.BodyLight, new Vector3(-0.2f, 0.12f, -0.1f), new Vector3(0.5f, 0.12f, 0.5f), 10, 3, 0f, 0.4f);
                // food bowl
                b.Ring(KitSlot.Pot, new Vector3(0.55f, 0f, 0.45f), 0.14f, 0.22f, 0.12f, 8);
                b.Prism(KitSlot.Leaf, new Vector3(0.55f, 0.02f, 0.45f), 0.15f, 0.15f, 0.08f, 8);
                // sign post with a paw-ish emblem
                b.Box(KitSlot.WoodDark, new Vector3(0.6f, 0.6f, -0.6f), new Vector3(0.08f, 1.2f, 0.08f));
                b.Box(KitSlot.Wood, new Vector3(0.6f, 1.15f, -0.56f), new Vector3(0.5f, 0.35f, 0.05f), 0.02f);
                b.Blob(KitSlot.Gold, new Vector3(0.6f, 1.12f, -0.52f), new Vector3(0.08f, 0.07f, 0.03f), 6, 3);
                for (int i = -1; i <= 1; i++)
                    b.Blob(KitSlot.Gold, new Vector3(0.6f + i * 0.07f, 1.22f - Mathf.Abs(i) * 0.02f, -0.52f), new Vector3(0.03f, 0.03f, 0.02f), 5, 3);
            }, "Bed, bowl and sign where pets are raised and equipped. Press E.");
            pet.setup = (root, mesh) => root.AddComponent<KitHubStation>().kind = KitHubStation.Kind.PetStation;

            var sofa = Add("sofa", "Cosy Sofa", KitCategory.Hub, b =>
            {
                b.Box(KitSlot.WoodDark, new Vector3(0f, 0.15f, 0f), new Vector3(1.8f, 0.3f, 0.8f), 0.04f);
                b.Box(KitSlot.Cloth, new Vector3(0f, 0.4f, 0.05f), new Vector3(1.6f, 0.25f, 0.7f), 0.1f);
                b.Box(KitSlot.Cloth, new Vector3(0f, 0.75f, -0.3f), new Vector3(1.7f, 0.65f, 0.22f), 0.1f);
                for (int s = -1; s <= 1; s += 2)
                    b.Box(KitSlot.Cloth, new Vector3(s * 0.85f, 0.55f, 0f), new Vector3(0.22f, 0.4f, 0.8f), 0.08f);
                b.Box(KitSlot.ClothTrim, new Vector3(-0.45f, 0.68f, -0.12f), new Vector3(0.4f, 0.35f, 0.14f), 0.08f, 10f, -10f);
                b.Box(KitSlot.ClothTrim, new Vector3(0.45f, 0.68f, -0.12f), new Vector3(0.4f, 0.35f, 0.14f), 0.08f, -10f, -10f);
            }, "Lounge sofa for the rest room.");
            sofa.snap = KitSnap.Half;
        }
    }
}
