using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// Builds a playable greybox dungeon room out of primitives at runtime: wizard, pet, cover walls,
    /// crates, Chapter 1 slimes, a Minotaur, the Slime King, the Contract Demon and a healing fountain.
    /// Drop this on an empty GameObject (or use the menu Wordbound > Create Prototype Scene) and press Play.
    /// </summary>
    public class PrototypeBootstrap : MonoBehaviour
    {
        [Tooltip("Give the player one of every vocabulary item to try them out.")]
        public bool starterItems = true;
        public bool spawnPet = true;

        static readonly Color Floor = new Color(0.36f, 0.28f, 0.5f);
        static readonly Color Wall = new Color(0.45f, 0.33f, 0.62f);
        static readonly Color Wood = new Color(0.62f, 0.42f, 0.22f);

        struct EnemySpec
        {
            public string name;
            public Color color;
            public float scale, hp, speed, damage;
            public Element element;
            public string[] words;
            public float xp;
            public bool ranged, boss;
        }

        void Awake()
        {
            VocabularyService.Engine.History.Clear();
            BuildRoom();
            var player = WordboundRig.BuildPlayer(new Vector3(0f, 1f, -12f), starterItems, spawnPet);
            WordboundRig.BuildCamera(player.transform);
            WordboundRig.BuildLight();
            BuildProps();
            BuildEnemies();
            BuildNpcs();

            var hud = new GameObject("HUD").AddComponent<WordboundHud>();
            hud.player = player;
            MessageFeed.Post("Welcome to Wordbound! Press ENTER, type a word like \"blaze\", then ENTER again.", MessageFeed.Learn, 12f);
        }

        // ---- Room --------------------------------------------------------------------------------
        void BuildRoom()
        {
            var root = new GameObject("Room").transform;
            Prim.Make(PrimitiveType.Cube, "Floor", new Vector3(0f, -0.5f, 0f), new Vector3(40f, 1f, 40f), Floor, root);

            // Outer walls
            Prim.Make(PrimitiveType.Cube, "Wall N", new Vector3(0f, 1.5f, 20f), new Vector3(40f, 3f, 1f), Wall, root);
            Prim.Make(PrimitiveType.Cube, "Wall S", new Vector3(0f, 1.5f, -20f), new Vector3(40f, 3f, 1f), Wall, root);
            Prim.Make(PrimitiveType.Cube, "Wall E", new Vector3(20f, 1.5f, 0f), new Vector3(1f, 3f, 40f), Wall, root);
            Prim.Make(PrimitiveType.Cube, "Wall W", new Vector3(-20f, 1.5f, 0f), new Vector3(1f, 3f, 40f), Wall, root);

            // Cover walls (hide & dodge)
            var cover = new[]
            {
                new Vector3(-6f, 0.75f, -4f), new Vector3(6f, 0.75f, -4f), new Vector3(0f, 0.75f, 2f),
                new Vector3(-10f, 0.75f, 6f), new Vector3(10f, 0.75f, 6f), new Vector3(-3f, 0.75f, 10f), new Vector3(3f, 0.75f, 10f),
            };
            foreach (var c in cover)
                Prim.Make(PrimitiveType.Cube, "Cover Wall", c, new Vector3(3f, 1.5f, 1f), Wall * 1.1f, root);
        }

        // ---- Crates ------------------------------------------------------------------------------
        void BuildProps()
        {
            var root = new GameObject("Crates").transform;
            var spots = new[]
            {
                new Vector3(-4f, 0.5f, -9f), new Vector3(4f, 0.5f, -9f), new Vector3(-14f, 0.5f, -2f),
                new Vector3(14f, 0.5f, -2f), new Vector3(-8f, 0.5f, 12f), new Vector3(8f, 0.5f, 12f),
            };
            foreach (var s in spots) MakeCrate(root, "Wood Crate", s, Wood, 12f, 4f, false);
            MakeCrate(root, "XP Box", new Vector3(0f, 0.5f, -6f), new Color(1f, 0.85f, 0.3f), 20f, 25f, false);
            MakeCrate(root, "Word Chest", new Vector3(16f, 0.5f, 16f), new Color(1f, 0.75f, 0.2f), 25f, 10f, true);
        }

        static void MakeCrate(Transform root, string name, Vector3 at, Color color, float hp, float xp, bool chest)
        {
            var c = Prim.Make(PrimitiveType.Cube, name, at, Vector3.one, color, root);
            var h = c.AddComponent<Health>();
            h.team = Team.Neutral;
            h.SetMaxHealth(hp, refill: true);
            var b = c.AddComponent<Breakable>();
            b.xpReward = xp;
            b.guaranteedItem = chest;
        }

        // ---- Enemies (Chapter 1 slimes + a Beastfolk preview) -----------------------------------
        void BuildEnemies()
        {
            var specs = new[]
            {
                new EnemySpec { name = "Slime", color = new Color(0.45f, 0.9f, 0.35f), scale = 1f, hp = 30f, speed = 2.6f, damage = 8f,
                    element = Element.Nature, words = new[] { "crush", "weaken" }, xp = 8f },
                new EnemySpec { name = "Fire Slime", color = new Color(1f, 0.5f, 0.15f), scale = 1f, hp = 30f, speed = 2.8f, damage = 9f,
                    element = Element.Fire, words = new[] { "ignite" }, xp = 10f },
                new EnemySpec { name = "Ice Slime", color = new Color(0.55f, 0.85f, 1f), scale = 1f, hp = 32f, speed = 2.3f, damage = 9f,
                    element = Element.Ice, words = new[] { "freeze" }, xp = 10f, ranged = true },
                new EnemySpec { name = "Poison Slime", color = new Color(0.65f, 0.35f, 0.9f), scale = 1f, hp = 30f, speed = 2.6f, damage = 9f,
                    element = Element.Nature, words = new[] { "poison", "drain" }, xp = 10f },
                new EnemySpec { name = "Minotaur", color = new Color(0.55f, 0.33f, 0.2f), scale = 1.5f, hp = 90f, speed = 2.2f, damage = 18f,
                    element = Element.Earth, words = new[] { "shatter", "crush" }, xp = 30f },
                new EnemySpec { name = "Slime King", color = new Color(0.3f, 0.65f, 1f), scale = 2.6f, hp = 260f, speed = 1.7f, damage = 22f,
                    element = Element.Water, words = new[] { "crush", "drain", "darken", "wither" }, xp = 120f, boss = true },
            };
            var positions = new[]
            {
                new Vector3(-8f, 1f, 0f), new Vector3(8f, 1f, 0f), new Vector3(-12f, 1f, 9f),
                new Vector3(12f, 1f, 9f), new Vector3(0f, 1.5f, 7f), new Vector3(0f, 2f, 16f),
            };

            var root = new GameObject("Enemies").transform;
            for (int i = 0; i < specs.Length; i++) SpawnEnemy(root, specs[i], positions[i]);
        }

        static void SpawnEnemy(Transform root, EnemySpec s, Vector3 at)
        {
            var go = Prim.Make(PrimitiveType.Sphere, s.name, at, Vector3.one * s.scale, s.color, root);
            Destroy(go.GetComponent<Collider>());
            if (s.boss)
            {
                var crown = Prim.Make(PrimitiveType.Cylinder, "Crown", at, new Vector3(0.5f, 0.15f, 0.5f),
                    new Color(1f, 0.85f, 0.2f), go.transform, keepCollider: false);
                crown.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            }
            var cc = go.AddComponent<CharacterController>();
            cc.radius = 0.5f;
            cc.height = 1f;

            var h = go.AddComponent<Health>();
            h.team = Team.Enemy;
            h.element = s.element;
            h.SetMaxHealth(s.hp, refill: true);
            go.AddComponent<StatusEffects>();

            var brain = go.AddComponent<EnemyBrain>();
            brain.displayName = s.name;
            brain.isBoss = s.boss;
            brain.moveSpeed = s.speed;
            brain.attackDamage = s.damage;
            brain.attackWords = s.words;
            brain.xpReward = s.xp;
            brain.ranged = s.ranged;
            brain.attackRange = s.ranged ? 9f : 1.6f + s.scale * 0.6f;
            brain.windupSeconds = s.boss ? 2.2f : 1.7f;
            brain.itemDropChance = s.boss ? 1f : 0.2f;
        }

        // ---- NPCs --------------------------------------------------------------------------------
        void BuildNpcs()
        {
            var demon = Prim.Make(PrimitiveType.Capsule, "Contract Demon", new Vector3(-16f, 1f, -15f), Vector3.one * 1.1f,
                new Color(0.55f, 0.25f, 0.8f));
            for (int side = -1; side <= 1; side += 2)
            {
                var horn = Prim.Make(PrimitiveType.Cube, "Horn", demon.transform.position, new Vector3(0.15f, 0.45f, 0.15f),
                    new Color(1f, 0.85f, 0.5f), demon.transform, keepCollider: false);
                horn.transform.localPosition = new Vector3(0.3f * side, 1.05f, 0f);
            }
            demon.AddComponent<ContractDemon>();

            var fountain = Prim.Make(PrimitiveType.Cylinder, "Healing Fountain", new Vector3(16f, 0.4f, -15f),
                new Vector3(2.5f, 0.4f, 2.5f), new Color(0.5f, 0.85f, 1f));
            fountain.AddComponent<HealingFountain>();
        }
    }
}
