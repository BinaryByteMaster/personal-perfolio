using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wordbound.Core;

namespace Wordbound.EditorTools
{
    /// <summary>Editor helpers under the "Wordbound" menu.</summary>
    public static class WordboundMenu
    {
        const string ScenePath = "Assets/Wordbound/Scenes/Prototype.unity";

        [MenuItem("Wordbound/Create Prototype Scene", priority = 0)]
        public static void CreatePrototypeScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Wordbound Prototype").AddComponent<PrototypeBootstrap>();
            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(s => s.path == ScenePath))
            {
                scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
            Debug.Log($"[Wordbound] Created {ScenePath}. Press Play, then Enter to type a word.");
        }

        [MenuItem("Wordbound/Validate Vocabulary", priority = 20)]
        public static void ValidateVocabulary()
        {
            var db = new WordDatabase();
            var warnings = new List<string>();
            int files = 0;
            foreach (var asset in Resources.LoadAll<TextAsset>(VocabularyService.ResourcesFolder))
            {
                files++;
                var list = JsonUtility.FromJson<WordListFile>(asset.text);
                if (list?.words == null) { warnings.Add($"{asset.name}: no 'words' array"); continue; }
                db.AddRange(list.words, warnings);
            }

            foreach (var e in db.All)
            {
                if (string.IsNullOrEmpty(e.Definition)) warnings.Add($"'{e.Word}' has no definition");
                if (e.Tags is List<string> tags && tags.Contains("enemy") && db.CastableAntonymsOf(e.Word).Count == 0)
                    warnings.Add($"enemy word '{e.Word}' has no castable antonym, so it can't be perfect-countered");
                // Typo matching must never turn one real spell word into another.
                foreach (var other in db.All)
                {
                    if (other == e) continue;
                    int allowed = WordText.AllowedTypos(other.Word.Length);
                    if (allowed > 0 && WordText.EditDistance(e.Word, other.Word) <= allowed && e.Word.Length >= 5)
                        warnings.Add($"'{e.Word}' and '{other.Word}' are so similar that typos may be ambiguous");
                }
            }

            foreach (var w in warnings) Debug.LogWarning("[Wordbound] " + w);
            var counts = new Dictionary<SpellIntent, int>();
            foreach (var e in db.All) counts[e.Intent] = counts.TryGetValue(e.Intent, out var n) ? n + 1 : 1;
            var summary = new List<string>();
            foreach (var kv in counts) summary.Add($"{kv.Key}: {kv.Value}");
            Debug.Log($"[Wordbound] {db.Count} words from {files} file(s), {warnings.Count} warning(s). " + string.Join(", ", summary));
        }

        [MenuItem("Wordbound/Reset Word Journal", priority = 40)]
        public static void ResetJournal()
        {
            VocabularyService.ResetJournal();
            Debug.Log("[Wordbound] Word journal reset. Every word is undiscovered again.");
        }
    }
}
