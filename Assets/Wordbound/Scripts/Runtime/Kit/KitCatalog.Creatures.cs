using UnityEngine;
using Wordbound.Core;

namespace Wordbound.Kit
{
    /// <summary>
    /// Placeholder stand-ins for characters and enemies: chunky, cute, low-poly shapes with the right size
    /// and colour so rooms can be built and play-tested before the final character models exist. Enemy
    /// prefabs carry working gameplay (Health, EnemyBrain with attack words), so a room is playable as soon
    /// as it has a Kit Scene object and a Player Start.
    /// Swap the child "Mesh" object for a real model later; the gameplay components stay on the root.
    /// </summary>
    public static partial class KitCatalog
    {
        struct EnemyStats
        {
            public float hp, speed, damage, xp, height, radius;
            public Element element;
            public string[] words;
            public bool ranged, boss;
        }

        static KitPalette CreaturePalette(string name, string body, string light, string dark, string accent = null,
            string horn = null, string glow = null, string skin = null)
        {
            var p = new KitPalette(name, KitThemes.Palette(KitTheme.PurpleKeep));
            p.Set(KitSlot.Body, body).Set(KitSlot.BodyLight, light).Set(KitSlot.BodyDark, dark);
            if (accent != null) p.Set(KitSlot.Accent, accent);
            if (horn != null) p.Set(KitSlot.Horn, horn);
            if (glow != null) p.Set(KitSlot.Glow, glow);
            if (skin != null) p.Set(KitSlot.Skin, skin);
            return p;
        }

        static KitPieceDef Creature(string id, string name, KitCategory cat, KitPalette palette, System.Action<LowPolyBuilder> build, string description)
        {
            var d = Add(id, name, cat, build, description);
            d.themed = false;
            d.palette = palette;
            d.snap = KitSnap.Free;
            d.collider = KitColliderShape.Custom;
            d.isStatic = false;
            return d;
        }

        static void Scaled(LowPolyBuilder b, float scale, System.Action<LowPolyBuilder> build)
        {
            b.Push(Vector3.zero, Quaternion.identity, Vector3.one * scale);
            build(b);
            b.Pop();
        }

        // ---- Characters ------------------------------------------------------------------------
        static void AddCharacters()
        {
            Creature("wizard", "Wizard (Player)", KitCategory.Characters,
                CreaturePalette("wizard", "8E52D6", "C8A2FF", "5E2FA0", "FF8AC8", null, "E58BFF"), Wizard,
                "Player stand-in: purple witch hat, robe and crystal staff. Kit Scene uses it as the wizard's look.");

            Creature("pet_dragon", "Pet: Little Dragon", KitCategory.Characters,
                CreaturePalette("pet_dragon", "E8483A", "FFC27A", "A82A2A", null, "FFE2A0"), b => PetDragon(b),
                "Small dragon companion stand-in.");

            Creature("pet_fox", "Pet: Spirit Fox", KitCategory.Characters,
                CreaturePalette("pet_fox", "FFFFFF", "FFD0D8", "E8604A", "FF8A5A"), PetFox,
                "Fluffy fox companion stand-in.");

            var demon = Creature("contract_demon", "Contract Demon (NPC)", KitCategory.Characters,
                CreaturePalette("contract_demon", "8A4FD8", "C9A2FF", "5A2C9E", null, "F3D9A4"), ContractDemonShape,
                "Friendly horned NPC with a contract scroll. Press E near it for vocabulary challenges.");
            demon.setup = (root, mesh) =>
            {
                var c = root.AddComponent<CapsuleCollider>();
                c.center = new Vector3(0f, 0.8f, 0f);
                c.height = 1.6f;
                c.radius = 0.45f;
                root.AddComponent<ContractDemon>();
            };
        }

        static void Wizard(LowPolyBuilder b)
        {
            // robe
            b.Prism(KitSlot.Body, Vector3.zero, 0.42f, 0.2f, 0.78f, 8, 22.5f);
            b.Ring(KitSlot.BodyLight, new Vector3(0f, 0.7f, 0f), 0.12f, 0.26f, 0.08f, 8, 22.5f);
            b.Box(KitSlot.Gold, new Vector3(0f, 0.42f, 0.3f), new Vector3(0.12f, 0.12f, 0.04f), 0.01f, 0f, 0f, 45f);
            // arms
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.26f, 0.62f, 0.02f), 0f, 0f, s * 25f);
                b.Prism(KitSlot.Body, new Vector3(0f, -0.3f, 0f), 0.09f, 0.07f, 0.3f, 6);
                b.Blob(KitSlot.Skin, new Vector3(0f, -0.34f, 0f), Vector3.one * 0.06f, 6, 3);
                b.Pop();
            }
            // head, hair, eyes
            b.Blob(KitSlot.Accent, new Vector3(0f, 1.06f, -0.05f), new Vector3(0.36f, 0.34f, 0.34f), 10, 6);
            b.Blob(KitSlot.Skin, new Vector3(0f, 1.02f, 0.03f), new Vector3(0.3f, 0.29f, 0.28f), 10, 6);
            for (int s = -1; s <= 1; s += 2)
                b.Blob(KitSlot.Accent, new Vector3(s * 0.3f, 0.86f, -0.04f), new Vector3(0.1f, 0.22f, 0.1f), 6, 4);
            Eyes(b, 1.0f, 0.26f, 0.22f, 0.065f);
            b.Blob(KitSlot.Accent, new Vector3(-0.17f, 0.92f, 0.25f), new Vector3(0.05f, 0.025f, 0.02f), 5, 3);
            b.Blob(KitSlot.Accent, new Vector3(0.17f, 0.92f, 0.25f), new Vector3(0.05f, 0.025f, 0.02f), 5, 3);
            // hat
            b.Prism(KitSlot.BodyDark, new Vector3(0f, 1.22f, 0f), 0.56f, 0.5f, 0.06f, 12);
            b.Ring(KitSlot.Gold, new Vector3(0f, 1.27f, 0f), 0.26f, 0.32f, 0.08f, 10);
            b.Push(new Vector3(0f, 1.27f, 0f), 0f, -12f);
            b.Prism(KitSlot.Body, Vector3.zero, 0.3f, 0.12f, 0.42f, 10);
            b.Push(new Vector3(0f, 0.42f, 0f), 0f, -25f);
            b.Prism(KitSlot.Body, Vector3.zero, 0.12f, 0f, 0.3f, 8);
            b.Pop();
            b.Pop();
            b.Box(KitSlot.Gold, new Vector3(0f, 1.32f, 0.3f), new Vector3(0.1f, 0.1f, 0.03f));
            // staff
            b.Push(new Vector3(0.44f, 0f, 0.12f), 0f, 0f, -6f);
            b.Prism(KitSlot.WoodDark, Vector3.zero, 0.035f, 0.04f, 1.35f, 6);
            b.Ring(KitSlot.Gold, new Vector3(0f, 1.3f, 0f), 0.06f, 0.1f, 0.08f, 6);
            b.Prism(KitSlot.Glow, new Vector3(0f, 1.48f, 0f), 0.11f, 0f, 0.2f, 6, 0f, false);
            b.Prism(KitSlot.Glow, new Vector3(0f, 1.48f, 0f), 0.11f, 0f, -0.14f, 6, 0f, false);
            b.Pop();
        }

        static void PetDragon(LowPolyBuilder b)
        {
            b.Blob(KitSlot.Body, new Vector3(0f, 0.3f, 0f), new Vector3(0.24f, 0.22f, 0.28f), 8, 5);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 0.27f, 0.12f), new Vector3(0.16f, 0.15f, 0.14f), 8, 4);
            b.Blob(KitSlot.Body, new Vector3(0f, 0.58f, 0.12f), new Vector3(0.22f, 0.2f, 0.2f), 8, 5);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 0.53f, 0.3f), new Vector3(0.11f, 0.08f, 0.08f), 6, 3);
            Eyes(b, 0.62f, 0.27f, 0.17f, 0.05f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.1f, 0.74f, 0.08f), 0f, -20f, s * -20f);
                b.Prism(KitSlot.Horn, Vector3.zero, 0.04f, 0f, 0.14f, 5);
                b.Pop();
                b.DoubleFace(KitSlot.BodyDark, new Vector3(s * 0.15f, 0.42f, -0.02f), new Vector3(s * 0.5f, 0.62f, -0.15f),
                    new Vector3(s * 0.42f, 0.42f, -0.18f), new Vector3(s * 0.32f, 0.36f, -0.12f));
                b.Prism(KitSlot.Body, new Vector3(s * 0.12f, 0f, 0.05f), 0.06f, 0.07f, 0.14f, 6);
            }
            b.Push(new Vector3(0f, 0.22f, -0.22f), 0f, -110f);
            b.Prism(KitSlot.Body, Vector3.zero, 0.08f, 0f, 0.35f, 6);
            b.Pop();
        }

        static void PetFox(LowPolyBuilder b)
        {
            b.Blob(KitSlot.Body, new Vector3(0f, 0.28f, 0f), new Vector3(0.2f, 0.2f, 0.28f), 8, 5);
            b.Blob(KitSlot.Body, new Vector3(0f, 0.55f, 0.12f), new Vector3(0.22f, 0.19f, 0.19f), 8, 5);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 0.5f, 0.28f), new Vector3(0.08f, 0.06f, 0.08f), 6, 3);
            b.Blob(KitSlot.Pupil, new Vector3(0f, 0.52f, 0.35f), Vector3.one * 0.025f, 5, 3);
            Eyes(b, 0.6f, 0.25f, 0.18f, 0.045f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.12f, 0.68f, 0.1f), 0f, 0f, s * -18f);
                b.Prism(KitSlot.Body, Vector3.zero, 0.08f, 0f, 0.2f, 4, 45f);
                b.Prism(KitSlot.BodyDark, new Vector3(0f, 0.01f, 0.02f), 0.05f, 0f, 0.14f, 4, 45f);
                b.Pop();
                b.Prism(KitSlot.Body, new Vector3(s * 0.1f, 0f, 0.1f), 0.05f, 0.06f, 0.14f, 6);
                b.Prism(KitSlot.Body, new Vector3(s * 0.1f, 0f, -0.12f), 0.05f, 0.06f, 0.14f, 6);
            }
            // big two-tone tail
            b.Blob(KitSlot.BodyDark, new Vector3(0f, 0.42f, -0.38f), new Vector3(0.17f, 0.24f, 0.17f), 8, 5);
            b.Blob(KitSlot.Body, new Vector3(0f, 0.62f, -0.43f), new Vector3(0.13f, 0.14f, 0.13f), 8, 4);
        }

        static void ContractDemonShape(LowPolyBuilder b)
        {
            b.Prism(KitSlot.BodyDark, Vector3.zero, 0.45f, 0.24f, 0.8f, 8, 22.5f);
            b.Blob(KitSlot.Body, new Vector3(0f, 1.1f, 0f), new Vector3(0.38f, 0.36f, 0.34f), 10, 6);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 1.0f, 0.22f), new Vector3(0.2f, 0.14f, 0.1f), 8, 4);
            Eyes(b, 1.16f, 0.27f, 0.26f, 0.08f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.28f, 1.35f, 0f), 0f, 0f, s * -35f);
                b.Prism(KitSlot.Horn, Vector3.zero, 0.09f, 0f, 0.35f, 6);
                b.Pop();
                // pointy ears
                b.Push(new Vector3(s * 0.38f, 1.12f, 0f), 0f, 0f, s * -80f);
                b.Prism(KitSlot.Body, Vector3.zero, 0.07f, 0f, 0.2f, 4);
                b.Pop();
            }
            // contract scroll held in front
            b.PrismX(KitSlot.Horn, new Vector3(0f, 0.65f, 0.38f), 0.07f, 0.5f, 6);
            b.Box(KitSlot.Horn, new Vector3(0f, 0.5f, 0.42f), new Vector3(0.4f, 0.3f, 0.02f));
            b.Blob(KitSlot.Accent, new Vector3(0f, 0.45f, 0.44f), new Vector3(0.06f, 0.06f, 0.02f), 6, 3);
            for (int s = -1; s <= 1; s += 2)
                b.Blob(KitSlot.Body, new Vector3(s * 0.25f, 0.62f, 0.36f), Vector3.one * 0.08f, 6, 3);
            // tail
            b.Push(new Vector3(0f, 0.3f, -0.35f), 0f, -120f);
            b.Prism(KitSlot.BodyDark, Vector3.zero, 0.05f, 0.03f, 0.45f, 5);
            b.Pop();
            b.Prism(KitSlot.BodyDark, new Vector3(0f, 0.68f, -0.72f), 0.1f, 0f, 0.15f, 3);
        }

        // ---- Enemies ---------------------------------------------------------------------------
        static void AddEnemies()
        {
            Enemy("slime", "Slime", CreaturePalette("slime", "6FD94A", "C8F7A0", "3E9E2E"), b => Slime(b, false),
                new EnemyStats { hp = 30, speed = 2.6f, damage = 8, xp = 8, element = Element.Nature, words = new[] { "crush", "weaken" }, height = 0.8f, radius = 0.45f });
            Enemy("slime_ice", "Ice Slime", CreaturePalette("slime_ice", "5CC6FF", "D2F2FF", "2E86C8"), b => Slime(b, false),
                new EnemyStats { hp = 32, speed = 2.3f, damage = 9, xp = 10, element = Element.Ice, words = new[] { "freeze" }, ranged = true, height = 0.8f, radius = 0.45f });
            Enemy("slime_fire", "Fire Slime", CreaturePalette("slime_fire", "FF7A2A", "FFD08A", "C8481A"), b => Slime(b, false),
                new EnemyStats { hp = 30, speed = 2.8f, damage = 9, xp = 10, element = Element.Fire, words = new[] { "ignite" }, height = 0.8f, radius = 0.45f });
            Enemy("slime_poison", "Poison Slime", CreaturePalette("slime_poison", "A65CE6", "E2C2FF", "6A2EA8"), b => Slime(b, false),
                new EnemyStats { hp = 30, speed = 2.6f, damage = 9, xp = 10, element = Element.Nature, words = new[] { "poison", "drain" }, height = 0.8f, radius = 0.45f });
            Enemy("slime_gold", "Gold Slime", CreaturePalette("slime_gold", "FFC83A", "FFF0A0", "D08A1A"), b => Slime(b, false),
                new EnemyStats { hp = 40, speed = 3.4f, damage = 6, xp = 40, element = Element.Light, words = new[] { "weaken" }, height = 0.8f, radius = 0.45f });
            Enemy("slime_king", "Slime King (Boss)", CreaturePalette("slime_king", "4FA8FF", "C8E6FF", "2A6CC8"), b => Scaled(b, 2.4f, x => Slime(x, true)),
                new EnemyStats { hp = 260, speed = 1.7f, damage = 22, xp = 120, element = Element.Water, words = new[] { "crush", "drain", "darken", "wither" }, boss = true, height = 2.1f, radius = 1.05f });

            Enemy("beast_brute", "Horned Brute", CreaturePalette("beast_brute", "9A5A34", "E0B08A", "5E361E", null, "F3E2C0"), Brute,
                new EnemyStats { hp = 90, speed = 2.2f, damage = 18, xp = 30, element = Element.Earth, words = new[] { "shatter", "crush" }, height = 1.9f, radius = 0.55f });
            Enemy("beast_cat", "Cat Rogue", CreaturePalette("beast_cat", "8A6AE0", "E6DAFF", "4E3A9A", "FFD24A"), CatRogue,
                new EnemyStats { hp = 45, speed = 3.4f, damage = 10, xp = 14, element = Element.Shadow, words = new[] { "weaken", "darken" }, height = 1.3f, radius = 0.4f });

            Enemy("brute_chief", "Brute Chief (Boss)", CreaturePalette("brute_chief", "7A4A9A", "D2B2E6", "4A2A66", null, "F7E2B0"),
                b => { Scaled(b, 1.7f, Brute); Crown(b, new Vector3(0f, 1.7f * 1.72f, 0.08f), 0.3f); },
                new EnemyStats { hp = 300, speed = 2.0f, damage = 26, xp = 140, element = Element.Earth, words = new[] { "shatter", "crush", "weaken" }, boss = true, height = 3.2f, radius = 0.95f });

            Enemy("dragonkin", "Dragonkin", CreaturePalette("dragonkin", "E8582A", "FFD08A", "A83A1E", null, "FFE6B0"), Dragonkin,
                new EnemyStats { hp = 70, speed = 2.6f, damage = 14, xp = 22, element = Element.Fire, words = new[] { "ignite", "shatter" }, height = 1.6f, radius = 0.5f });
            Enemy("wyrm", "Earth Wyrm", CreaturePalette("wyrm", "B07A3E", "F0CC8A", "6E4622", null, "F3E2C0"), Wyrm,
                new EnemyStats { hp = 80, speed = 2.4f, damage = 16, xp = 25, element = Element.Earth, words = new[] { "crush", "shatter" }, height = 1.2f, radius = 0.6f });

            Enemy("wyrm_elder", "Elder Wyrm (Boss)", CreaturePalette("wyrm_elder", "D8482A", "FFD08A", "8A2A1A", null, "FFE6B0"),
                b => { Scaled(b, 2.2f, Wyrm); Crown(b, new Vector3(0f, 2.2f * 1.2f, 2.2f * 0.88f), 0.28f); },
                new EnemyStats { hp = 340, speed = 1.9f, damage = 26, xp = 160, element = Element.Fire, words = new[] { "ignite", "shatter", "crush" }, boss = true, height = 2.6f, radius = 1.2f });

            Enemy("sea_biter", "Sea Biter", CreaturePalette("sea_biter", "4F8FD8", "DDEFFF", "2E5A9E"), SeaBiter,
                new EnemyStats { hp = 50, speed = 3.0f, damage = 12, xp = 16, element = Element.Water, words = new[] { "drain", "crush" }, height = 1.3f, radius = 0.5f });
            Enemy("octo", "Octo", CreaturePalette("octo", "FF7FB8", "FFD2E6", "C84A8A"), b => Octo(b, false),
                new EnemyStats { hp = 45, speed = 2.2f, damage = 10, xp = 15, element = Element.Water, words = new[] { "drain", "weaken" }, ranged = true, height = 1.2f, radius = 0.5f });
            Enemy("kraken", "Kraken (Boss)", CreaturePalette("kraken", "9A4FD8", "D8B2FF", "5E2A9E", "FFD24A"), b => Scaled(b, 2.6f, x => Octo(x, true)),
                new EnemyStats { hp = 320, speed = 1.5f, damage = 24, xp = 150, element = Element.Water, words = new[] { "drain", "crush", "curse", "wither" }, boss = true, height = 3f, radius = 1.2f });

            Enemy("imp", "Imp", CreaturePalette("imp", "E84A5A", "FFC0C8", "A82A3A", null, "F3D9A4"), b => Imp(b, false),
                new EnemyStats { hp = 35, speed = 3.3f, damage = 9, xp = 12, element = Element.Fire, words = new[] { "ignite", "curse" }, height = 1.0f, radius = 0.4f });
            Enemy("demon_lord", "Demon Lord (Boss)", CreaturePalette("demon_lord", "8A3AD8", "D2A8FF", "4E1E8A", "FF4F9A", "F7D27A"), b => Scaled(b, 2.4f, x => Imp(x, true)),
                new EnemyStats { hp = 400, speed = 1.8f, damage = 28, xp = 200, element = Element.Shadow, words = new[] { "curse", "darken", "wither", "drain" }, boss = true, height = 2.4f, radius = 1.0f });
        }

        static void Enemy(string id, string name, KitPalette palette, System.Action<LowPolyBuilder> build, EnemyStats s)
        {
            var d = Creature(id, name, KitCategory.Enemies, palette, build,
                $"{s.element} enemy stand-in. Shouts: {string.Join(", ", s.words)}. Cast the opposite word to counter.");
            d.setup = (root, mesh) =>
            {
                var cc = root.AddComponent<CharacterController>();
                cc.height = Mathf.Max(s.height, s.radius * 2f);
                cc.radius = s.radius;
                cc.center = new Vector3(0f, cc.height * 0.5f, 0f);
                var h = root.AddComponent<Health>();
                h.team = Team.Enemy;
                h.element = s.element;
                h.maxHealth = s.hp;
                root.AddComponent<StatusEffects>();
                var brain = root.AddComponent<EnemyBrain>();
                brain.displayName = name.Replace(" (Boss)", "");
                brain.isBoss = s.boss;
                brain.moveSpeed = s.speed;
                brain.attackDamage = s.damage;
                brain.attackWords = s.words;
                brain.xpReward = s.xp;
                brain.ranged = s.ranged;
                brain.attackRange = s.ranged ? 9f : 1.2f + s.radius * 1.4f;
                brain.windupSeconds = s.boss ? 2.2f : 1.7f;
                brain.itemDropChance = s.boss ? 1f : 0.2f;
            };
        }

        static void Slime(LowPolyBuilder b, bool king)
        {
            b.Blob(KitSlot.Body, new Vector3(0f, 0.36f, 0f), new Vector3(0.48f, 0.4f, 0.46f), 10, 6, 0f, 0.25f);
            b.Blob(KitSlot.BodyLight, new Vector3(-0.17f, 0.6f, 0.16f), new Vector3(0.12f, 0.07f, 0.1f), 6, 3);
            b.Blob(KitSlot.BodyDark, new Vector3(0.3f, 0.06f, 0.25f), new Vector3(0.12f, 0.06f, 0.12f), 6, 3);
            Eyes(b, 0.42f, 0.38f, 0.3f, 0.08f);
            b.Blob(KitSlot.Pupil, new Vector3(0f, 0.27f, 0.44f), new Vector3(0.05f, 0.025f, 0.02f), 5, 3);
            if (king) Crown(b, new Vector3(0f, 0.68f, 0f), 0.22f);
        }

        static void Brute(LowPolyBuilder b)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                b.Box(KitSlot.BodyDark, new Vector3(s * 0.2f, 0.28f, 0f), new Vector3(0.24f, 0.56f, 0.28f), 0.06f);
                b.Box(KitSlot.Horn, new Vector3(s * 0.2f, 0.05f, 0.04f), new Vector3(0.26f, 0.1f, 0.32f), 0.03f);
                b.Push(new Vector3(s * 0.5f, 1.1f, 0.05f), 0f, 0f, s * 12f);
                b.Box(KitSlot.Body, new Vector3(0f, -0.25f, 0f), new Vector3(0.22f, 0.55f, 0.24f), 0.07f);
                b.Pop();
            }
            b.Box(KitSlot.Body, new Vector3(0f, 0.9f, 0f), new Vector3(0.8f, 0.7f, 0.5f), 0.14f);
            b.Box(KitSlot.BodyLight, new Vector3(0f, 0.82f, 0.22f), new Vector3(0.48f, 0.42f, 0.1f), 0.08f);
            b.Box(KitSlot.Metal, new Vector3(0f, 0.6f, 0f), new Vector3(0.84f, 0.1f, 0.54f), 0.03f);
            b.Box(KitSlot.Body, new Vector3(0f, 1.48f, 0.05f), new Vector3(0.56f, 0.48f, 0.48f), 0.12f);
            b.Box(KitSlot.BodyLight, new Vector3(0f, 1.38f, 0.31f), new Vector3(0.34f, 0.22f, 0.14f), 0.06f);
            b.Blob(KitSlot.Pupil, new Vector3(-0.07f, 1.4f, 0.38f), Vector3.one * 0.025f, 5, 3);
            b.Blob(KitSlot.Pupil, new Vector3(0.07f, 1.4f, 0.38f), Vector3.one * 0.025f, 5, 3);
            Eyes(b, 1.56f, 0.28f, 0.26f, 0.06f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.3f, 1.62f, 0.05f), 0f, -10f, s * -70f);
                b.Prism(KitSlot.Horn, Vector3.zero, 0.08f, 0f, 0.35f, 6);
                b.Pop();
            }
            // big axe
            b.Push(new Vector3(0.62f, 0.4f, 0.25f), 0f, 15f);
            b.Prism(KitSlot.WoodDark, Vector3.zero, 0.04f, 0.04f, 1.3f, 6);
            b.Hexahedron(KitSlot.Metal,
                new Vector3(0.03f, 0.95f, -0.03f), new Vector3(0.03f, 0.95f, 0.03f), new Vector3(0.03f, 1.3f, 0.03f), new Vector3(0.03f, 1.3f, -0.03f),
                new Vector3(0.38f, 0.85f, -0.015f), new Vector3(0.38f, 0.85f, 0.015f), new Vector3(0.38f, 1.4f, 0.015f), new Vector3(0.38f, 1.4f, -0.015f));
            b.Pop();
        }

        static void CatRogue(LowPolyBuilder b)
        {
            for (int s = -1; s <= 1; s += 2)
                b.Prism(KitSlot.BodyDark, new Vector3(s * 0.12f, 0f, 0f), 0.08f, 0.09f, 0.35f, 6);
            b.Prism(KitSlot.Body, new Vector3(0f, 0.3f, 0f), 0.28f, 0.2f, 0.45f, 8);
            b.Blob(KitSlot.Body, new Vector3(0f, 0.98f, 0.02f), new Vector3(0.32f, 0.28f, 0.28f), 10, 6);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 0.9f, 0.2f), new Vector3(0.16f, 0.1f, 0.1f), 8, 3);
            Eyes(b, 1.0f, 0.26f, 0.22f, 0.07f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.18f, 1.18f, 0f), 0f, 0f, s * -20f);
                b.Prism(KitSlot.Body, Vector3.zero, 0.1f, 0f, 0.24f, 4, 45f);
                b.Prism(KitSlot.BodyLight, new Vector3(0f, 0.01f, 0.03f), 0.06f, 0f, 0.16f, 4, 45f);
                b.Pop();
            }
            b.Box(KitSlot.Accent, new Vector3(0f, 0.75f, 0.05f), new Vector3(0.5f, 0.08f, 0.4f), 0.02f);
            // tail and dagger
            b.Push(new Vector3(0f, 0.4f, -0.2f), 0f, -60f);
            b.Prism(KitSlot.Body, Vector3.zero, 0.05f, 0.04f, 0.5f, 5);
            b.Pop();
            b.Box(KitSlot.Metal, new Vector3(0.35f, 0.55f, 0.25f), new Vector3(0.05f, 0.35f, 0.08f), 0.01f, 0f, 30f);
        }

        static void Dragonkin(LowPolyBuilder b)
        {
            for (int s = -1; s <= 1; s += 2)
                b.Box(KitSlot.BodyDark, new Vector3(s * 0.17f, 0.22f, 0f), new Vector3(0.2f, 0.44f, 0.26f), 0.05f);
            b.Blob(KitSlot.Body, new Vector3(0f, 0.75f, 0f), new Vector3(0.36f, 0.38f, 0.3f), 8, 5);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 0.72f, 0.16f), new Vector3(0.22f, 0.28f, 0.16f), 8, 4);
            b.Blob(KitSlot.Body, new Vector3(0f, 1.25f, 0.05f), new Vector3(0.28f, 0.26f, 0.28f), 8, 5);
            b.Box(KitSlot.Body, new Vector3(0f, 1.18f, 0.3f), new Vector3(0.3f, 0.18f, 0.24f), 0.06f);
            Eyes(b, 1.3f, 0.26f, 0.24f, 0.06f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.15f, 1.45f, -0.02f), 0f, -35f, s * -15f);
                b.Prism(KitSlot.Horn, Vector3.zero, 0.06f, 0f, 0.3f, 5);
                b.Pop();
                b.DoubleFace(KitSlot.BodyDark, new Vector3(s * 0.2f, 0.95f, -0.2f), new Vector3(s * 0.75f, 1.3f, -0.4f),
                    new Vector3(s * 0.7f, 0.85f, -0.4f), new Vector3(s * 0.45f, 0.75f, -0.3f));
                b.Push(new Vector3(s * 0.36f, 0.95f, 0.05f), 0f, 0f, s * 15f);
                b.Box(KitSlot.Body, new Vector3(0f, -0.2f, 0f), new Vector3(0.14f, 0.42f, 0.16f), 0.05f);
                b.Pop();
            }
            b.Push(new Vector3(0f, 0.45f, -0.22f), 0f, -115f);
            b.Prism(KitSlot.Body, Vector3.zero, 0.14f, 0f, 0.7f, 6);
            b.Pop();
            // spear
            b.Push(new Vector3(0.45f, 0.1f, 0.2f), 0f, 10f);
            b.Prism(KitSlot.WoodDark, Vector3.zero, 0.03f, 0.03f, 1.5f, 6);
            b.Prism(KitSlot.Metal, new Vector3(0f, 1.5f, 0f), 0.07f, 0f, 0.25f, 4);
            b.Pop();
        }

        static void Wyrm(LowPolyBuilder b)
        {
            b.Blob(KitSlot.Body, new Vector3(0f, 0.55f, 0f), new Vector3(0.42f, 0.36f, 0.75f), 8, 5);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 0.38f, 0.05f), new Vector3(0.3f, 0.2f, 0.6f), 8, 4);
            for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
                b.Prism(KitSlot.BodyDark, new Vector3(sx * 0.28f, 0f, sz * 0.4f), 0.1f, 0.12f, 0.45f, 6);
            b.Push(new Vector3(0f, 0.75f, 0.6f), 0f, 35f);
            b.Prism(KitSlot.Body, Vector3.zero, 0.2f, 0.17f, 0.35f, 6);
            b.Pop();
            b.Blob(KitSlot.Body, new Vector3(0f, 1.0f, 0.88f), new Vector3(0.26f, 0.22f, 0.28f), 8, 5);
            b.Box(KitSlot.Body, new Vector3(0f, 0.94f, 1.12f), new Vector3(0.26f, 0.16f, 0.22f), 0.05f);
            Eyes(b, 1.06f, 1.1f, 0.24f, 0.055f);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.13f, 1.15f, 0.8f), 0f, -50f, s * -20f);
                b.Prism(KitSlot.Horn, Vector3.zero, 0.05f, 0f, 0.3f, 5);
                b.Pop();
            }
            for (int i = 0; i < 4; i++)
                b.Prism(KitSlot.Horn, new Vector3(0f, 0.86f - i * 0.03f, 0.35f - i * 0.28f), 0.07f, 0f, 0.18f, 4);
            b.Push(new Vector3(0f, 0.5f, -0.65f), 0f, -100f);
            b.Prism(KitSlot.Body, Vector3.zero, 0.18f, 0f, 0.8f, 6);
            b.Pop();
        }

        static void SeaBiter(LowPolyBuilder b)
        {
            b.Blob(KitSlot.Body, new Vector3(0f, 0.75f, 0f), new Vector3(0.36f, 0.38f, 0.68f), 10, 6);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 0.6f, 0.1f), new Vector3(0.28f, 0.22f, 0.55f), 8, 4);
            Eyes(b, 0.85f, 0.5f, 0.36f, 0.075f);
            for (int i = -2; i <= 2; i++)
                b.Prism(KitSlot.Eye, new Vector3(i * 0.06f, 0.62f, 0.6f - Mathf.Abs(i) * 0.03f), 0.025f, 0f, -0.07f, 3);
            b.DoubleFace(KitSlot.BodyDark, new Vector3(0f, 1.05f, 0.1f), new Vector3(0f, 1.45f, -0.25f), new Vector3(0f, 1.05f, -0.3f));
            b.DoubleFace(KitSlot.BodyDark, new Vector3(0f, 0.75f, -0.62f), new Vector3(0f, 1.15f, -1.0f), new Vector3(0f, 0.75f, -0.82f), new Vector3(0f, 0.35f, -1.0f));
            for (int s = -1; s <= 1; s += 2)
                b.DoubleFace(KitSlot.BodyDark, new Vector3(s * 0.3f, 0.6f, 0.15f), new Vector3(s * 0.65f, 0.4f, -0.1f), new Vector3(s * 0.3f, 0.6f, -0.12f));
        }

        static void Octo(LowPolyBuilder b, bool crowned)
        {
            b.Blob(KitSlot.Body, new Vector3(0f, 0.85f, -0.05f), new Vector3(0.42f, 0.48f, 0.42f), 10, 6);
            b.Blob(KitSlot.BodyLight, new Vector3(-0.15f, 1.12f, 0.1f), new Vector3(0.12f, 0.08f, 0.1f), 6, 3);
            Eyes(b, 0.78f, 0.32f, 0.3f, 0.085f);
            for (int i = 0; i < 8; i++)
            {
                float yaw = i * 45f + 22.5f;
                b.Push(new Vector3(0f, 0.5f, -0.05f), yaw);
                b.Push(new Vector3(0f, 0f, 0.22f), 0f, 120f);
                b.Prism(KitSlot.Body, Vector3.zero, 0.09f, 0.07f, 0.35f, 6);
                b.Push(new Vector3(0f, 0.35f, 0f), 0f, -55f);
                b.Prism(KitSlot.Body, Vector3.zero, 0.07f, 0.03f, 0.3f, 6);
                b.Pop();
                b.Pop();
                b.Blob(KitSlot.BodyDark, new Vector3(0f, -0.35f, 0.42f), Vector3.one * 0.04f, 5, 3);
                b.Pop();
            }
            if (crowned) Crown(b, new Vector3(0f, 1.25f, -0.05f), 0.2f);
        }

        static void Imp(LowPolyBuilder b, bool lord)
        {
            for (int s = -1; s <= 1; s += 2)
                b.Prism(KitSlot.BodyDark, new Vector3(s * 0.12f, 0f, 0f), 0.07f, 0.08f, 0.25f, 6);
            b.Blob(KitSlot.Body, new Vector3(0f, 0.55f, 0f), new Vector3(0.34f, 0.36f, 0.3f), 10, 6);
            b.Blob(KitSlot.BodyLight, new Vector3(0f, 0.45f, 0.18f), new Vector3(0.2f, 0.18f, 0.12f), 8, 4);
            Eyes(b, 0.65f, 0.26f, 0.24f, 0.07f);
            b.Blob(KitSlot.Pupil, new Vector3(0f, 0.5f, 0.3f), new Vector3(0.06f, 0.02f, 0.02f), 5, 3);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Push(new Vector3(s * 0.18f, 0.85f, 0f), 0f, 0f, s * -25f);
                b.Prism(KitSlot.Horn, Vector3.zero, 0.06f, 0f, 0.26f, 5);
                b.Pop();
                // bat wings: two panels per side
                b.DoubleFace(KitSlot.BodyDark, new Vector3(s * 0.2f, 0.65f, -0.2f), new Vector3(s * 0.7f, 0.95f, -0.3f), new Vector3(s * 0.55f, 0.55f, -0.3f));
                b.DoubleFace(KitSlot.BodyDark, new Vector3(s * 0.2f, 0.6f, -0.2f), new Vector3(s * 0.55f, 0.55f, -0.3f), new Vector3(s * 0.4f, 0.38f, -0.25f));
            }
            b.Push(new Vector3(0f, 0.35f, -0.25f), 0f, -120f);
            b.Prism(KitSlot.Body, Vector3.zero, 0.04f, 0.03f, 0.45f, 5);
            b.Pop();
            b.Box(KitSlot.BodyDark, new Vector3(0f, 0.5f, -0.68f), new Vector3(0.12f, 0.12f, 0.04f), 0f, 0f, 0f, 45f);
            if (lord) Crown(b, new Vector3(0f, 0.86f, 0f), 0.16f);
        }
    }
}
