#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Strikora.Editor
{
    /// <summary>CI entry point for Android, iOS and desktop builds after scenes and assets are ready.</summary>
    public static class StrikoraBuildAutomation
    {
        private static readonly string[] RequiredScenes =
        {
            "Assets/STRIKORA/Scenes/STRIKORA_Football.unity",
            "Assets/STRIKORA/Scenes/STRIKORA_Basketball.unity"
        };

        public static void BuildFromCI()
        {
            string requested = Environment.GetEnvironmentVariable("STRIKORA_BUILD_TARGET");
            string output = Environment.GetEnvironmentVariable("STRIKORA_BUILD_OUTPUT");
            if (string.IsNullOrWhiteSpace(requested))
                throw new BuildFailedException("STRIKORA_BUILD_TARGET environment variable is required.");
            if (string.IsNullOrWhiteSpace(output))
                throw new BuildFailedException("STRIKORA_BUILD_OUTPUT environment variable is required.");

            bool missingArenaScene = RequiredScenes.Any(scene =>
                !File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "..", scene))));
            if (missingArenaScene)
            {
                Debug.Log("STRIKORA CI: arena scenes missing; generating the football and basketball foundations.");
                StrikoraArenaSceneBuilder.GenerateBoth();
            }

            foreach (string scene in RequiredScenes)
            {
                string absoluteScene = Path.GetFullPath(Path.Combine(Application.dataPath, "..", scene));
                if (!File.Exists(absoluteScene))
                    throw new BuildFailedException("Arena scene generation did not create: " + scene);
            }

            BuildTarget target;
            BuildTargetGroup group;
            switch (requested.Trim().ToLowerInvariant())
            {
                case "android":
                case "android-apk":
                case "android-aab":
                    target = BuildTarget.Android;
                    group = BuildTargetGroup.Android;
                    break;
                case "windows":
                    target = BuildTarget.StandaloneWindows64;
                    group = BuildTargetGroup.Standalone;
                    break;
                case "linux":
                    target = BuildTarget.StandaloneLinux64;
                    group = BuildTargetGroup.Standalone;
                    break;
                case "macos":
                    target = BuildTarget.StandaloneOSX;
                    group = BuildTargetGroup.Standalone;
                    break;
                case "ios":
                    target = BuildTarget.iOS;
                    group = BuildTargetGroup.iOS;
                    break;
                default:
                    throw new BuildFailedException("Unsupported STRIKORA_BUILD_TARGET: " + requested);
            }

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(group, target))
                throw new BuildFailedException("Unity could not switch to build target: " + target);

            EditorBuildSettings.scenes = RequiredScenes
                .Select(scene => new EditorBuildSettingsScene(scene, true)).ToArray();

            bool previousBundleSetting = EditorUserBuildSettings.buildAppBundle;
            try
            {
                EditorUserBuildSettings.buildAppBundle =
                    requested.Equals("android-aab", StringComparison.OrdinalIgnoreCase);

                string absoluteOutput = Path.GetFullPath(Path.Combine(Application.dataPath, "..", output));
                string directory = Path.GetDirectoryName(absoluteOutput);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    scenes = RequiredScenes,
                    locationPathName = absoluteOutput,
                    target = target,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                if (report.summary.result != BuildResult.Succeeded)
                    throw new BuildFailedException("STRIKORA build failed: " + report.summary.result +
                        " (" + report.summary.totalErrors + " errors). See Unity build log.");

                Debug.Log("STRIKORA build succeeded: " + absoluteOutput +
                    " | size: " + report.summary.totalSize + " bytes");
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = previousBundleSetting;
            }
        }
    }
}
#endif
