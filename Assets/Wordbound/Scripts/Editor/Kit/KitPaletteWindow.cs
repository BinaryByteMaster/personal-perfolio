using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wordbound.Kit;

namespace Wordbound.EditorTools
{
    /// <summary>
    /// Wordbound > Scene Kit > Kit Palette. Pick a theme and a piece, then click in the Scene view to
    /// place it on the grid.
    ///   Click            place (keeps the piece selected so you can keep clicking)
    ///   Shift + drag     paint a line of pieces (floors, walls)
    ///   Ctrl/Cmd + click erase the kit piece under the mouse
    ///   R / Shift+R      rotate 90 degrees
    ///   [ and ]          go down / up one floor level (3 m)
    ///   Esc              stop placing
    /// Wall torches, banners and thin walls stick to the wall edge nearest the mouse and face the cell
    /// the mouse is in, so hover the floor next to a wall to hang a torch on it.
    /// </summary>
    public class KitPaletteWindow : EditorWindow
    {
        static readonly KitCategory[] Categories = (KitCategory[])Enum.GetValues(typeof(KitCategory));

        KitTheme _theme = KitTheme.PurpleKeep;
        KitCategory _category = KitCategory.Walls;
        string _search = "";
        Vector2 _scroll;
        KitPieceDef _selected;
        int _manualYaw;
        int _level;
        GameObject _ghost;
        string _ghostKey;
        Vector3 _lastPaint = new Vector3(float.NaN, 0f, 0f);
        Vector2Int _fillSize = new Vector2Int(6, 6);
        bool _hasHover;
        Vector3 _hoverPos;
        float _hoverYaw;

        [MenuItem("Wordbound/Scene Kit/Kit Palette", priority = 100)]
        public static void Open()
        {
            var w = GetWindow<KitPaletteWindow>();
            w.titleContent = new GUIContent("Kit Palette");
            w.minSize = new Vector2(300f, 360f);
            w.Show();
        }

        void OnEnable()
        {
            _theme = (KitTheme)EditorPrefs.GetInt("Wordbound.Kit.Theme", 0);
            _category = (KitCategory)EditorPrefs.GetInt("Wordbound.Kit.Category", (int)KitCategory.Walls);
            SceneView.duringSceneGui += OnSceneGui;
        }

        void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGui;
            DestroyGhost();
        }

        // ---- Window ------------------------------------------------------------------------------
        void OnGUI()
        {
            if (!KitAssets.IsBuilt())
            {
                EditorGUILayout.HelpBox("The kit's meshes, materials and prefabs haven't been generated yet.", MessageType.Info);
                if (GUILayout.Button("Build Kit Assets", GUILayout.Height(30))) KitAssets.EnsureBuilt();
                return;
            }

            EditorGUI.BeginChangeCheck();
            var names = KitThemes.All.Select(KitThemes.DisplayName).ToArray();
            int themeIndex = Array.IndexOf(KitThemes.All, _theme);
            themeIndex = EditorGUILayout.Popup("Theme", Mathf.Max(0, themeIndex), names);
            _theme = KitThemes.All[themeIndex];
            using (new EditorGUILayout.HorizontalScope())
            {
                _level = EditorGUILayout.IntField(new GUIContent("Floor level", "Height in 3 m storeys. [ and ] change it in the Scene view."), _level);
                KitSnapper.Enabled = EditorGUILayout.ToggleLeft(new GUIContent("Auto snap", "Snap kit pieces to the grid when you move them"),
                    KitSnapper.Enabled, GUILayout.Width(90));
            }
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetInt("Wordbound.Kit.Theme", (int)_theme);
                DestroyGhost();
            }

            int catIndex = Array.IndexOf(Categories, _category);
            int newCat = GUILayout.SelectionGrid(catIndex, Categories.Select(c => c.ToString()).ToArray(), 4, EditorStyles.miniButton);
            if (newCat != catIndex)
            {
                _category = Categories[newCat];
                EditorPrefs.SetInt("Wordbound.Kit.Category", newCat);
            }
            _search = EditorGUILayout.TextField("Search", _search);

            var defs = KitCatalog.All.Where(d => string.IsNullOrEmpty(_search)
                ? d.category == _category
                : d.displayName.IndexOf(_search, StringComparison.OrdinalIgnoreCase) >= 0 || d.id.Contains(_search.ToLowerInvariant())).ToList();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            const float tile = 92f;
            int perRow = Mathf.Max(1, Mathf.FloorToInt((position.width - 24f) / (tile + 4f)));
            for (int i = 0; i < defs.Count; i += perRow)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int j = i; j < Mathf.Min(i + perRow, defs.Count); j++) DrawTile(defs[j], tile);
                    GUILayout.FlexibleSpace();
                }
            }
            EditorGUILayout.EndScrollView();
            if (AssetPreview.IsLoadingAssetPreviews()) Repaint();

            DrawFooter();
        }

        void DrawTile(KitPieceDef def, float size)
        {
            var prefab = KitAssets.LoadPrefab(def, _theme);
            var preview = prefab != null ? (AssetPreview.GetAssetPreview(prefab) ?? AssetPreview.GetMiniThumbnail(prefab)) : null;
            bool selected = _selected == def;
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(size)))
            {
                var old = GUI.backgroundColor;
                if (selected) GUI.backgroundColor = new Color(0.75f, 0.55f, 1f);
                string tip = def.description;
                if (!def.themed) tip += " (keeps its own colours)";
                else if (def.category == KitCategory.ThemeDecor) tip += $" Made for {KitThemes.DisplayName(def.homeTheme)}.";
                if (GUILayout.Button(new GUIContent(preview, tip), GUILayout.Width(size), GUILayout.Height(size)))
                {
                    _selected = selected ? null : def;
                    _manualYaw = 0;
                    DestroyGhost();
                    if (_selected != null) SceneView.lastActiveSceneView?.Focus();
                }
                GUI.backgroundColor = old;
                GUILayout.Label(def.displayName, EditorStyles.centeredGreyMiniLabel, GUILayout.Width(size));
            }
        }

        void DrawFooter()
        {
            EditorGUILayout.Space(4);
            if (_selected != null)
                EditorGUILayout.HelpBox($"Placing {_selected.displayName}. Click in the Scene view. Shift+drag paints, Ctrl+click erases, " +
                                        "R rotates, [ ] change level, Esc stops.", MessageType.None);
            else
                EditorGUILayout.HelpBox("Pick a piece, then click in the Scene view to place it.", MessageType.None);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(new GUIContent("Re-theme selection", "Repaint the selected kit pieces with the theme above")))
                {
                    var pieces = Selection.gameObjects.SelectMany(g => g.GetComponentsInChildren<KitPiece>()).Distinct().ToList();
                    KitAssets.Retheme(pieces, _theme);
                }
                if (GUILayout.Button(new GUIContent("Snap selection", "Snap the selected kit pieces to the grid")))
                    foreach (var g in Selection.gameObjects)
                    foreach (var p in g.GetComponentsInChildren<KitPiece>())
                        KitSnapper.Snap(p, true);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                _fillSize = EditorGUILayout.Vector2IntField(GUIContent.none, _fillSize, GUILayout.Width(110));
                if (GUILayout.Button(new GUIContent("Fill floor here", "Lay a rectangle of floor tiles around the Scene view centre")))
                    FillFloor();
            }
        }

        void FillFloor()
        {
            var prefab = KitAssets.LoadPrefab("floor_tile", _theme);
            var view = SceneView.lastActiveSceneView;
            if (prefab == null || view == null) return;
            var center = KitGrid.WorldToCell(view.pivot);
            var parent = GroupFor(KitCategory.Floors);
            int group = Undo.GetCurrentGroup();
            for (int x = 0; x < _fillSize.x; x++)
            for (int z = 0; z < _fillSize.y; z++)
            {
                var pos = KitGrid.CellToWorld(center.x - _fillSize.x / 2 + x, center.y - _fillSize.y / 2 + z, _level * KitGrid.LevelHeight);
                Spawn(prefab, pos, 0f, parent);
            }
            Undo.CollapseUndoOperations(group);
        }

        // ---- Scene view placement ----------------------------------------------------------------
        void OnSceneGui(SceneView view)
        {
            if (_selected == null) { DestroyGhost(); return; }
            var e = Event.current;
            int control = GUIUtility.GetControlID(FocusType.Passive);
            if (e.type == EventType.Layout) HandleUtility.AddDefaultControl(control);

            bool erase = e.control || e.command;
            if (e.type == EventType.KeyDown)
            {
                switch (e.keyCode)
                {
                    case KeyCode.Escape: _selected = null; DestroyGhost(); Repaint(); e.Use(); return;
                    case KeyCode.R: _manualYaw = (_manualYaw + (e.shift ? 270 : 90)) % 360; e.Use(); break;
                    case KeyCode.LeftBracket: _level--; e.Use(); Repaint(); break;
                    case KeyCode.RightBracket: _level++; e.Use(); Repaint(); break;
                }
            }

            UpdateHover(e.mousePosition);
            UpdateGhost(!erase && _hasHover);
            DrawHover(erase);

            if (e.alt) return; // orbiting the camera
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (erase) EraseAt(e.mousePosition);
                else if (_hasHover) PlaceSelected();
                _lastPaint = _hoverPos;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && e.button == 0 && e.shift && !erase && _hasHover)
            {
                if ((_hoverPos - _lastPaint).sqrMagnitude > 0.01f)
                {
                    PlaceSelected();
                    _lastPaint = _hoverPos;
                }
                e.Use();
            }
            else if (e.type == EventType.MouseMove || e.type == EventType.MouseDrag)
            {
                view.Repaint();
            }
        }

        void UpdateHover(Vector2 mouse)
        {
            _hasHover = false;
            var ray = HandleUtility.GUIPointToWorldRay(mouse);
            float y = _level * KitGrid.LevelHeight;
            var plane = new Plane(Vector3.up, new Vector3(0f, y, 0f));
            if (!plane.Raycast(ray, out float enter)) return;
            var hit = ray.GetPoint(enter);
            _hasHover = true;

            if (_selected.snap == KitSnap.Edge)
            {
                // Nearest edge of the hovered cell; the piece faces into the hovered cell.
                var cell = KitGrid.WorldToCell(hit);
                var c = KitGrid.CellToWorld(cell.x, cell.y, y);
                float dx = hit.x - c.x, dz = hit.z - c.z;
                Vector3 edge;
                float yaw;
                if (Mathf.Abs(dx) > Mathf.Abs(dz))
                {
                    edge = c + new Vector3(Mathf.Sign(dx) * KitGrid.Half, 0f, 0f);
                    yaw = dx > 0f ? 270f : 90f;
                }
                else
                {
                    edge = c + new Vector3(0f, 0f, Mathf.Sign(dz) * KitGrid.Half);
                    yaw = dz > 0f ? 180f : 0f;
                }
                _hoverPos = edge;
                _hoverYaw = (yaw + _manualYaw) % 360f;
                return;
            }

            _hoverYaw = _manualYaw;
            _hoverPos = _selected.snap == KitSnap.Free ? hit : KitGrid.Snap(hit, _selected.snap, _hoverYaw);
            _hoverPos.y = y;
        }

        void DrawHover(bool erase)
        {
            if (!_hasHover || Event.current.type != EventType.Repaint) return;
            Handles.color = erase ? new Color(1f, 0.35f, 0.35f, 0.9f) : new Color(0.8f, 0.6f, 1f, 0.9f);
            var cell = KitGrid.WorldToCell(_hoverPos);
            var c = KitGrid.CellToWorld(cell.x, cell.y, _hoverPos.y);
            Handles.DrawWireCube(c + Vector3.up * 0.01f, new Vector3(KitGrid.Cell, 0.02f, KitGrid.Cell));
            if (!erase)
            {
                var fwd = Quaternion.Euler(0f, _hoverYaw, 0f) * Vector3.forward;
                Handles.DrawLine(_hoverPos + Vector3.up * 0.05f, _hoverPos + Vector3.up * 0.05f + fwd * 0.8f);
            }
            Handles.Label(_hoverPos + Vector3.up * 0.3f, erase ? "erase" : $"{_selected.displayName}  {(int)_hoverYaw}°  level {_level}", EditorStyles.whiteMiniLabel);
        }

        void UpdateGhost(bool visible)
        {
            string key = _selected.id + _theme;
            if (_ghost != null && _ghostKey != key) DestroyGhost();
            if (!visible)
            {
                if (_ghost != null) _ghost.SetActive(false);
                return;
            }
            if (_ghost == null)
            {
                var prefab = KitAssets.LoadPrefab(_selected, _theme);
                if (prefab == null) return;
                _ghost = Instantiate(prefab);
                _ghost.name = "Kit Ghost";
                foreach (var t in _ghost.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.HideAndDontSave;
                foreach (var col in _ghost.GetComponentsInChildren<Collider>(true)) col.enabled = false;
                foreach (var l in _ghost.GetComponentsInChildren<Light>(true)) l.enabled = false;
                _ghostKey = key;
            }
            _ghost.SetActive(true);
            _ghost.transform.SetPositionAndRotation(_hoverPos, Quaternion.Euler(0f, _hoverYaw, 0f));
        }

        void DestroyGhost()
        {
            if (_ghost != null) DestroyImmediate(_ghost);
            _ghost = null;
            _ghostKey = null;
        }

        void PlaceSelected()
        {
            var prefab = KitAssets.LoadPrefab(_selected, _theme);
            if (prefab == null) return;
            var go = Spawn(prefab, _hoverPos, _hoverYaw, GroupFor(_selected.category));
            Selection.activeGameObject = go;
        }

        static GameObject Spawn(GameObject prefab, Vector3 pos, float yaw, Transform parent)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent != null ? parent.gameObject.scene : EditorSceneManager.GetActiveScene());
            Undo.RegisterCreatedObjectUndo(go, "Place kit piece");
            if (parent != null) go.transform.SetParent(parent, true);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            go.transform.hasChanged = false;
            return go;
        }

        void EraseAt(Vector2 mouse)
        {
            DestroyGhost();
            var picked = HandleUtility.PickGameObject(mouse, false);
            var piece = picked != null ? picked.GetComponentInParent<KitPiece>() : null;
            if (piece != null) Undo.DestroyObjectImmediate(piece.gameObject);
        }

        /// <summary>Keeps the hierarchy tidy: "Kit Room/Walls", "Kit Room/Crates"...</summary>
        static Transform GroupFor(KitCategory category)
        {
            var scene = EditorSceneManager.GetActiveScene();
            GameObject room = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Kit Room");
            if (room == null)
            {
                room = new GameObject("Kit Room");
                Undo.RegisterCreatedObjectUndo(room, "Place kit piece");
            }
            var group = room.transform.Find(category.ToString());
            if (group == null)
            {
                group = new GameObject(category.ToString()).transform;
                Undo.RegisterCreatedObjectUndo(group.gameObject, "Place kit piece");
                group.SetParent(room.transform, false);
            }
            return group;
        }

        [MenuItem("Wordbound/Scene Kit/Re-theme Selection/Purple Keep", priority = 160)]
        static void ThemeKeep() => RethemeSelection(KitTheme.PurpleKeep);
        [MenuItem("Wordbound/Scene Kit/Re-theme Selection/Grass Cave", priority = 161)]
        static void ThemeGrass() => RethemeSelection(KitTheme.GrassCave);
        [MenuItem("Wordbound/Scene Kit/Re-theme Selection/Ruin Temple", priority = 162)]
        static void ThemeRuin() => RethemeSelection(KitTheme.RuinTemple);
        [MenuItem("Wordbound/Scene Kit/Re-theme Selection/Lava Canyon", priority = 163)]
        static void ThemeLava() => RethemeSelection(KitTheme.LavaCanyon);
        [MenuItem("Wordbound/Scene Kit/Re-theme Selection/Sunken Temple", priority = 164)]
        static void ThemeSunken() => RethemeSelection(KitTheme.SunkenTemple);
        [MenuItem("Wordbound/Scene Kit/Re-theme Selection/Demon Fortress", priority = 165)]
        static void ThemeDemon() => RethemeSelection(KitTheme.DemonFortress);

        static void RethemeSelection(KitTheme theme)
        {
            var pieces = new List<KitPiece>();
            foreach (var g in Selection.gameObjects) pieces.AddRange(g.GetComponentsInChildren<KitPiece>());
            KitAssets.Retheme(pieces, theme);
        }
    }
}
