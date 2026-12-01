using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>
    /// The six looks of the scene kit. Purple Keep is the stone dungeon + rest hub from the concept board;
    /// the other five are the chapter dungeons from the Dungeon Theme Gallery.
    /// </summary>
    public enum KitTheme
    {
        PurpleKeep = 0,     // Rest hub / default purple stone dungeon
        GrassCave = 1,      // Slime Dungeon (Chapter 1)
        RuinTemple = 2,     // Beastfolk Dungeon (Chapter 2)
        LavaCanyon = 3,     // Dragon Highlands (Chapter 3)
        SunkenTemple = 4,   // Sunken Ruins (Chapter 4)
        DemonFortress = 5,  // Infernal Realm (Chapter 5)
    }

    /// <summary>
    /// Paint slots. Every kit mesh is split into sub-meshes by slot, and each theme decides the colour
    /// of each slot. Swapping a theme just swaps materials; the meshes are shared.
    /// </summary>
    public enum KitSlot
    {
        Stone = 0,       // main wall bricks
        StoneDark = 1,   // alternate bricks, shadows, bases
        StoneLight = 2,  // wall caps, trims, pillar capitals
        Floor = 3,       // floor tile A
        FloorAlt = 4,    // floor tile B (checker) and grout
        Wood = 5,
        WoodDark = 6,
        Metal = 7,       // brackets, bands, gold trims
        Cloth = 8,       // banners, rugs, cushions
        ClothTrim = 9,   // banner borders, rug borders
        Accent = 10,     // emblems, gems, book spines
        Glow = 11,       // flames, crystals, runes (emissive)
        Leaf = 12,
        LeafDark = 13,
        Pot = 14,        // clay pots, bowls
        Liquid = 15,     // water / lava surface (emissive)
        // Creature slots (stand-ins keep their own palettes, they don't follow the room theme)
        Body = 16,
        BodyLight = 17,
        BodyDark = 18,
        Skin = 19,
        Eye = 20,
        Pupil = 21,
        Horn = 22,
        Gold = 23,
    }

    public enum KitCategory
    {
        Floors,
        Walls,
        Structure,
        Lights,
        Decor,
        Hub,
        ThemeDecor,
        Crates,
        Characters,
        Enemies,
        Markers,
    }

    /// <summary>How a piece snaps to the grid.</summary>
    public enum KitSnap
    {
        /// <summary>Centre of a 2 m cell (floor tiles, wall blocks, crates).</summary>
        Cell,
        /// <summary>Centre of a cell edge (thin wall segments, doors on edges). Yaw decides which edge axis.</summary>
        Edge,
        /// <summary>1 m half-grid (small props, plants).</summary>
        Half,
        /// <summary>No position snapping, only yaw snapping (decoration, characters).</summary>
        Free,
    }

    /// <summary>The kit grid: 2 m cells, cell (i, j) is centred on world (2i, 0, 2j). Walls are 3 m tall.</summary>
    public static class KitGrid
    {
        public const float Cell = 2f;
        public const float Half = Cell * 0.5f;
        public const float WallHeight = 3f;
        public const float LevelHeight = 3f;
        public const float VerticalStep = 0.5f;

        public static Vector3 CellToWorld(int x, int z, float y = 0f) => new Vector3(x * Cell, y, z * Cell);

        public static Vector2Int WorldToCell(Vector3 p) =>
            new Vector2Int(Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.z / Cell));

        public static float SnapYaw(float yaw) => Mathf.Repeat(Mathf.Round(yaw / 90f) * 90f, 360f);

        /// <summary>Snaps a position for the given mode. Yaw (degrees) matters for edge pieces.</summary>
        public static Vector3 Snap(Vector3 p, KitSnap mode, float yaw)
        {
            float y = Mathf.Round(p.y / VerticalStep) * VerticalStep;
            switch (mode)
            {
                case KitSnap.Cell:
                    return new Vector3(Mathf.Round(p.x / Cell) * Cell, y, Mathf.Round(p.z / Cell) * Cell);
                case KitSnap.Half:
                    return new Vector3(Mathf.Round(p.x / Half) * Half, y, Mathf.Round(p.z / Half) * Half);
                case KitSnap.Edge:
                {
                    bool alongX = Mathf.RoundToInt(SnapYaw(yaw) / 90f) % 2 == 0; // yaw 0/180: wall runs along X
                    float cx = Mathf.Round(p.x / Cell) * Cell;
                    float cz = Mathf.Round(p.z / Cell) * Cell;
                    float ex = Mathf.Floor(p.x / Cell) * Cell + Half;
                    float ez = Mathf.Floor(p.z / Cell) * Cell + Half;
                    return alongX ? new Vector3(cx, y, ez) : new Vector3(ex, y, cz);
                }
                default:
                    return p;
            }
        }
    }
}
