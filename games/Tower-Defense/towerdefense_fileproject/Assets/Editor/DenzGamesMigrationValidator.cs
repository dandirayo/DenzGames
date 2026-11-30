using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DenzGames.Editor
{
    public static class DenzGamesMigrationValidator
    {
        public static void ValidateProject()
        {
            var errors = new List<string>();
            var scenes = GetEnabledScenes(errors);

            foreach (var scenePath in scenes)
            {
                var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                foreach (var root in scene.GetRootGameObjects())
                {
                    FindMissingScripts(root, scenePath, errors);
                }
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Prefab"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null)
                {
                    FindMissingScripts(prefab, path, errors);
                }
            }

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    "DenzGames migration validation failed:\n- " + string.Join("\n- ", errors.ToArray()));
            }

            Debug.Log("DenzGames migration validation passed.");
        }

        public static void BuildWindows()
        {
            ValidateProject();

            var output = Environment.GetEnvironmentVariable("DENZGAMES_BUILD_OUTPUT");
            if (string.IsNullOrEmpty(output))
            {
                throw new InvalidOperationException("DENZGAMES_BUILD_OUTPUT is not set.");
            }

            var outputDirectory = Path.GetDirectoryName(output);
            if (!string.IsNullOrEmpty(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            var errors = new List<string>();
            var report = BuildPipeline.BuildPlayer(
                GetEnabledScenes(errors).ToArray(),
                output,
                BuildTarget.StandaloneWindows64,
                BuildOptions.None);

            if (errors.Count > 0 || report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Windows build failed: " + report.summary.result + ". " + string.Join(" ", errors.ToArray()));
            }

            Debug.Log("DenzGames Windows build completed: " + output);
        }

        private static List<string> GetEnabledScenes(List<string> errors)
        {
            var scenes = new List<string>();
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled)
                {
                    continue;
                }

                if (!File.Exists(scene.path))
                {
                    errors.Add("Enabled build scene does not exist: " + scene.path);
                    continue;
                }

                scenes.Add(scene.path);
            }

            if (scenes.Count == 0)
            {
                errors.Add("No enabled scenes were found in Build Settings.");
            }

            return scenes;
        }

        private static void FindMissingScripts(GameObject root, string assetPath, List<string> errors)
        {
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                foreach (var component in transform.GetComponents<Component>())
                {
                    if (component == null)
                    {
                        errors.Add("Missing script on '" + transform.name + "' in " + assetPath);
                    }
                }
            }
        }
    }
}
