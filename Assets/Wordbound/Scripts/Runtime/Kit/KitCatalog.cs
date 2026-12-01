using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wordbound.Kit
{
    public enum KitColliderShape
    {
        None,
        /// <summary>Box collider fitted to the mesh bounds.</summary>
        Box,
        /// <summary>Box fitted to the bounds but only the lower <see cref="KitPieceDef.colliderHeight"/> metres (rugs, low decor).</summary>
        LowBox,
        /// <summary>The piece's setup adds its own colliders (stairs, doors, characters).</summary>
        Custom,
    }

    /// <summary>Recipe for one kit piece: how to build its mesh, how it snaps, and what gameplay it carries.</summary>
    public sealed class KitPieceDef
    {
        public string id;
        public string displayName;
        public string description;
        public KitCategory category;
        public KitSnap snap = KitSnap.Cell;

        /// <summary>Themed pieces take their colours from the room theme; others use <see cref="palette"/>.</summary>
        public bool themed = true;
        public KitPalette palette;
        /// <summary>For theme-specific decor: the theme it was designed for (shown in the palette).</summary>
        public KitTheme homeTheme = KitTheme.PurpleKeep;

        public KitColliderShape collider = KitColliderShape.Box;
        public float colliderHeight = 0.1f;
        /// <summary>Marks the prefab static for batching/lighting. Off for anything that moves or breaks.</summary>
        public bool isStatic = true;

        /// <summary>Builds the mesh in local space. +Z is the front, Y = 0 is the floor.</summary>
        public Action<LowPolyBuilder> build;
        /// <summary>Optional: adds gameplay components. Arguments are (root, child holding the mesh).</summary>
        public Action<GameObject, GameObject> setup;

        public int Seed => Animator.StringToHash(id);
    }

    /// <summary>
    /// Every piece of the Wordbound scene kit. The editor turns these recipes into meshes, materials and
    /// prefabs (Wordbound > Scene Kit > Rebuild Kit Assets). To add a piece, add a recipe in one of the
    /// KitCatalog.*.cs files and rebuild.
    /// </summary>
    public static partial class KitCatalog
    {
        static List<KitPieceDef> _all;
        static Dictionary<string, KitPieceDef> _byId;

        public static IReadOnlyList<KitPieceDef> All
        {
            get
            {
                if (_all == null) Build();
                return _all;
            }
        }

        public static KitPieceDef Get(string id)
        {
            if (_all == null) Build();
            return id != null && _byId.TryGetValue(id, out var d) ? d : null;
        }

        static void Build()
        {
            _all = new List<KitPieceDef>();
            AddFloors();
            AddWalls();
            AddStructure();
            AddLights();
            AddDecor();
            AddHub();
            AddThemeDecor();
            AddCrates();
            AddCharacters();
            AddEnemies();
            AddMarkers();
            _byId = new Dictionary<string, KitPieceDef>();
            foreach (var d in _all)
            {
                if (_byId.ContainsKey(d.id)) Debug.LogError($"[Wordbound Kit] Duplicate piece id '{d.id}'");
                _byId[d.id] = d;
            }
        }

        static KitPieceDef Add(string id, string name, KitCategory category, Action<LowPolyBuilder> build, string description = "")
        {
            var d = new KitPieceDef { id = id, displayName = name, category = category, build = build, description = description };
            _all.Add(d);
            return d;
        }

        // ---- Shared shape helpers ---------------------------------------------------------------

        /// <summary>
        /// Square brick block in a pinwheel bond: every face shows a long brick and a short brick, and the
        /// next course is mirrored, so all four faces read as running-bond brickwork.
        /// </summary>
        internal static void PinwheelBlock(LowPolyBuilder b, float size, float height, int courses, float capHeight)
        {
            float h = size * 0.5f;
            float t = size / 3f; // short side of a brick
            float courseH = (height - capHeight) / courses;
            const float gap = 0.035f;
            b.Box(KitSlot.StoneDark, new Vector3(0f, (height - capHeight) * 0.5f, 0f), new Vector3(size - 0.12f, height - capHeight, size - 0.12f));
            for (int c = 0; c < courses; c++)
            {
                float y = c * courseH + courseH * 0.5f;
                float m = c % 2 == 0 ? 1f : -1f; // mirror every other course
                // (xMin, xMax, zMin, zMax) for the four bricks around a centre hole
                var rects = new[]
                {
                    new Vector4(-h, h - t, h - t, h),
                    new Vector4(h - t, h, -(h - t), h),
                    new Vector4(-(h - t), h, -h, -(h - t)),
                    new Vector4(-h, -(h - t), -h, h - t),
                };
                foreach (var r in rects)
                {
                    float x0 = r.x * m, x1 = r.y * m;
                    if (x0 > x1) { var tmp = x0; x0 = x1; x1 = tmp; }
                    float inset = b.Rand(0f, 0.025f);
                    var center = new Vector3((x0 + x1) * 0.5f, y, (r.z + r.w) * 0.5f);
                    var dim = new Vector3(x1 - x0 - gap - inset, courseH - gap, r.w - r.z - gap - inset);
                    b.Box(b.Rand(0f, 1f) < 0.3f ? KitSlot.StoneDark : KitSlot.Stone, center, dim, 0.06f);
                }
            }
            if (capHeight > 0f)
                b.Box(KitSlot.StoneLight, new Vector3(0f, height - capHeight * 0.5f, 0f), new Vector3(size, capHeight, size), 0.07f);
        }

        /// <summary>Rectangular brick block in running bond along X (for thin walls and cover walls).</summary>
        internal static void RowBondBlock(LowPolyBuilder b, Vector3 center, float width, float depth, float height, int courses,
            float capHeight, float brickLength = 1f)
        {
            float courseH = (height - capHeight) / courses;
            const float gap = 0.035f;
            b.Box(KitSlot.StoneDark, center + new Vector3(0f, (height - capHeight) * 0.5f, 0f),
                new Vector3(width - 0.1f, height - capHeight, Mathf.Max(0.05f, depth - 0.1f)));
            for (int c = 0; c < courses; c++)
            {
                float y = c * courseH + courseH * 0.5f;
                float x = -width * 0.5f;
                float first = c % 2 == 0 ? brickLength : brickLength * 0.5f;
                float len = Mathf.Min(first, width);
                while (x < width * 0.5f - 0.01f)
                {
                    len = Mathf.Min(len, width * 0.5f - x);
                    float inset = b.Rand(0f, 0.02f);
                    b.Box(b.Rand(0f, 1f) < 0.3f ? KitSlot.StoneDark : KitSlot.Stone,
                        center + new Vector3(x + len * 0.5f, y, 0f), new Vector3(len - gap - inset, courseH - gap, depth - inset), 0.05f);
                    x += len;
                    len = brickLength;
                }
            }
            if (capHeight > 0f)
                b.Box(KitSlot.StoneLight, center + new Vector3(0f, height - capHeight * 0.5f, 0f), new Vector3(width, capHeight, depth + 0.04f), 0.06f);
        }

        /// <summary>Big cute eyes: white blob, dark pupil, tiny highlight.</summary>
        internal static void Eyes(LowPolyBuilder b, float y, float z, float spacing, float size)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                var c = new Vector3(s * spacing * 0.5f, y, z);
                b.Blob(KitSlot.Eye, c, new Vector3(size, size * 1.15f, size * 0.6f), 8, 4);
                b.Blob(KitSlot.Pupil, c + new Vector3(0f, -size * 0.1f, size * 0.45f), new Vector3(size * 0.62f, size * 0.8f, size * 0.3f), 8, 4);
                b.Blob(KitSlot.Eye, c + new Vector3(s * size * 0.2f, size * 0.25f, size * 0.68f), Vector3.one * size * 0.2f, 6, 3);
            }
        }

        /// <summary>Gold crown with spikes, for bosses.</summary>
        internal static void Crown(LowPolyBuilder b, Vector3 baseCenter, float radius)
        {
            b.Ring(KitSlot.Gold, baseCenter, radius * 0.82f, radius, radius * 0.45f, 10);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f * Mathf.Deg2Rad;
                var p = baseCenter + new Vector3(Mathf.Cos(a) * radius * 0.92f, radius * 0.4f, Mathf.Sin(a) * radius * 0.92f);
                b.Prism(KitSlot.Gold, p, radius * 0.16f, 0f, radius * 0.5f, 4);
                b.Blob(KitSlot.Accent, p + Vector3.up * radius * 0.58f, Vector3.one * radius * 0.09f, 6, 3);
            }
        }

        /// <summary>Simple flame: glowing teardrop.</summary>
        internal static void Flame(LowPolyBuilder b, Vector3 baseCenter, float size)
        {
            b.Blob(KitSlot.Glow, baseCenter + Vector3.up * size * 0.45f, new Vector3(size * 0.45f, size * 0.5f, size * 0.45f), 6, 4);
            b.Prism(KitSlot.Glow, baseCenter + Vector3.up * size * 0.6f, size * 0.32f, 0f, size * 0.85f, 5, 18f, false);
        }

        /// <summary>
        /// Adds a point light child. Its colour follows the piece's palette slot (set when the theme is
        /// applied), so a torch glows orange in the Purple Keep and cyan in the Sunken Temple.
        /// </summary>
        internal static Light AddLight(GameObject root, Vector3 localPos, KitSlot tint, float range, float intensity, bool flicker = true)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Color.white;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            go.AddComponent<KitLightTint>().slot = tint;
            if (flicker) go.AddComponent<KitFlicker>();
            return light;
        }
    }
}
