using UnityEngine;
using UnityEditor;
using System.IO;

namespace SpiritLantern.Editor
{
    /// <summary>
    /// Script de build pour Spirit Lantern.
    /// </summary>
    public class BuildScript
    {
        [MenuItem("SpiritLantern/Build Linux")]
        public static void BuildLinux()
        {
            string buildPath = "/home/phronesis/spirit-build";
            Directory.CreateDirectory(buildPath);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = Path.Combine(buildPath, "SpiritLantern.x86_64"),
                target = BuildTarget.StandaloneLinux64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log($"[Build] Succès : {report.summary.totalSize / 1024 / 1024} MB");
            }
            else
            {
                Debug.LogError($"[Build] Échec : {report.summary.result}");
            }
        }

        [MenuItem("SpiritLantern/Build Android")]
        public static void BuildAndroid()
        {
            string buildPath = "/home/phronesis/spirit-build";
            Directory.CreateDirectory(buildPath);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = Path.Combine(buildPath, "SpiritLantern.apk"),
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log($"[Build] Succès : {report.summary.totalSize / 1024 / 1024} MB");
            }
            else
            {
                Debug.LogError($"[Build] Échec : {report.summary.result}");
            }
        }

        [MenuItem("SpiritLantern/Create Main Scene")]
        public static void CreateMainScene()
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects,
                UnityEditor.SceneManagement.NewSceneMode.Single);

            // Crée le SceneInitializer
            var initializer = new GameObject("SceneInitializer");
            initializer.AddComponent<SpiritLantern.Core.SceneInitializer>();

            // Sauvegarde la scène
            Directory.CreateDirectory("Assets/Scenes");
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");

            Debug.Log("[Build] Scène Main créée");
        }
    }
}