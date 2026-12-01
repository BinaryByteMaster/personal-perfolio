using UnityEngine;

namespace Wordbound.Kit
{
    // "Destructible Crates (by Dungeon Theme)" from the concept board, plus the XP Box and the Word Chest.
    // Crates keep their own colours whatever the room theme is, because each crate type IS a theme.
    public static partial class KitCatalog
    {
        enum CrateMark { Planks, Square, Gem, Coral, Cross, Diamond, Snowflake, Star, Letters }

        static void AddCrates()
        {
            Crate("crate_wood", "Wood Crate", "Slime / basic", CrateMark.Planks, 12f, 4f, 0.2f,
                "B97A3E", "7A4A24", "7A4A24", "F5C24E", "FFB040");
            Crate("crate_stone", "Stone Crate", "Beastfolk", CrateMark.Square, 18f, 5f, 0.2f,
                "8E8A9A", "5E5A6C", "B9B4C8", "6E6A7E", "FFB040");
            Crate("crate_reinforced", "Reinforced Crate", "Dragon Highlands", CrateMark.Gem, 24f, 7f, 0.3f,
                "C8553A", "8A3424", "F2B23E", "B66BFF", "FFB040");
            Crate("crate_coral", "Coral Crate", "Sunken Ruins", CrateMark.Coral, 15f, 5f, 0.25f,
                "4FB6E0", "2E7FB0", "F4EBD9", "FF7FA0", "6AF2FF");
            Crate("crate_infernal", "Infernal Crate", "Infernal Realm", CrateMark.Cross, 24f, 8f, 0.3f,
                "8A1E3A", "3A0E1E", "2E1A24", "FF4F6A", "FF3F5A");
            Crate("crate_crystal", "Crystal Crate", "Magic / rare", CrateMark.Diamond, 15f, 10f, 0.5f,
                "9A5BE6", "6A36B8", "E2CCFF", "E58BFF", "D78BFF");
            Crate("crate_frozen", "Frozen Crate", "Ice areas", CrateMark.Snowflake, 15f, 6f, 0.25f,
                "5AB8F0", "2F7EC0", "EAF8FF", "BFF0FF", "9AF0FF");
            Crate("crate_gold", "Gold Crate", "High reward", CrateMark.Gem, 20f, 15f, 0.6f,
                "F2B83A", "C0821E", "FFE07A", "E8344B", "FFD24A");

            var xp = Crate("xp_box", "XP Box", "High EXP", CrateMark.Letters, 20f, 25f, 0f,
                "FFD04A", "8A4FD8", "8A4FD8", "8A4FD8", "FFF27A");
            xp.description = "Glowing box packed with experience. Breaks into lots of XP orbs.";
            var baseSetup = xp.setup;
            xp.setup = (root, mesh) =>
            {
                baseSetup(root, mesh);
                AddLight(root, new Vector3(0f, 1.4f, 0f), KitSlot.Glow, 4f, 1.2f, false);
            };

            var chest = Add("word_chest", "Word Chest", KitCategory.Crates, b =>
            {
                b.Box(KitSlot.Wood, new Vector3(0f, 0.3f, 0f), new Vector3(1.0f, 0.56f, 0.7f), 0.03f);
                b.Push(new Vector3(0f, 0.58f, 0f));
                b.PrismX(KitSlot.Wood, Vector3.zero, 0.35f, 1.0f, 10);
                foreach (float x in new[] { -0.42f, 0f, 0.42f })
                    b.PrismX(KitSlot.Metal, new Vector3(x, 0f, 0f), 0.37f, 0.08f, 10);
                b.Pop();
                foreach (float x in new[] { -0.42f, 0.42f })
                    b.Box(KitSlot.Metal, new Vector3(x, 0.3f, 0f), new Vector3(0.08f, 0.58f, 0.74f));
                b.Box(KitSlot.Metal, new Vector3(0f, 0.55f, 0.37f), new Vector3(0.2f, 0.26f, 0.06f), 0.02f);
                b.Blob(KitSlot.Accent, new Vector3(0f, 0.55f, 0.41f), new Vector3(0.06f, 0.07f, 0.03f), 6, 3);
            }, "Random vocabulary reward: always drops an item.");
            chest.themed = false;
            chest.palette = CratePalette("word_chest", "B97A3E", "7A4A24", "F5C24E", "E8344B", "FFD24A");
            chest.isStatic = false;
            chest.snap = KitSnap.Half;
            chest.setup = (root, mesh) => BreakableSetup(root, 25f, 10f, 1f, true);
        }

        static KitPalette CratePalette(string name, string body, string frame, string metal, string accent, string glow)
        {
            var p = new KitPalette(name, KitThemes.Palette(KitTheme.PurpleKeep));
            p.Set(KitSlot.Wood, body).Set(KitSlot.WoodDark, frame).Set(KitSlot.Metal, metal).Set(KitSlot.Accent, accent).Set(KitSlot.Glow, glow);
            return p;
        }

        static KitPieceDef Crate(string id, string name, string theme, CrateMark mark, float hp, float xp, float dropChance,
            string body, string frame, string metal, string accent, string glow)
        {
            var d = Add(id, name, KitCategory.Crates, b => CrateShape(b, mark), $"Breakable crate ({theme}). Any spell breaks it and it drops XP.");
            d.themed = false;
            d.palette = CratePalette(id, body, frame, metal, accent, glow);
            d.isStatic = false;
            d.snap = KitSnap.Half;
            d.setup = (root, mesh) => BreakableSetup(root, hp, xp, dropChance, false);
            return d;
        }

        static void BreakableSetup(GameObject root, float hp, float xp, float dropChance, bool chest)
        {
            var h = root.AddComponent<Health>();
            h.team = Team.Neutral;
            h.maxHealth = hp;
            var br = root.AddComponent<Breakable>();
            br.xpReward = xp;
            br.itemDropChance = dropChance;
            br.guaranteedItem = chest;
        }

        static void CrateShape(LowPolyBuilder b, CrateMark mark)
        {
            const float half = 0.55f;
            b.Box(KitSlot.Wood, new Vector3(0f, half, 0f), new Vector3(1.0f, 1.0f, 1.0f), 0.03f);
            for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
                b.Box(KitSlot.WoodDark, new Vector3(sx * 0.48f, half, sz * 0.48f), new Vector3(0.16f, 1.1f, 0.16f), 0.03f);
            foreach (float y in new[] { 0.08f, 1.02f })
            for (int s = -1; s <= 1; s += 2)
            {
                b.Box(KitSlot.WoodDark, new Vector3(0f, y, s * 0.48f), new Vector3(0.8f, 0.16f, 0.16f), 0.03f);
                b.Box(KitSlot.WoodDark, new Vector3(s * 0.48f, y, 0f), new Vector3(0.16f, 0.16f, 0.8f), 0.03f);
            }
            for (int i = 0; i < 4; i++)
            {
                var rot = Quaternion.Euler(0f, i * 90f, 0f);
                b.Push(rot * new Vector3(0f, half, 0.5f), rot, Vector3.one);
                CrateFace(b, mark);
                b.Pop();
            }
            b.Push(new Vector3(0f, 1.05f, 0f), Quaternion.Euler(-90f, 0f, 0f), Vector3.one);
            CrateFace(b, mark == CrateMark.Letters ? CrateMark.Star : mark);
            b.Pop();
        }

        /// <summary>Decoration on one crate face. Local origin = face centre, +Z out of the face.</summary>
        static void CrateFace(LowPolyBuilder b, CrateMark mark)
        {
            switch (mark)
            {
                case CrateMark.Planks:
                    b.Box(KitSlot.WoodDark, new Vector3(0f, 0f, 0.02f), new Vector3(1.0f, 0.13f, 0.05f), 0.01f, 0f, 0f, 45f);
                    break;
                case CrateMark.Square:
                    b.Box(KitSlot.Metal, new Vector3(0f, 0f, 0.015f), new Vector3(0.5f, 0.5f, 0.04f), 0.03f);
                    b.Box(KitSlot.Accent, new Vector3(0f, 0f, 0.03f), new Vector3(0.3f, 0.3f, 0.04f), 0.02f);
                    break;
                case CrateMark.Gem:
                    b.Box(KitSlot.Metal, new Vector3(0f, 0f, 0.015f), new Vector3(0.42f, 0.42f, 0.04f), 0.02f, 0f, 0f, 45f);
                    b.Box(KitSlot.Accent, new Vector3(0f, 0f, 0.05f), new Vector3(0.24f, 0.24f, 0.08f), 0.04f, 0f, 0f, 45f);
                    break;
                case CrateMark.Coral:
                    for (int i = -1; i <= 1; i++)
                    {
                        b.Box(KitSlot.Accent, new Vector3(i * 0.12f, -0.05f + Mathf.Abs(i) * -0.05f, 0.02f), new Vector3(0.05f, 0.3f, 0.04f), 0f, 0f, 0f, i * -25f);
                        b.Blob(KitSlot.Accent, new Vector3(i * 0.2f, 0.13f - Mathf.Abs(i) * 0.06f, 0.03f), new Vector3(0.06f, 0.06f, 0.03f), 6, 3);
                    }
                    break;
                case CrateMark.Cross:
                    b.Box(KitSlot.Metal, new Vector3(0f, 0f, 0.015f), new Vector3(0.62f, 0.62f, 0.03f), 0.02f);
                    b.Box(KitSlot.Glow, new Vector3(0f, 0f, 0.04f), new Vector3(0.55f, 0.1f, 0.04f), 0f, 0f, 0f, 45f);
                    b.Box(KitSlot.Glow, new Vector3(0f, 0f, 0.04f), new Vector3(0.55f, 0.1f, 0.04f), 0f, 0f, 0f, -45f);
                    break;
                case CrateMark.Diamond:
                    b.Box(KitSlot.Glow, new Vector3(0f, 0f, 0.03f), new Vector3(0.3f, 0.3f, 0.06f), 0.03f, 0f, 0f, 45f);
                    b.Box(KitSlot.Accent, new Vector3(0f, 0f, 0.015f), new Vector3(0.48f, 0.48f, 0.03f), 0.02f, 0f, 0f, 45f);
                    break;
                case CrateMark.Snowflake:
                    for (int i = 0; i < 3; i++)
                        b.Box(KitSlot.Glow, new Vector3(0f, 0f, 0.03f), new Vector3(0.58f, 0.06f, 0.04f), 0f, 0f, 0f, i * 60f);
                    b.Blob(KitSlot.Metal, new Vector3(0f, 0f, 0.04f), new Vector3(0.08f, 0.08f, 0.03f), 6, 3);
                    break;
                case CrateMark.Star:
                    b.Box(KitSlot.Glow, new Vector3(0f, 0f, 0.03f), new Vector3(0.36f, 0.36f, 0.05f), 0.02f, 0f, 0f, 45f);
                    b.Box(KitSlot.Glow, new Vector3(0f, 0f, 0.03f), new Vector3(0.3f, 0.3f, 0.05f), 0.02f);
                    break;
                case CrateMark.Letters:
                    // "XP" in glowing bars on a purple plate. Local +X points to the viewer's left on a
                    // face, so mirror the letters to read correctly from the front.
                    b.Box(KitSlot.Accent, new Vector3(0f, 0f, 0.01f), new Vector3(0.7f, 0.42f, 0.03f), 0.02f);
                    b.Push(Vector3.zero, Quaternion.identity, new Vector3(-1f, 1f, 1f));
                    const float t = 0.055f, z = 0.035f;
                    b.Box(KitSlot.Glow, new Vector3(-0.15f, 0f, z), new Vector3(0.36f, t, 0.03f), 0f, 0f, 0f, 55f);
                    b.Box(KitSlot.Glow, new Vector3(-0.15f, 0f, z), new Vector3(0.36f, t, 0.03f), 0f, 0f, 0f, -55f);
                    b.Box(KitSlot.Glow, new Vector3(0.08f, 0f, z), new Vector3(t, 0.3f, 0.03f));
                    b.Box(KitSlot.Glow, new Vector3(0.16f, 0.125f, z), new Vector3(0.16f, t, 0.03f));
                    b.Box(KitSlot.Glow, new Vector3(0.16f, 0.025f, z), new Vector3(0.16f, t, 0.03f));
                    b.Box(KitSlot.Glow, new Vector3(0.23f, 0.075f, z), new Vector3(t, 0.13f, 0.03f));
                    b.Pop();
                    break;
            }
        }
    }
}
