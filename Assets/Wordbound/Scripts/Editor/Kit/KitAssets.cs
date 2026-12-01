using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Wordbound.Kit;

namespace Wordbound.EditorTools
{
    /// <summary>
    /// Turns the KitCatalog recipes into real assets:
    ///   Assets/Wordbound/Kit/Generated/Meshes/&lt;piece&gt;.asset
    ///   Assets/Wordbound/Kit/Generated/Materials/&lt;Theme&gt;/&lt;Slot&gt;.mat   (themed pieces)
    ///   Assets/Wordbound/Kit/Generated/Materials/Props/&lt;palette&gt;/&lt;Slot&gt;.mat (crates, creatures)
    ///   Assets/Wordbound/Kit/Prefabs/&lt;Theme&gt;/&lt;Category&gt;/&lt;piece&gt;.prefab  (Purple Keep = base, others = variants)
    ///   Assets/Wordbound/Kit/Prefabs/&lt;Category&gt;/&lt;piece&gt;.prefab          (unthemed)
    /// Materials use the active render pipeline's default lit shader (Standard in the Built-in pipeline,
    /// URP Lit if you switch to URP), so the kit works in either.
    /// </summary>
    public static class KitAssets
    {
        public const string Root = "Assets/Wordbound/Kit";
        public const string MeshFolder = Root + "/Generated/Meshes";
        public const string MaterialFolder = Root + "/Generated/Materials";
        public const string PrefabFolder = Root + "/Prefabs";

        public static string PrefabPath(KitPieceDef def, KitTheme theme)
        {
            if (!def.themed) return $"{PrefabFolder}/{def.category}/{def.id}.prefab";
            return $"{PrefabFolder}/{theme}/{def.category}/{def.id}.prefab";
        }

        public static GameObject LoadPrefab(KitPieceDef def, KitTheme theme) =>
            AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath(def, theme));

        public static GameObject LoadPrefab(string id, KitTheme theme)
        {
            var def = KitCatalog.Get(id);
            return def == null ? null : LoadPrefab(def, theme);
        }

        public static bool IsBuilt()
        {
            foreach (var def in KitCatalog.All)
            {
                if (LoadPrefab(def, KitTheme.PurpleKeep) == null) return false;
                if (def.themed && LoadPrefab(def, KitTheme.DemonFortress) == null) return false;
            }
            return true;
        }

        /// <summary>Builds whatever is missing. Returns false if the user cancelled.</summary>
        public static bool EnsureBuilt()
        {
            if (IsBuilt()) return true;
            return BuildAll(rebuild: false);
        }

        [MenuItem("Wordbound/Scene Kit/Rebuild Kit Assets", priority = 120)]
        static void RebuildMenu()
        {
            if (!EditorUtility.DisplayDialog("Rebuild Wordbound scene kit",
                    "Regenerate every kit mesh, material and prefab from the recipes in Scripts/Runtime/Kit?\n\n" +
                    "Pieces already placed in scenes update automatically. Colour tweaks made directly on the generated " +
                    "materials are reset to the palette in KitPalette.cs.", "Rebuild", "Cancel")) return;
            BuildAll(rebuild: true);
        }

        [MenuItem("Wordbound/Scene Kit/Build Missing Kit Assets", priority = 121)]
        static void BuildMissingMenu() => BuildAll(rebuild: false);

        public static bool BuildAll(bool rebuild)
        {
            var defs = KitCatalog.All;
            int built = 0;
            try
            {
                for (int i = 0; i < defs.Count; i++)
                {
                    var def = defs[i];
                    if (EditorUtility.DisplayCancelableProgressBar("Wordbound scene kit", $"Building {def.displayName}",
                            (float)i / defs.Count)) return false;
                    if (!rebuild && LoadPrefab(def, KitTheme.PurpleKeep) != null &&
                        (!def.themed || LoadPrefab(def, KitTheme.DemonFortress) != null)) continue;
                    BuildPiece(def);
                    built++;
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            Debug.Log($"[Wordbound Kit] Built {built} piece(s). {defs.Count} pieces in the kit. Open Wordbound > Scene Kit > Kit Palette to place them.");
            return true;
        }

        static void BuildPiece(KitPieceDef def)
        {
            // Mesh
            var builder = new LowPolyBuilder(def.Seed);
            def.build(builder);
            var mesh = builder.ToMesh(def.id, out var slots);
            mesh = SaveMesh(mesh, $"{MeshFolder}/{def.id}.asset");

            // Base prefab
            var baseTheme = KitTheme.PurpleKeep;
            var root = new GameObject(def.id);
            try
            {
                var piece = root.AddComponent<KitPiece>();
                piece.pieceId = def.id;
                piece.snap = def.snap;
                piece.slots = slots;
                piece.theme = def.themed ? baseTheme : def.homeTheme;

                var meshGo = new GameObject("Mesh");
                meshGo.transform.SetParent(root.transform, false);
                meshGo.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = meshGo.AddComponent<MeshRenderer>();
                var mats = new Material[slots.Length];
                for (int s = 0; s < slots.Length; s++)
                    mats[s] = def.themed ? ThemeMaterial(baseTheme, slots[s]) : PaletteMaterial(def.palette, slots[s]);
                renderer.sharedMaterials = mats;

                var b = mesh.bounds;
                switch (def.collider)
                {
                    case KitColliderShape.Box:
                    {
                        var c = root.AddComponent<BoxCollider>();
                        c.center = b.center;
                        c.size = b.size;
                        break;
                    }
                    case KitColliderShape.LowBox:
                    {
                        var c = root.AddComponent<BoxCollider>();
                        c.center = new Vector3(b.center.x, b.min.y + def.colliderHeight * 0.5f, b.center.z);
                        c.size = new Vector3(b.size.x, def.colliderHeight, b.size.z);
                        break;
                    }
                }

                def.setup?.Invoke(root, meshGo);
                piece.ApplyTheme(piece.theme, ThemeMaterial);

                if (def.isStatic)
                {
                    const StaticEditorFlags flags = StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic |
                                                    StaticEditorFlags.OccludeeStatic;
                    foreach (var t in root.GetComponentsInChildren<Transform>(true))
                        if (t.GetComponent<Light>() == null) GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
                }

                var basePath = PrefabPath(def, baseTheme);
                EnsureFolder(Path.GetDirectoryName(basePath));
                PrefabUtility.SaveAsPrefabAsset(root, basePath);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }

            if (!def.themed) return;

            // Theme variants: same mesh, theme materials and light colours as overrides.
            var basePrefab = LoadPrefab(def, baseTheme);
            foreach (var theme in KitThemes.All)
            {
                if (theme == baseTheme) continue;
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
                try
                {
                    inst.GetComponent<KitPiece>().ApplyTheme(theme, ThemeMaterial);
                    var path = PrefabPath(def, theme);
                    EnsureFolder(Path.GetDirectoryName(path));
                    PrefabUtility.SaveAsPrefabAsset(inst, path);
                }
                finally
                {
                    Object.DestroyImmediate(inst);
                }
            }
        }

        static Mesh SaveMesh(Mesh mesh, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path));
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }
            // Keep the asset (and every reference to it), replace its contents.
            EditorUtility.CopySerialized(mesh, existing);
            existing.name = mesh.name;
            Object.DestroyImmediate(mesh);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        // ---- Materials ---------------------------------------------------------------------------
        static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        public static Material ThemeMaterial(KitTheme theme, KitSlot slot) =>
            GetMaterial($"{MaterialFolder}/{theme}/{slot}.mat", KitThemes.Palette(theme)[slot], slot);

        public static Material PaletteMaterial(KitPalette palette, KitSlot slot) =>
            GetMaterial($"{MaterialFolder}/Props/{palette.name}/{slot}.mat", palette[slot], slot);

        static Material GetMaterial(string path, Color color, KitSlot slot)
        {
            if (Cache.TryGetValue(path, out var cached) && cached != null)
            {
                Paint(cached, color, slot);
                return cached;
            }
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                EnsureFolder(Path.GetDirectoryName(path));
                mat = new Material(LitShader()) { name = Path.GetFileNameWithoutExtension(path) };
                Paint(mat, color, slot);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                Paint(mat, color, slot);
            }
            Cache[path] = mat;
            return mat;
        }

        static void Paint(Material mat, Color color, KitSlot slot)
        {
            mat.color = color; // _Color (Standard) or _BaseColor (URP Lit), both are [MainColor]
            bool metal = slot == KitSlot.Metal || slot == KitSlot.Gold;
            bool shiny = metal || slot == KitSlot.Eye || slot == KitSlot.Pupil || slot == KitSlot.Liquid;
            float smooth = shiny ? 0.55f : 0.12f;
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smooth);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smooth);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metal ? 0.35f : 0f);

            if (KitPalette.IsEmissive(slot))
            {
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                if (mat.HasProperty("_EmissionColor"))
                    mat.SetColor("_EmissionColor", color * (slot == KitSlot.Glow ? 1.6f : 0.7f));
            }
            EditorUtility.SetDirty(mat);
        }

        static Shader _shader;

        static Shader LitShader()
        {
            if (_shader != null) return _shader;
            var pipeline = GraphicsSettings.currentRenderPipeline;
            if (pipeline != null && pipeline.defaultMaterial != null) _shader = pipeline.defaultMaterial.shader;
            if (_shader == null) _shader = Shader.Find("Standard");
            if (_shader == null) _shader = Shader.Find("Universal Render Pipeline/Lit");
            return _shader;
        }

        public static void EnsureFolder(string folder)
        {
            folder = folder.Replace('\\', '/');
            if (AssetDatabase.IsValidFolder(folder)) return;
            var parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }

        /// <summary>Re-paints placed pieces for a theme, swapping themed pieces to that theme's prefab look.</summary>
        public static void Retheme(IEnumerable<KitPiece> pieces, KitTheme theme)
        {
            foreach (var p in pieces)
            {
                if (p == null) continue;
                var r = p.MeshRenderer;
                if (r != null) Undo.RecordObject(r, "Change kit theme");
                foreach (var l in p.GetComponentsInChildren<Light>(true)) Undo.RecordObject(l, "Change kit theme");
                Undo.RecordObject(p, "Change kit theme");
                p.ApplyTheme(theme, ThemeMaterial);
                if (r != null) PrefabUtility.RecordPrefabInstancePropertyModifications(r);
                PrefabUtility.RecordPrefabInstancePropertyModifications(p);
            }
        }
    }
}
