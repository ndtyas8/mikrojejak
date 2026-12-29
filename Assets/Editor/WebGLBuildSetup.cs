using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Video;

namespace GameCore.Editor
{
    /// <summary>
    /// Strips embedded VideoClip references from VideoPlayer prefab and scenes during WebGL builds
    /// so large .mp4 VideoClips are not bundled into the WebGL .data file, then restores them afterward.
    /// </summary>
    [InitializeOnLoad]
    public class WebGLVideoStripper : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        const string BackupDir = "Temp/WebGLVideoBackup";
        const string VideoPrefabPath = "Assets/Prefabs/VideoPlayer.prefab";

        static readonly string[] TargetFiles =
        {
            VideoPrefabPath,
            "Assets/Scenes/Anim1/Anim1.unity",
            "Assets/Scenes/Anim2/Anim2.unity",
            "Assets/Scenes/Anim3/Anim3.unity"
        };

        public int callbackOrder => -100;

        static WebGLVideoStripper()
        {
            EditorApplication.delayCall += RestoreBackupIfExists;
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.WebGL)
                return;

            BackupTargetFiles();
            StripVideoClips();
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.WebGL)
                return;

            RestoreBackupIfExists();
        }

        [MenuItem("MikroJejak/Build WebGL (Demo)")]
        public static void BuildWebGLMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            BuildWebGLToPath("Builds/WebGL");
        }

        public static void BuildWebGLBatch()
        {
            var outputPath = GetCommandLineArg("-buildOutput") ?? "Builds/WebGL";
            var report = BuildWebGLToPath(outputPath);
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        public static BuildReport BuildWebGLToPath(string outputPath)
        {
            EnsureWebGLPlayerSettings();

            var scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            try
            {
                return BuildPipeline.BuildPlayer(options);
            }
            finally
            {
                RestoreBackupIfExists();
            }
        }

        static void EnsureWebGLPlayerSettings()
        {
            PlayerSettings.WebGL.template = "PROJECT:MikroJejakMobile";
            PlayerSettings.defaultWebScreenWidth = 450;
            PlayerSettings.defaultWebScreenHeight = 975;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
        }

        static void BackupTargetFiles()
        {
            if (Directory.Exists(BackupDir))
                Directory.Delete(BackupDir, true);

            Directory.CreateDirectory(BackupDir);
            foreach (var assetPath in TargetFiles)
            {
                if (!File.Exists(assetPath)) continue;
                var dest = Path.Combine(BackupDir, assetPath);
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                File.Copy(assetPath, dest, true);
            }
        }

        static void StripVideoClips()
        {
            if (File.Exists(VideoPrefabPath))
            {
                var prefabRoot = PrefabUtility.LoadPrefabContents(VideoPrefabPath);
                try
                {
                    foreach (var vp in prefabRoot.GetComponentsInChildren<VideoPlayer>(true))
                    {
                        vp.clip = null;
                    }
                    PrefabUtility.SaveAsPrefabAsset(prefabRoot, VideoPrefabPath);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(prefabRoot);
                }
            }

            var prevSetup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                foreach (var scenePath in TargetFiles.Skip(1))
                {
                    if (!File.Exists(scenePath)) continue;
                    var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    var modified = false;
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        foreach (var vp in root.GetComponentsInChildren<VideoPlayer>(true))
                        {
                            if (vp.clip != null)
                            {
                                vp.clip = null;
                                PrefabUtility.RecordPrefabInstancePropertyModifications(vp);
                                modified = true;
                            }
                        }
                    }

                    if (modified)
                    {
                        EditorSceneManager.MarkSceneDirty(scene);
                        EditorSceneManager.SaveScene(scene);
                    }
                }
            }
            finally
            {
                if (prevSetup != null && prevSetup.Length > 0)
                {
                    EditorSceneManager.RestoreSceneManagerSetup(prevSetup);
                }
            }

            AssetDatabase.SaveAssets();
        }

        static void RestoreBackupIfExists()
        {
            if (!Directory.Exists(BackupDir))
                return;

            var restoredAny = false;
            foreach (var assetPath in TargetFiles)
            {
                var backupFile = Path.Combine(BackupDir, assetPath);
                if (File.Exists(backupFile))
                {
                    File.Copy(backupFile, assetPath, true);
                    restoredAny = true;
                }
            }

            Directory.Delete(BackupDir, true);

            if (restoredAny)
            {
                AssetDatabase.Refresh();
            }
        }

        static string GetCommandLineArg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                    return args[i + 1];
            }
            return null;
        }
    }
}
