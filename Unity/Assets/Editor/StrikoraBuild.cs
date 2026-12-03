#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Strikora.Editor
{
    /// <summary>Build entry points for CI or the Unity Editor. Requires a completed, audited project.</summary>
    public static class StrikoraBuild
    {
        [MenuItem("STRIKORA/Build/Android APK")]
        public static void BuildAndroid() => Build(BuildTarget.Android, "Android/STRIKORA.apk");

        [MenuItem("STRIKORA/Build/Windows 64-bit")]
        public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "Windows/STRIKORA.exe");

        [MenuItem("STRIKORA/Build/macOS")]
        public static void BuildMacOS() => Build(BuildTarget.StandaloneOSX, "macOS/STRIKORA.app");

        [MenuItem("STRIKORA/Build/Linux 64-bit")]
        public static void BuildLinux() => Build(BuildTarget.StandaloneLinux64, "Linux/STRIKORA.x86_64");

        [MenuItem("STRIKORA/Build/iOS Xcode Project (macOS only)")]
        public static void BuildIOS() => Build(BuildTarget.iOS, "iOS/STRIKORA-iOS");

        private static void Build(BuildTarget target, string relativeOutput)
        {
            var scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled && !string.IsNullOrWhiteSpace(scene.path) && File.Exists(scene.path))
                .Select(scene => scene.path).ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogError("STRIKORA build stopped: no valid enabled scenes. Assemble and add the production scenes first.");
                return;
            }

            if (target == BuildTarget.iOS && Application.platform != RuntimePlatform.OSXEditor)
            {
                Debug.LogError("STRIKORA iOS build requires Unity running on macOS with Xcode installed.");
                return;
            }

            string output = Path.GetFullPath(Path.Combine("Builds", relativeOutput));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = target,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
                Debug.Log("STRIKORA build succeeded: " + output + " (" + report.summary.totalSize + " bytes)");
            else
                Debug.LogError("STRIKORA build failed: " + report.summary.result + "; errors=" +
                               report.summary.totalErrors + "; warnings=" + report.summary.totalWarnings);
        }
    }
}
#endif
