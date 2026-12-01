using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Wordbound.Core;
using Wordbound.Kit;

namespace Wordbound.EditorTools
{
    /// <summary>Builds a room in the open scene from a text layout (see KitLegend for the characters).</summary>
    public static class KitRoomBuilder
    {
        public static GameObject Build(string layout, KitTheme theme, Vector3 origin, string name, List<string> warnings = null)
        {
            warnings = warnings ?? new List<string>();
            if (!KitAssets.EnsureBuilt()) return null;

            var parsed = RoomLayout.Parse(layout);
            warnings.AddRange(parsed.Warnings);

            var root = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(root, "Build kit room");
            root.transform.position = origin;
            var groups = new Dictionary<KitCategory, Transform>();
            var unknown = new HashSet<char>();

            foreach (var cell in parsed.Cells)
            {
                var placements = KitLegend.Resolve(cell.Symbol, theme, cell.Variant);
                if (placements.Count == 0 && cell.Symbol != '.') unknown.Add(cell.Symbol);
                if (cell.NeedsFloor && KitLegend.FloorSymbols.IndexOf(cell.Symbol) < 0)
                    Place(KitLegend.DefaultFloor(cell), cell, 0f, Vector3.zero, theme, root.transform, groups, warnings);
                foreach (var p in placements)
                    Place(p.pieceId, cell, p.yawOffset, p.offset, theme, root.transform, groups, warnings);
            }

            foreach (var c in unknown)
                warnings.Add($"Unknown layout character '{c}' (ignored). Legend:\n{KitLegend.Help}");
            foreach (var w in warnings) Debug.LogWarning($"[Wordbound Kit] {name}: {w}");
            return root;
        }

        static void Place(string id, LayoutCell cell, float yawOffset, Vector3 offset, KitTheme theme, Transform root,
            Dictionary<KitCategory, Transform> groups, List<string> warnings)
        {
            var def = KitCatalog.Get(id);
            var prefab = def != null ? KitAssets.LoadPrefab(def, theme) : null;
            if (prefab == null)
            {
                warnings.Add($"Missing kit prefab '{id}'. Run Wordbound > Scene Kit > Build Missing Kit Assets.");
                return;
            }
            if (!groups.TryGetValue(def.category, out var parent))
            {
                parent = new GameObject(def.category.ToString()).transform;
                parent.SetParent(root, false);
                groups[def.category] = parent;
            }
            float yaw = cell.Yaw + yawOffset;
            var rot = Quaternion.Euler(0f, yaw, 0f);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.localPosition = KitGrid.CellToWorld(cell.X, cell.Z) + rot * offset;
            go.transform.localRotation = rot;
            go.transform.hasChanged = false;
        }

        /// <summary>Ambient light, fog, sun and camera colour for a theme.</summary>
        public static Light ApplyMood(KitTheme theme, Camera cam = null)
        {
            var mood = KitThemes.Mood(theme);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = mood.ambientSky;
            RenderSettings.ambientEquatorColor = mood.ambientEquator;
            RenderSettings.ambientGroundColor = mood.ambientGround;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = mood.fog;
            RenderSettings.fogDensity = mood.fogDensity;
            RenderSettings.skybox = null;

            Light sun = null;
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) { sun = l; break; }
            if (sun == null)
            {
                var go = new GameObject("Sun");
                Undo.RegisterCreatedObjectUndo(go, "Kit lighting");
                sun = go.AddComponent<Light>();
                sun.type = LightType.Directional;
            }
            sun.color = mood.sunColor;
            sun.intensity = mood.sunIntensity;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.6f;
            sun.transform.rotation = Quaternion.Euler(55f, -35f, 0f);

            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = mood.background;
            }
            foreach (var ks in Object.FindObjectsByType<KitScene>(FindObjectsSortMode.None))
                ks.cameraBackground = mood.background;
            return sun;
        }
    }
}
