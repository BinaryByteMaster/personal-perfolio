using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wordbound.Kit;

namespace Wordbound.EditorTools
{
    /// <summary>Sample scenes built entirely from the kit, using text layouts (see KitLegend).</summary>
    public static class KitSampleScenes
    {
        const string SceneFolder = "Assets/Wordbound/Scenes";

        /// <summary>
        /// "Dungeon Gameplay - Example Room" from the concept board: cover walls to hide behind, breakable
        /// crates, an XP box, slimes, a horned brute, torches and banners. Purple Keep theme.
        /// </summary>
        public const string DungeonRoom =
            "#T###B##T##B###T#\n" +
            "#.p...........p.#\n" +
            "#...w..c.c..w...#\n" +
            "#.......E.......#\n" +
            "T..C....,....C..T\n" +
            "#...e.......e...#\n" +
            "#.cc....x....cc.#\n" +
            "#.......~.......#\n" +
            "B..w..P...P..w..B\n" +
            "#....e.....e....#\n" +
            "#.k.....,.....l.D\n" +
            "#...c...@...c...#\n" +
            "#.p...........p.#\n" +
            "hhhhhhhhhhhhhhhhh";

        /// <summary>"Rest Room / Safe Hub" from the concept board.</summary>
        public const string RestHub =
            "##B##T#T##B##\n" +
            "#LLR..p..Q.p#\n" +
            "#.....r.....#\n" +
            "T:::.rrr.:::T\n" +
            "#s::rrfrr:n:#\n" +
            "#:::.rrr.:::#\n" +
            "#.....r.....D\n" +
            "#p.........g#\n" +
            "#:::::@.SS:p#\n" +
            "hhhhhhhhhhhhh";

        /// <summary>One room per chapter dungeon for the theme gallery. '@' is kept only in the first room.</summary>
        public const string GalleryRoom =
            "##T##B##T##\n" +
            "#d.......d#\n" +
            "#..w...w..#\n" +
            "#....E....#\n" +
            "A..c...c..A\n" +
            "#....~....#\n" +
            "#.P.....P.#\n" +
            "#..e.x.e..#\n" +
            "#k...@...w#\n" +
            "hhhhhhhhhhh";

        [MenuItem("Wordbound/Scene Kit/Create Sample Dungeon Room", priority = 200)]
        public static void CreateDungeonRoom()
        {
            CreateScene("KitSample_DungeonRoom", KitTheme.PurpleKeep, () =>
                KitRoomBuilder.Build(DungeonRoom, KitTheme.PurpleKeep, Vector3.zero, "Dungeon Room (Purple Keep)"));
        }

        [MenuItem("Wordbound/Scene Kit/Create Sample Rest Hub", priority = 201)]
        public static void CreateRestHub()
        {
            CreateScene("KitSample_RestHub", KitTheme.PurpleKeep, () =>
                KitRoomBuilder.Build(RestHub, KitTheme.PurpleKeep, Vector3.zero, "Rest Hub"),
                "Welcome to the Rest Hub! Stand by the fountain to heal. Press E at the shelves, shop, pet bed or the Contract Demon.");
        }

        [MenuItem("Wordbound/Scene Kit/Create Theme Gallery (5 dungeons)", priority = 202)]
        public static void CreateGallery()
        {
            KitTheme[] themes = { KitTheme.GrassCave, KitTheme.RuinTemple, KitTheme.LavaCanyon, KitTheme.SunkenTemple, KitTheme.DemonFortress };
            CreateScene("KitSample_ThemeGallery", KitTheme.PurpleKeep, () =>
            {
                var rows = RoomLayoutRows(GalleryRoom);
                int width = rows[0].Length;
                GameObject first = null;
                for (int i = 0; i < themes.Length; i++)
                {
                    var text = GalleryRoom;
                    if (i > 0) text = text.Replace('@', '.');
                    if (i == 0) text = ReplaceAt(text, 4, 0, '#');                  // no doorway to the void on the far left
                    if (i == themes.Length - 1) text = ReplaceAt(text, 4, width - 1, '#');
                    var origin = new Vector3(i * width * KitGrid.Cell, 0f, 0f);
                    var room = KitRoomBuilder.Build(text, themes[i], origin, KitThemes.DisplayName(themes[i]));
                    if (room != null) AddLabel(room.transform, KitThemes.DisplayName(themes[i]),
                        new Vector3((width - 1) * KitGrid.Cell * 0.5f, 5f, (rows.Length - 1) * KitGrid.Cell + 1f));
                    if (first == null) first = room;
                }
                return first;
            }, "Theme gallery: walk east through the archways to visit all five dungeon themes.");
        }

        [MenuItem("Wordbound/Scene Kit/New Room Layout Asset", priority = 220)]
        public static void NewLayoutAsset()
        {
            const string folder = "Assets/Wordbound/Kit/Rooms";
            KitAssets.EnsureFolder(folder);
            var asset = ScriptableObject.CreateInstance<KitRoomLayout>();
            var path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/New Room Layout.asset");
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
        }

        static string[] RoomLayoutRows(string text) => Wordbound.Core.RoomLayout.SplitRows(text);

        static string ReplaceAt(string layout, int line, int column, char c)
        {
            var rows = RoomLayoutRows(layout);
            var chars = rows[line].ToCharArray();
            chars[column] = c;
            rows[line] = new string(chars);
            return string.Join("\n", rows);
        }

        static void AddLabel(Transform parent, string text, Vector3 localPos)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(35f, 0f, 0f);
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.characterSize = 0.25f;
            tm.fontSize = 48;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null)
            {
                tm.font = font;
                go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            }
        }

        /// <summary>New scene with the room, theme lighting, a camera and a Kit Scene object (so Play works).</summary>
        static void CreateScene(string sceneName, KitTheme moodTheme, System.Func<GameObject> buildRoom, string welcome = null)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!KitAssets.EnsureBuilt()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.fieldOfView = 50f;

            var kit = new GameObject("Kit Scene").AddComponent<KitScene>();
            kit.wizardLook = KitAssets.LoadPrefab("wizard", KitTheme.PurpleKeep);
            kit.petLook = KitAssets.LoadPrefab("pet_dragon", KitTheme.PurpleKeep);
            if (!string.IsNullOrEmpty(welcome)) kit.welcomeMessage = welcome;

            KitRoomBuilder.ApplyMood(moodTheme, cam);
            var room = buildRoom();

            // Frame the room for the editor camera (the game camera follows the wizard on Play).
            var start = Object.FindFirstObjectByType<KitPlayerStart>();
            var focus = start != null ? start.transform.position : (room != null ? room.transform.position : Vector3.zero);
            camGo.transform.position = focus + new Vector3(0f, 14f, -10f);
            camGo.transform.LookAt(focus + Vector3.up * 0.5f);

            Directory.CreateDirectory(SceneFolder);
            var path = $"{SceneFolder}/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, path);
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == path))
            {
                list.Add(new EditorBuildSettingsScene(path, true));
                EditorBuildSettings.scenes = list.ToArray();
            }
            if (room != null) Selection.activeGameObject = room;
            SceneView.lastActiveSceneView?.FrameSelected();
            Debug.Log($"[Wordbound Kit] Created {path}. Press Play to walk around it.");
        }
    }

    /// <summary>Inspector for Room Layout assets: a legend and a Build button.</summary>
    [CustomEditor(typeof(KitRoomLayout))]
    public class KitRoomLayoutEditor : Editor
    {
        readonly List<string> _warnings = new List<string>();

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var layout = (KitRoomLayout)target;
            EditorGUILayout.HelpBox("One character = one 2x2 m cell. Top line is north.\n" + KitLegend.Help, MessageType.None);

            if (GUILayout.Button("Build Room in Open Scene", GUILayout.Height(28)))
            {
                _warnings.Clear();
                var room = KitRoomBuilder.Build(layout.layout, layout.theme, Vector3.zero, layout.name, _warnings);
                if (room != null)
                {
                    if (layout.applyThemeLighting) KitRoomBuilder.ApplyMood(layout.theme, Camera.main);
                    if (layout.addKitScene && Object.FindFirstObjectByType<KitScene>() == null)
                    {
                        var kit = new GameObject("Kit Scene").AddComponent<KitScene>();
                        Undo.RegisterCreatedObjectUndo(kit.gameObject, "Build kit room");
                        kit.wizardLook = KitAssets.LoadPrefab("wizard", KitTheme.PurpleKeep);
                        kit.petLook = KitAssets.LoadPrefab("pet_dragon", KitTheme.PurpleKeep);
                        kit.cameraBackground = KitThemes.Mood(layout.theme).background;
                    }
                    Selection.activeGameObject = room;
                    SceneView.lastActiveSceneView?.FrameSelected();
                    EditorSceneManager.MarkSceneDirty(room.scene);
                }
            }
            foreach (var w in _warnings) EditorGUILayout.HelpBox(w, MessageType.Warning);
        }
    }
}
