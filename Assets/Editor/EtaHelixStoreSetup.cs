using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RedRunner.EditorTools
{
    /// <summary>
    /// Applies Eta Helix branding, ownership metadata, and builds the Windows x64 target
    /// for Microsoft Store MSIX packaging.
    /// </summary>
    [InitializeOnLoad]
    public static class EtaHelixStoreSetup
    {
        private const string AppName = "Eta Helix";
        private const string CompanyName = "Eta Helix";
        private const string PackageName = "EtaHelix.EtaHelix";
        private const string ShareText = "I played Eta Helix and loved it!";
        private const string ShareUrl = "https://apps.microsoft.com";

        static EtaHelixStoreSetup()
        {
            EditorApplication.delayCall += ApplyPlayerSettingsIfNeeded;
        }

        private static void ApplyPlayerSettingsIfNeeded()
        {
            if (PlayerSettings.productName == AppName && PlayerSettings.companyName == CompanyName)
            {
                return;
            }

            ApplyPlayerSettings();
        }

        [MenuItem("Eta Helix/Apply Branding & Store Settings")]
        public static void ApplyBrandingAndScene()
        {
            ApplyPlayerSettings();
            UpdateOpenSceneShareMetadata();
            AssetDatabase.SaveAssets();
            Debug.Log("[Eta Helix] Applied branding, ownership, and Microsoft Store settings.");
        }

        private static void ApplyPlayerSettings()
        {
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = AppName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.etahelix.etahelix");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.WSA, PackageName);
            PlayerSettings.WSA.packageName = "EtaHelix";
        }

        private static void UpdateOpenSceneShareMetadata()
        {
            var activeScene = EditorSceneManager.GetActiveScene();
            if (activeScene.path != "Assets/Scenes/Play.unity")
            {
                activeScene = EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
            }

            var gameManagers = Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None);
            foreach (var gm in gameManagers)
            {
                var serialized = new SerializedObject(gm);
                var shareTextProp = serialized.FindProperty("m_ShareText");
                var shareUrlProp = serialized.FindProperty("m_ShareUrl");
                if (shareTextProp != null)
                {
                    shareTextProp.stringValue = ShareText;
                }
                if (shareUrlProp != null)
                {
                    shareUrlProp.stringValue = ShareUrl;
                }
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(gm);
            }

            if (gameManagers.Length > 0)
            {
                EditorSceneManager.MarkSceneDirty(activeScene);
                EditorSceneManager.SaveScene(activeScene);
            }
        }

        [MenuItem("Eta Helix/Build Windows x64 (for MSIX)")]
        public static void BuildWindowsForMsix()
        {
            ApplyBrandingAndScene();

            string buildDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Build", "Windows"));
            Directory.CreateDirectory(buildDir);

            string exePath = Path.Combine(buildDir, "Eta Helix.exe");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Play.unity" },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log("[Eta Helix] Windows x64 build succeeded: " + exePath +
                          ". Next, run MicrosoftStore/Build-MSIX.ps1 to create EtaHelix.msix.");
            }
            else
            {
                Debug.LogError("[Eta Helix] Windows x64 build failed: " + report.summary.result);
            }
        }
    }
}
