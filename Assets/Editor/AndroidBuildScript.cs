using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using System.IO;

namespace SpiritLantern.EditorTools
{
    /// <summary>
    /// Configuration et build Android pour Spirit Lantern.
    /// Package : com.spiritlantern.game (différent du prototype com.example.spiritlantern)
    /// </summary>
    public static class AndroidBuildScript
    {
        // ── Configuration PlayerSettings ─────────────────

        [MenuItem("SpiritLantern/Configure Android")]
        public static void ConfigureAndroid()
        {
            // Basculer sur Android
            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android, BuildTarget.Android);

            PlayerSettings.productName = "Spirit Lantern";
            PlayerSettings.companyName = "SpiritLantern";
            PlayerSettings.SetApplicationIdentifier(
                NamedBuildTarget.Android, "com.spiritlantern.game");

            // Version (l'original était 1.0)
            PlayerSettings.bundleVersion = "1.0";
            PlayerSettings.Android.bundleVersionCode = 1;

            // Orientation portrait (comme l'original : screenOrientation=1)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

            // minSdk 26 (minimum Unity 6), targetSdk 34 (comme l'original)
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;

            // Architecture : arm64 (téléphone moderne)
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            // Il2CPP (requis pour arm64)
            PlayerSettings.SetScriptingBackend(
                NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);

            // Compression
            PlayerSettings.Android.buildApkPerCpuArchitecture = false;
            PlayerSettings.Android.useCustomKeystore = false; // Debug keystore

            // Fullscreen (l'original utilise une NativeActivity immersive)
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.Android.renderOutsideSafeArea = true;

            // Splash / icon
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;

            // Couleur de fond sombre
            PlayerSettings.SplashScreen.backgroundColor = new Color(0.02f, 0.02f, 0.08f);

            AssetDatabase.SaveAssets();
            Debug.Log("[AndroidBuild] Configuration Android appliquée");
        }

        // ── Build APK ────────────────────────────────────

        [MenuItem("SpiritLantern/Build Android APK")]
        public static void BuildAPK()
        {
            ConfigureAndroid();

            string apkDir = "/home/phronesis/spirit-build-android";
            Directory.CreateDirectory(apkDir);
            string apkPath = $"{apkDir}/SpiritLantern.apk";

            var options = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;

            if (summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                long size = new FileInfo(apkPath).Length;
                Debug.Log($"[AndroidBuild] ✅ APK buildé : {apkPath} ({size / 1024 / 1024} Mo)");
            }
            else
            {
                Debug.LogError($"[AndroidBuild] ❌ Build échoué : {summary.result}");
            }
        }

        // ── Scenes ───────────────────────────────────────

        static string[] GetScenes()
        {
            // La scene principale (générée par SceneInitializer au runtime)
            var scenes = new System.Collections.Generic.List<string>();
            string scenePath = "Assets/Scenes/Main.unity";

            if (File.Exists(scenePath))
            {
                scenes.Add(scenePath);
            }
            else
            {
                // Scene vide minimale — tout est généré par code
                scenes.Add("Assets/Scenes/Minimal.unity");
            }

            return scenes.ToArray();
        }
    }
}
