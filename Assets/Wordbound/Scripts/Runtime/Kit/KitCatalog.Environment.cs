using UnityEngine;

namespace Wordbound.Kit
{
    // Floors, walls, pillars, doors, lights and decoration. All themed: colours come from the room theme.
    public static partial class KitCatalog
    {
        // ---- Floors ----------------------------------------------------------------------------
        static void AddFloors()
        {
            Add("floor_tile", "Floor Tile", KitCategory.Floors, b => FloorTiles(b, false),
                "2x2 m checker stone tile. Top surface at Y = 0.");

            Add("floor_tile_cracked", "Floor Tile (Cracked)", KitCategory.Floors, b => FloorTiles(b, true),
                "Floor tile with one broken quarter, to break up big rooms.");

            Add("floor_planks", "Wooden Floor", KitCategory.Floors, b =>
            {
                b.Box(KitSlot.WoodDark, new Vector3(0f, -0.17f, 0f), new Vector3(1.98f, 0.16f, 1.98f));
                for (int i = 0; i < 5; i++)
                {
                    float x = -0.8f + i * 0.4f;
                    var slot = i % 2 == 0 ? KitSlot.Wood : (b.Rand(0f, 1f) < 0.5f ? KitSlot.Wood : KitSlot.WoodDark);
                    b.Box(slot, new Vector3(x, -0.06f, 0f), new Vector3(0.37f, 0.12f, 1.97f - b.Rand(0f, 0.04f)), 0.03f);
                }
            }, "Warm plank floor for the rest hub and shops.");

            Add("floor_platform", "Raised Platform", KitCategory.Floors, b =>
            {
                b.Box(KitSlot.StoneDark, new Vector3(0f, 0.4f, 0f), new Vector3(1.98f, 0.8f, 1.98f), 0.06f);
                b.Push(new Vector3(0f, 1f, 0f));
                FloorTiles(b, false);
                b.Pop();
            }, "1 m tall block with a tiled top. Stack with stairs to make levels.");

            var stairs = Add("floor_stairs", "Stairs (1 m)", KitCategory.Floors, b =>
            {
                for (int i = 0; i < 4; i++)
                {
                    float h = 0.25f * (i + 1);
                    b.Box(i % 2 == 0 ? KitSlot.Stone : KitSlot.StoneLight, new Vector3(0f, h * 0.5f, -0.75f + i * 0.5f),
                        new Vector3(1.96f, h, 0.49f), 0.04f);
                }
                b.Box(KitSlot.StoneDark, new Vector3(-0.97f, 0.5f, 0f), new Vector3(0.1f, 1.02f, 1.98f), 0.02f);
                b.Box(KitSlot.StoneDark, new Vector3(0.97f, 0.5f, 0f), new Vector3(0.1f, 1.02f, 1.98f), 0.02f);
            }, "Rises 1 m towards +Z (the arrow side). Pairs with Raised Platform.");
            stairs.collider = KitColliderShape.Custom;
            stairs.setup = (root, mesh) =>
            {
                for (int i = 0; i < 4; i++)
                {
                    var c = root.AddComponent<BoxCollider>();
                    float h = 0.25f * (i + 1);
                    c.center = new Vector3(0f, h * 0.5f, -0.75f + i * 0.5f);
                    c.size = new Vector3(2f, h, 0.5f);
                }
            };

            var pool = Add("floor_pool", "Pool (Water / Lava)", KitCategory.Floors, b =>
            {
                b.Box(KitSlot.StoneDark, new Vector3(0f, -0.45f, 0f), new Vector3(1.98f, 0.1f, 1.98f));
                b.Box(KitSlot.Liquid, new Vector3(0f, -0.3f, 0f), new Vector3(1.9f, 0.08f, 1.9f), 0.02f);
                // rim stones
                for (int i = 0; i < 4; i++)
                {
                    b.Push(Vector3.zero, i * 90f);
                    b.Box(i % 2 == 0 ? KitSlot.StoneLight : KitSlot.Stone, new Vector3(0f, -0.18f, 0.92f), new Vector3(1.98f, 0.36f, 0.14f), 0.03f);
                    b.Pop();
                }
            }, "Sunken liquid tile. Water in most themes, glowing lava in Lava Canyon, blood-red pool in the Demon Fortress.");
            pool.collider = KitColliderShape.Custom;
            pool.setup = (root, mesh) =>
            {
                var c = root.AddComponent<BoxCollider>();
                c.center = new Vector3(0f, -0.4f, 0f);
                c.size = new Vector3(2f, 0.2f, 2f);
            };
        }

        static void FloorTiles(LowPolyBuilder b, bool cracked)
        {
            b.Box(KitSlot.StoneDark, new Vector3(0f, -0.2f, 0f), new Vector3(1.98f, 0.24f, 1.98f));
            int k = 0;
            for (int ix = 0; ix < 2; ix++)
            for (int iz = 0; iz < 2; iz++, k++)
            {
                var slot = (ix + iz) % 2 == 0 ? KitSlot.Floor : KitSlot.FloorAlt;
                var c = new Vector3(-0.5f + ix, -0.09f, -0.5f + iz);
                if (cracked && k == 1)
                {
                    // Broken quarter: three uneven shards, slightly sunk.
                    b.Box(slot, c + new Vector3(-0.22f, -0.04f, -0.2f), new Vector3(0.48f, 0.16f, 0.5f), 0.04f, 7f);
                    b.Box(slot, c + new Vector3(0.24f, -0.03f, -0.18f), new Vector3(0.42f, 0.17f, 0.52f), 0.04f, -5f);
                    b.Box(slot, c + new Vector3(0f, -0.05f, 0.25f), new Vector3(0.9f, 0.15f, 0.4f), 0.04f, 3f);
                    continue;
                }
                b.Box(slot, c, new Vector3(0.95f, 0.18f, 0.95f), 0.05f);
            }
        }

        // ---- Walls -----------------------------------------------------------------------------
        static void AddWalls()
        {
            Add("wall_block", "Wall Block", KitCategory.Walls, b => PinwheelBlock(b, 2f, KitGrid.WallHeight, 4, 0.4f),
                "Full 2x2 m brick block, 3 m tall. The main dungeon wall: fill a cell with it.");

            Add("wall_block_low", "Low Wall Block", KitCategory.Walls, b => PinwheelBlock(b, 2f, 1.5f, 2, 0.3f),
                "Half-height brick block (1.5 m). Ledges, balconies, ruined walls.");

            var seg = Add("wall_segment", "Thin Wall", KitCategory.Walls, b =>
                RowBondBlock(b, new Vector3(0f, 0f, -0.25f), 2f, 0.5f, KitGrid.WallHeight, 4, 0.4f, 1f),
                "2 m wide, 0.5 m thick wall that sits on a cell edge. Its front face is the edge line.");
            seg.snap = KitSnap.Edge;

            var post = Add("wall_post", "Wall Corner Post", KitCategory.Walls, b =>
            {
                b.Box(KitSlot.StoneDark, new Vector3(0f, 0.15f, 0f), new Vector3(0.75f, 0.3f, 0.75f), 0.05f);
                b.Box(KitSlot.Stone, new Vector3(0f, 1.6f, 0f), new Vector3(0.6f, 2.8f, 0.6f), 0.06f);
                b.Box(KitSlot.StoneLight, new Vector3(0f, 3.1f, 0f), new Vector3(0.75f, 0.3f, 0.75f), 0.06f);
            }, "Square post for the corners where thin walls meet.");
            post.snap = KitSnap.Half;

            var cover = Add("cover_wall", "Cover Wall", KitCategory.Walls, b =>
                RowBondBlock(b, Vector3.zero, 2f, 1f, 1.3f, 2, 0.3f, 1f),
                "Low 2 m brick wall to hide behind (Hide & Dodge). Enemy projectiles stop on it.");
            cover.snap = KitSnap.Half;

            var coverBlock = Add("cover_block", "Cover Block", KitCategory.Walls, b =>
                RowBondBlock(b, Vector3.zero, 1f, 1f, 1.3f, 2, 0.3f, 1f),
                "1x1 m chunk of cover. Mix with Cover Walls for broken lines.");
            coverBlock.snap = KitSnap.Half;

            Add("wall_doorway", "Doorway Arch", KitCategory.Walls, b =>
            {
                // Two side columns and a lintel; the opening runs along Z (walk through it front to back).
                for (int s = -1; s <= 1; s += 2)
                {
                    b.Push(new Vector3(s * 0.83f, 0f, 0f));
                    RowBondBlock(b, Vector3.zero, 0.34f, 2f, KitGrid.WallHeight - 0.4f, 4, 0f, 0.34f);
                    b.Pop();
                }
                b.Box(KitSlot.Stone, new Vector3(0f, 2.4f, 0f), new Vector3(1.4f, 0.4f, 1.96f), 0.05f);
                // arch stones
                for (int i = -2; i <= 2; i++)
                {
                    float y = 2.1f + (2 - Mathf.Abs(i)) * 0.06f;
                    b.Box(i == 0 ? KitSlot.Metal : KitSlot.StoneLight, new Vector3(i * 0.27f, y, 0f), new Vector3(0.25f, 0.24f, 2.02f), 0.04f);
                }
                b.Box(KitSlot.StoneLight, new Vector3(0f, 2.8f, 0f), new Vector3(2f, 0.4f, 2f), 0.07f);
            }, "Wall block with a walk-through opening (1.4 m wide). Put a Door in it, or leave it open.");

            var door = Add("door", "Wooden Door", KitCategory.Walls, b =>
            {
                // Built with the hinge at X = 0; setup moves it so it fits the doorway.
                for (int i = 0; i < 3; i++)
                    b.Box(i == 1 ? KitSlot.WoodDark : KitSlot.Wood, new Vector3(0.23f + i * 0.44f, 1.05f, 0f), new Vector3(0.43f, 2.08f, 0.12f), 0.03f);
                for (int i = 0; i < 2; i++)
                    b.Box(KitSlot.Metal, new Vector3(0.66f, 0.45f + i * 1.2f, 0f), new Vector3(1.36f, 0.12f, 0.16f), 0.02f);
                b.Ring(KitSlot.Metal, new Vector3(1.12f, 1.0f, 0.1f), 0.05f, 0.1f, 0.03f, 8);
                b.Blob(KitSlot.Accent, new Vector3(0.66f, 1.62f, 0.09f), new Vector3(0.12f, 0.12f, 0.05f), 6, 3);
            }, "Swings open when the wizard walks up to it. Place it in a Doorway Arch.");
            door.collider = KitColliderShape.Custom;
            door.isStatic = false;
            door.setup = (root, mesh) =>
            {
                var hinge = new GameObject("Hinge");
                hinge.transform.SetParent(root.transform, false);
                hinge.transform.localPosition = new Vector3(-0.66f, 0f, 0f);
                mesh.transform.SetParent(hinge.transform, false);
                mesh.transform.localPosition = Vector3.zero;
                var col = mesh.AddComponent<BoxCollider>();
                col.center = new Vector3(0.66f, 1.05f, 0f);
                col.size = new Vector3(1.32f, 2.1f, 0.16f);
                root.AddComponent<KitDoor>().hinge = hinge.transform;
            };
        }

        // ---- Structure -------------------------------------------------------------------------
        static void AddStructure()
        {
            var pillar = Add("pillar", "Pillar", KitCategory.Structure, b => Pillar(b, 2.3f, false),
                "Round stone column, 3 m tall, for big halls.");
            pillar.snap = KitSnap.Half;

            var broken = Add("pillar_broken", "Broken Pillar", KitCategory.Structure, b => Pillar(b, 1.1f, true),
                "Snapped column with rubble. Great in the Ruin Temple.");
            broken.snap = KitSnap.Half;

            var rubble = Add("rubble", "Rubble", KitCategory.Structure, b =>
            {
                for (int i = 0; i < 5; i++)
                {
                    float r = b.Rand(0.15f, 0.35f);
                    b.Rock(i % 2 == 0 ? KitSlot.Stone : KitSlot.StoneDark,
                        new Vector3(b.Rand(-0.6f, 0.6f), r * 0.6f, b.Rand(-0.6f, 0.6f)), new Vector3(r, r * 0.8f, r));
                }
            }, "Scattered stones. Walkable decoration.");
            rubble.snap = KitSnap.Free;
            rubble.collider = KitColliderShape.None;
        }

        static void Pillar(LowPolyBuilder b, float shaft, bool brokenTop)
        {
            b.Box(KitSlot.StoneDark, new Vector3(0f, 0.15f, 0f), new Vector3(1.0f, 0.3f, 1.0f), 0.06f);
            b.Prism(KitSlot.StoneLight, new Vector3(0f, 0.3f, 0f), 0.45f, 0.4f, 0.15f, 8, 22.5f);
            b.Prism(KitSlot.Stone, new Vector3(0f, 0.45f, 0f), 0.34f, 0.32f, shaft, 8, 22.5f, false, !brokenTop);
            if (brokenTop)
            {
                b.Push(new Vector3(0f, 0.45f + shaft, 0f), 0f, 12f, 8f);
                b.Prism(KitSlot.Stone, new Vector3(0f, -0.1f, 0f), 0.32f, 0.2f, 0.35f, 8, 22.5f);
                b.Pop();
                b.Rock(KitSlot.Stone, new Vector3(0.6f, 0.15f, 0.3f), new Vector3(0.28f, 0.2f, 0.25f));
                b.Rock(KitSlot.StoneDark, new Vector3(-0.45f, 0.12f, 0.55f), new Vector3(0.2f, 0.16f, 0.2f));
                return;
            }
            b.Prism(KitSlot.StoneLight, new Vector3(0f, 0.45f + shaft, 0f), 0.36f, 0.48f, 0.15f, 8, 22.5f);
            b.Box(KitSlot.StoneLight, new Vector3(0f, 0.6f + shaft + 0.12f, 0f), new Vector3(1.0f, 0.24f, 1.0f), 0.06f);
        }

        // ---- Lights ----------------------------------------------------------------------------
        static void AddLights()
        {
            var torch = Add("torch_wall", "Wall Torch", KitCategory.Lights, b =>
            {
                b.Box(KitSlot.Metal, new Vector3(0f, 1.9f, 0.04f), new Vector3(0.24f, 0.36f, 0.08f), 0.02f);
                b.Box(KitSlot.Metal, new Vector3(0f, 1.82f, 0.18f), new Vector3(0.08f, 0.08f, 0.26f));
                b.Push(new Vector3(0f, 1.7f, 0.32f), 0f, 18f);
                b.Prism(KitSlot.WoodDark, Vector3.zero, 0.05f, 0.07f, 0.5f, 6);
                b.Prism(KitSlot.Metal, new Vector3(0f, 0.42f, 0f), 0.09f, 0.15f, 0.14f, 6);
                Flame(b, new Vector3(0f, 0.52f, 0f), 0.36f);
                b.Pop();
            }, "Hangs on a wall face (its back is the wall). Snap it to a wall edge; it lights the room.");
            torch.snap = KitSnap.Edge;
            torch.collider = KitColliderShape.None;
            torch.setup = (root, mesh) => AddLight(root, new Vector3(0f, 2.45f, 0.7f), KitSlot.Glow, 7f, 1.6f);

            var brazier = Add("brazier", "Brazier", KitCategory.Lights, b =>
            {
                for (int i = 0; i < 3; i++)
                {
                    b.Push(Vector3.zero, i * 120f);
                    b.Box(KitSlot.Metal, new Vector3(0f, 0.4f, 0.22f), new Vector3(0.07f, 0.85f, 0.07f), 0f, 0f, -12f);
                    b.Pop();
                }
                b.Prism(KitSlot.Metal, new Vector3(0f, 0.75f, 0f), 0.22f, 0.42f, 0.28f, 8);
                b.Rock(KitSlot.StoneDark, new Vector3(0f, 1.02f, 0f), new Vector3(0.3f, 0.08f, 0.3f), 0.1f);
                Flame(b, new Vector3(0f, 1.02f, 0f), 0.6f);
            }, "Standing fire bowl for open floors.");
            brazier.snap = KitSnap.Half;
            brazier.setup = (root, mesh) => AddLight(root, new Vector3(0f, 1.8f, 0f), KitSlot.Glow, 8f, 1.8f);

            var candles = Add("candles", "Candles", KitCategory.Lights, b =>
            {
                float[] h = { 0.35f, 0.25f, 0.18f };
                var p = new[] { new Vector3(0f, 0f, 0f), new Vector3(0.14f, 0f, 0.1f), new Vector3(-0.12f, 0f, 0.12f) };
                for (int i = 0; i < 3; i++)
                {
                    b.Prism(KitSlot.Horn, p[i], 0.06f, 0.06f, h[i], 6);
                    Flame(b, p[i] + Vector3.up * h[i], 0.1f);
                }
            }, "Little candle cluster for desks, shelves and altars.");
            candles.snap = KitSnap.Free;
            candles.collider = KitColliderShape.None;
            candles.setup = (root, mesh) => AddLight(root, new Vector3(0f, 0.6f, 0f), KitSlot.Glow, 3f, 1f);

            var crystal = Add("glow_crystal", "Glow Crystal", KitCategory.Lights, b =>
            {
                Crystal(b, Vector3.zero, 0.22f, 1.1f, 0f, 0f);
                Crystal(b, new Vector3(0.28f, 0f, 0.1f), 0.14f, 0.6f, -25f, 30f);
                Crystal(b, new Vector3(-0.25f, 0f, 0.12f), 0.15f, 0.75f, 20f, -40f);
                Crystal(b, new Vector3(0.05f, 0f, -0.25f), 0.12f, 0.5f, 15f, 100f);
                b.Rock(KitSlot.StoneDark, new Vector3(0f, 0.05f, 0f), new Vector3(0.45f, 0.15f, 0.4f));
            }, "Letter crystal cluster. Soft coloured light, for caves and magic rooms.");
            crystal.snap = KitSnap.Half;
            crystal.setup = (root, mesh) => AddLight(root, new Vector3(0f, 1f, 0f), KitSlot.Accent, 5f, 1.2f, false);
        }

        internal static void Crystal(LowPolyBuilder b, Vector3 basePos, float radius, float height, float tilt, float yaw)
        {
            b.Push(basePos, yaw, 0f, tilt);
            b.Prism(KitSlot.Accent, Vector3.zero, radius * 0.8f, radius, height * 0.7f, 6, 0f, true, false);
            b.Prism(KitSlot.Accent, new Vector3(0f, height * 0.7f, 0f), radius, 0f, height * 0.3f, 6);
            b.Pop();
        }

        // ---- Decor -----------------------------------------------------------------------------
        static void AddDecor()
        {
            var banner = Add("banner", "Banner", KitCategory.Decor, b =>
            {
                b.PrismX(KitSlot.Metal, new Vector3(0f, 2.7f, 0.12f), 0.04f, 1.1f, 6);
                for (int s = -1; s <= 1; s += 2)
                {
                    b.Blob(KitSlot.Metal, new Vector3(s * 0.57f, 2.7f, 0.12f), Vector3.one * 0.06f, 6, 3);
                    // half of the banner cloth (two convex halves make the V-cut tail)
                    float x0 = 0f, x1 = s * 0.45f;
                    const float z0 = 0.08f, z1 = 0.13f;
                    b.Hexahedron(KitSlot.Cloth,
                        new Vector3(x0, 2.65f, z0), new Vector3(x1, 2.65f, z0), new Vector3(x1, 1.15f, z0), new Vector3(x0, 1.38f, z0),
                        new Vector3(x0, 2.65f, z1), new Vector3(x1, 2.65f, z1), new Vector3(x1, 1.15f, z1), new Vector3(x0, 1.38f, z1));
                    b.Box(KitSlot.ClothTrim, new Vector3(s * 0.42f, 1.92f, 0.11f), new Vector3(0.06f, 1.4f, 0.07f));
                }
                b.Box(KitSlot.ClothTrim, new Vector3(0f, 2.55f, 0.11f), new Vector3(0.9f, 0.1f, 0.07f));
                // emblem: open-book diamond
                b.Box(KitSlot.ClothTrim, new Vector3(0f, 2.02f, 0.14f), new Vector3(0.34f, 0.34f, 0.04f), 0.02f, 0f, 0f, 45f);
                b.Box(KitSlot.Accent, new Vector3(0f, 2.02f, 0.16f), new Vector3(0.18f, 0.18f, 0.04f), 0.01f, 0f, 0f, 45f);
            }, "Hanging cloth banner with a book-gem emblem. Mount it on a wall face like a torch.");
            banner.snap = KitSnap.Edge;
            banner.collider = KitColliderShape.None;

            var plant = Add("plant_potted", "Potted Plant", KitCategory.Decor, b =>
            {
                b.Prism(KitSlot.Pot, Vector3.zero, 0.26f, 0.34f, 0.45f, 8);
                b.Ring(KitSlot.Pot, new Vector3(0f, 0.42f, 0f), 0.28f, 0.38f, 0.1f, 8);
                b.Prism(KitSlot.WoodDark, new Vector3(0f, 0.4f, 0f), 0.3f, 0.3f, 0.06f, 8);
                for (int i = 0; i < 7; i++)
                {
                    float yaw = i * 360f / 7f + b.Rand(-10f, 10f);
                    float len = b.Rand(0.55f, 0.8f);
                    b.Push(new Vector3(0f, 0.45f, 0f), yaw, -b.Rand(35f, 60f));
                    var slot = i % 2 == 0 ? KitSlot.Leaf : KitSlot.LeafDark;
                    b.DoubleFace(slot, new Vector3(0f, 0f, 0f), new Vector3(0.12f, 0f, len * 0.45f), new Vector3(0f, 0f, len), new Vector3(-0.12f, 0f, len * 0.45f));
                    b.Pop();
                }
                b.Blob(KitSlot.Leaf, new Vector3(0f, 0.65f, 0f), new Vector3(0.2f, 0.25f, 0.2f), 6, 4);
            }, "Leafy pot for corners and hubs.");
            plant.snap = KitSnap.Half;

            var barrel = Add("barrel", "Barrel", KitCategory.Decor, b =>
            {
                b.Prism(KitSlot.Wood, Vector3.zero, 0.32f, 0.38f, 0.45f, 10, 0f, true, false);
                b.Prism(KitSlot.Wood, new Vector3(0f, 0.45f, 0f), 0.38f, 0.32f, 0.45f, 10, 0f, false, true);
                foreach (float y in new[] { 0.12f, 0.45f, 0.78f })
                    b.Ring(KitSlot.Metal, new Vector3(0f, y - 0.04f, 0f), y == 0.45f ? 0.37f : 0.33f, y == 0.45f ? 0.41f : 0.37f, 0.08f, 10);
                b.Prism(KitSlot.WoodDark, new Vector3(0f, 0.9f, 0f), 0.3f, 0.3f, 0.02f, 10);
            }, "Sturdy barrel. Not breakable (use crates for that).");
            barrel.snap = KitSnap.Half;

            var rug = Add("rug", "Rug", KitCategory.Decor, b =>
            {
                b.Box(KitSlot.ClothTrim, new Vector3(0f, 0.015f, 0f), new Vector3(1.9f, 0.03f, 1.9f));
                b.Box(KitSlot.Cloth, new Vector3(0f, 0.025f, 0f), new Vector3(1.6f, 0.03f, 1.6f));
                b.Box(KitSlot.ClothTrim, new Vector3(0f, 0.03f, 0f), new Vector3(0.6f, 0.03f, 0.6f), 0f, 45f);
            }, "Square rug that tiles: put several side by side for a carpet.");
            rug.collider = KitColliderShape.None;

            var rugRound = Add("rug_round", "Round Rug", KitCategory.Decor, b =>
            {
                b.Prism(KitSlot.ClothTrim, Vector3.zero, 0.95f, 0.95f, 0.03f, 16);
                b.Prism(KitSlot.Cloth, Vector3.zero, 0.8f, 0.8f, 0.04f, 16);
                b.Prism(KitSlot.ClothTrim, Vector3.zero, 0.3f, 0.3f, 0.05f, 8);
            }, "Round rug for under the fountain or the pet bed.");
            rugRound.collider = KitColliderShape.None;
            rugRound.snap = KitSnap.Half;
        }

        // ---- Theme decor (designed for one theme, but recolours with any) ------------------------
        static void AddThemeDecor()
        {
            var mush = Add("mushrooms", "Mushroom Cluster", KitCategory.ThemeDecor, b =>
            {
                Mushroom(b, Vector3.zero, 0.5f);
                Mushroom(b, new Vector3(0.3f, 0f, 0.2f), 0.32f);
                Mushroom(b, new Vector3(-0.25f, 0f, 0.25f), 0.25f);
            }, "Spotted mushrooms for the Grass Cave.");
            Theme(mush, KitTheme.GrassCave, KitSnap.Half, KitColliderShape.None);

            var grass = Add("grass_tuft", "Grass Tuft", KitCategory.ThemeDecor, b =>
            {
                for (int i = 0; i < 9; i++)
                {
                    var p = new Vector3(b.Rand(-0.3f, 0.3f), 0f, b.Rand(-0.3f, 0.3f));
                    float h = b.Rand(0.25f, 0.5f);
                    b.Push(p, b.Rand(0f, 360f), b.Rand(-15f, 15f));
                    b.DoubleFace(i % 2 == 0 ? KitSlot.Leaf : KitSlot.LeafDark, new Vector3(-0.06f, 0f, 0f), new Vector3(0.06f, 0f, 0f), new Vector3(0f, h, 0f));
                    b.Pop();
                }
            }, "Blades of grass to scatter on floors.");
            Theme(grass, KitTheme.GrassCave, KitSnap.Free, KitColliderShape.None);

            var urn = Add("urn", "Temple Urn", KitCategory.ThemeDecor, b =>
            {
                b.Prism(KitSlot.Pot, Vector3.zero, 0.18f, 0.32f, 0.35f, 8, 0f, true, false);
                b.Prism(KitSlot.Pot, new Vector3(0f, 0.35f, 0f), 0.32f, 0.14f, 0.3f, 8, 0f, false, false);
                b.Prism(KitSlot.Pot, new Vector3(0f, 0.65f, 0f), 0.14f, 0.2f, 0.12f, 8);
                b.Ring(KitSlot.Metal, new Vector3(0f, 0.3f, 0f), 0.3f, 0.34f, 0.07f, 8);
            }, "Clay urn for the Ruin Temple.");
            Theme(urn, KitTheme.RuinTemple, KitSnap.Half, KitColliderShape.Box);

            var spire = Add("rock_spire", "Lava Rock Spire", KitCategory.ThemeDecor, b =>
            {
                b.Push(Vector3.zero, 10f, 0f, 6f);
                b.Prism(KitSlot.StoneDark, Vector3.zero, 0.55f, 0.08f, 1.8f, 5);
                b.Pop();
                b.Prism(KitSlot.Stone, new Vector3(0.45f, 0f, 0.2f), 0.3f, 0.05f, 0.9f, 5, 30f);
                for (int i = 0; i < 4; i++)
                    b.Box(KitSlot.Glow, new Vector3(b.Rand(-0.25f, 0.25f), 0.25f + i * 0.3f, 0.32f - i * 0.05f), new Vector3(0.06f, 0.25f, 0.04f), 0f, 0f, 0f, b.Rand(-30f, 30f));
            }, "Jagged rock with glowing cracks for the Lava Canyon.");
            Theme(spire, KitTheme.LavaCanyon, KitSnap.Half, KitColliderShape.Box);

            var coral = Add("coral", "Coral", KitCategory.ThemeDecor, b =>
            {
                for (int i = 0; i < 6; i++)
                {
                    float yaw = i * 60f + b.Rand(-15f, 15f);
                    float tilt = i == 0 ? 0f : b.Rand(20f, 40f);
                    float h = b.Rand(0.45f, 0.85f);
                    b.Push(Vector3.zero, yaw, tilt);
                    b.Prism(KitSlot.Accent, Vector3.zero, 0.08f, 0.05f, h, 6);
                    b.Blob(KitSlot.Accent, new Vector3(0f, h, 0f), Vector3.one * 0.09f, 6, 3);
                    b.Pop();
                }
                b.Rock(KitSlot.StoneLight, new Vector3(0f, 0.05f, 0f), new Vector3(0.35f, 0.12f, 0.35f));
            }, "Branching coral for the Sunken Temple.");
            Theme(coral, KitTheme.SunkenTemple, KitSnap.Half, KitColliderShape.None);

            var seaweed = Add("seaweed", "Seaweed", KitCategory.ThemeDecor, b =>
            {
                for (int i = 0; i < 4; i++)
                {
                    var p = new Vector3(b.Rand(-0.25f, 0.25f), 0f, b.Rand(-0.25f, 0.25f));
                    float sway = b.Rand(-0.15f, 0.15f);
                    b.Push(p, b.Rand(0f, 180f));
                    var slot = i % 2 == 0 ? KitSlot.Leaf : KitSlot.LeafDark;
                    b.DoubleFace(slot, new Vector3(-0.08f, 0f, 0f), new Vector3(0.08f, 0f, 0f), new Vector3(0.08f + sway, 0.6f, 0f), new Vector3(-0.06f + sway, 0.6f, 0f));
                    b.DoubleFace(slot, new Vector3(-0.06f + sway, 0.6f, 0f), new Vector3(0.08f + sway, 0.6f, 0f), new Vector3(-sway, 1.2f, 0f));
                    b.Pop();
                }
            }, "Tall swaying weed strands.");
            Theme(seaweed, KitTheme.SunkenTemple, KitSnap.Free, KitColliderShape.None);

            var rune = Add("rune_circle", "Rune Circle", KitCategory.ThemeDecor, b =>
            {
                b.Ring(KitSlot.Glow, new Vector3(0f, 0.01f, 0f), 0.85f, 0.95f, 0.02f, 24);
                b.Ring(KitSlot.Glow, new Vector3(0f, 0.01f, 0f), 0.55f, 0.6f, 0.02f, 24);
                for (int i = 0; i < 5; i++)
                {
                    // five-pointed star made of thin bars
                    float a0 = (90f + i * 144f) * Mathf.Deg2Rad;
                    float a1 = (90f + (i + 1) * 144f) * Mathf.Deg2Rad;
                    var p0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * 0.55f;
                    var p1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * 0.55f;
                    var mid = (p0 + p1) * 0.5f + Vector3.up * 0.02f;
                    float yaw = -Mathf.Atan2(p1.z - p0.z, p1.x - p0.x) * Mathf.Rad2Deg;
                    b.Box(KitSlot.Glow, mid, new Vector3(Vector3.Distance(p0, p1), 0.02f, 0.04f), 0f, yaw);
                }
                for (int i = 0; i < 8; i++)
                {
                    float a = i * 45f * Mathf.Deg2Rad;
                    b.Box(KitSlot.Glow, new Vector3(Mathf.Cos(a) * 0.72f, 0.02f, Mathf.Sin(a) * 0.72f), new Vector3(0.09f, 0.02f, 0.09f), 0f, i * 45f + 45f);
                }
            }, "Glowing summoning circle for the Demon Fortress (and boss arenas).");
            Theme(rune, KitTheme.DemonFortress, KitSnap.Cell, KitColliderShape.None);
            rune.setup = (root, mesh) => AddLight(root, new Vector3(0f, 0.6f, 0f), KitSlot.Glow, 4f, 1.2f);
        }

        static void Theme(KitPieceDef d, KitTheme home, KitSnap snap, KitColliderShape collider)
        {
            d.homeTheme = home;
            d.snap = snap;
            d.collider = collider;
        }

        static void Mushroom(LowPolyBuilder b, Vector3 p, float h)
        {
            b.Prism(KitSlot.Horn, p, h * 0.16f, h * 0.12f, h * 0.7f, 6);
            b.Blob(KitSlot.Accent, p + new Vector3(0f, h * 0.75f, 0f), new Vector3(h * 0.45f, h * 0.28f, h * 0.45f), 8, 4, 0f, 0.6f);
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 30f) * Mathf.Deg2Rad;
                b.Blob(KitSlot.Eye, p + new Vector3(Mathf.Cos(a) * h * 0.25f, h * 0.92f, Mathf.Sin(a) * h * 0.25f), Vector3.one * h * 0.06f, 5, 3);
            }
        }

        // ---- Markers ---------------------------------------------------------------------------
        static void AddMarkers()
        {
            var start = Add("player_start", "Player Start", KitCategory.Markers, b =>
            {
                b.Ring(KitSlot.Gold, Vector3.zero, 0.55f, 0.7f, 0.04f, 16);
                b.Hexahedron(KitSlot.Gold,
                    new Vector3(-0.15f, 0f, -0.3f), new Vector3(0.15f, 0f, -0.3f), new Vector3(0.15f, 0f, 0.15f), new Vector3(-0.15f, 0f, 0.15f),
                    new Vector3(-0.15f, 0.05f, -0.3f), new Vector3(0.15f, 0.05f, -0.3f), new Vector3(0.15f, 0.05f, 0.15f), new Vector3(-0.15f, 0.05f, 0.15f));
                b.Face(KitSlot.Gold, new Vector3(0f, 0.025f, 0.3f), new Vector3(-0.35f, 0.05f, 0.15f), new Vector3(0.35f, 0.05f, 0.15f), new Vector3(0f, 0.05f, 0.5f));
            }, "Where the wizard appears when you press Play (needs a Kit Scene object, the sample scenes have one).");
            start.themed = false;
            start.palette = KitThemes.Palette(KitTheme.PurpleKeep);
            start.snap = KitSnap.Cell;
            start.collider = KitColliderShape.None;
            start.isStatic = false;
            start.setup = (root, mesh) => root.AddComponent<KitPlayerStart>();
        }
    }
}
