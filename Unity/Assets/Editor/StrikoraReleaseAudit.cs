#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Strikora.Localization;

namespace Strikora.Editor
{
    /// <summary>
    /// Audits the project for release-critical assets and settings.
    /// This is deliberately a blocker report, not a substitute for a real device QA pass.
    /// </summary>
    public static class StrikoraReleaseAudit
    {
        private static readonly List<string> Errors = new List<string>();
        private static readonly List<string> Warnings = new List<string>();
        private static readonly List<string> Passed = new List<string>();

        [MenuItem("STRIKORA/Release/Run Full Readiness Audit")]
        public static void RunAudit()
        {
            Errors.Clear();
            Warnings.Clear();
            Passed.Clear();

            CheckFolder("Assets/Scenes", "Legacy scene folder");
            CheckFolder("Assets/STRIKORA/Scenes", "Generated STRIKORA arena scene folder");
            CheckArenaSceneFiles();
            CheckFolder("Assets/Characters", "Character asset folder");
            CheckFolder("Assets/Animations", "Animation asset folder");
            CheckFolder("Assets/Audio", "Audio asset folder");
            CheckFolder("Assets/Environment", "Environment asset folder");
            CheckBuildScenes();
            CheckHumanoidPrefabs();
            CheckAnimationClips();
            CheckSportEnvironment();
            CheckLocalizationSource();
            CheckPackages();

            string report = BuildReport();
            string directory = "Assets/../BuildReports";
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "STRIKORA-Readiness-Audit.txt");
            File.WriteAllText(path, report);
            AssetDatabase.Refresh();

            Debug.Log(report);
            Debug.Log("STRIKORA audit report written to: " + Path.GetFullPath(path));
        }

        private static void CheckFolder(string path, string label)
        {
            if (AssetDatabase.IsValidFolder(path)) Passed.Add(label + ": folder exists");
            else Errors.Add(label + ": missing " + path);
        }


        private static void CheckArenaSceneFiles()
        {
            string[] required = {
                "Assets/STRIKORA/Scenes/STRIKORA_Football.unity",
                "Assets/STRIKORA/Scenes/STRIKORA_Basketball.unity"
            };
            foreach (string path in required)
            {
                if (File.Exists(path)) Passed.Add("Arena scene asset exists: " + path);
                else Errors.Add("Arena scene not generated yet. Run STRIKORA > Scenes > Generate Football and Basketball Foundations: " + path);
            }
        }

        private static void CheckBuildScenes()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
            if (scenes.Length == 0)
            {
                Errors.Add("No enabled scenes in File > Build Profiles / Build Settings.");
                return;
            }

            foreach (var scene in scenes)
            {
                if (string.IsNullOrWhiteSpace(scene.path) || !File.Exists(scene.path))
                    Errors.Add("Build scene missing on disk: " + scene.path);
                else
                    Passed.Add("Build scene: " + scene.path);
            }
        }

        private static void CheckHumanoidPrefabs()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Characters"))
            {
                Errors.Add("No Assets/Characters folder; import licensed realistic human athlete prefabs.");
                return;
            }

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Characters" });
            int valid = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null)
                {
                    Errors.Add("Unreadable character prefab: " + path);
                    continue;
                }

                Animator animator = prefab.GetComponentInChildren<Animator>(true);
                SkinnedMeshRenderer[] meshes = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                bool humanoid = animator != null && animator.avatar != null &&
                                animator.avatar.isValid && animator.avatar.isHuman;
                if (humanoid && meshes.Length > 0)
                {
                    valid++;
                    Passed.Add("Humanoid athlete prefab: " + path);
                }
                else
                {
                    Errors.Add("Character prefab needs a valid Humanoid Avatar and SkinnedMeshRenderer: " + path);
                }
            }

            if (valid == 0) Errors.Add("No valid humanoid athlete prefabs found. Placeholder geometry is not production character content.");
        }

        private static void CheckAnimationClips()
        {
            string[] guids = AssetDatabase.FindAssets("t:AnimationClip", new[] { "Assets/Animations", "Assets/Characters" });
            var clips = guids.Select(AssetDatabase.GUIDToAssetPath)
                .SelectMany(path => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
                .Where(clip => clip != null && !clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (clips.Length == 0) Errors.Add("No production animation clips found under Assets/Animations or Assets/Characters.");
            else Passed.Add("Animation clips discovered: " + clips.Length);
        }

        private static void CheckSportEnvironment()
        {
            string[] meshes = AssetDatabase.FindAssets("t:Mesh", new[] { "Assets/Environment" });
            string[] prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Environment" });
            if (meshes.Length + prefabs.Length == 0)
                Errors.Add("No pitch/court/stadium environment assets found under Assets/Environment.");
            else
                Passed.Add("Environment assets discovered: " + (meshes.Length + prefabs.Length));
        }

        private static void CheckLocalizationSource()
        {
            string path = "Assets/Scripts/Localization/StrikoraLocalization.cs";
            if (!File.Exists(path))
            {
                Errors.Add("Localization source missing: " + path);
                return;
            }

            string source = File.ReadAllText(path);
            string[] languages = { "French", "English", "Swahili", "Arabic", "Spanish", "Portuguese", "German", "Italian", "Turkish", "Chinese", "Japanese" };
            foreach (string language in languages)
            {
                if (source.IndexOf(language, StringComparison.OrdinalIgnoreCase) < 0)
                    Errors.Add("Localization language not found in source: " + language);
            }
            var incomplete = StrikoraLocalization.FindIncompleteTranslations();
            if (incomplete.Count == 0) Passed.Add("All localization table entries contain eleven language values.");
            else foreach (string key in incomplete) Errors.Add("Localization table entry has missing language values: " + key);
        }

        private static void CheckPackages()
        {
            const string manifest = "Packages/manifest.json";
            if (!File.Exists(manifest))
            {
                Errors.Add("Unity package manifest missing.");
                return;
            }

            string json = File.ReadAllText(manifest);
            string[] required = { "com.unity.ugui", "com.unity.inputsystem", "com.unity.test-framework" };
            foreach (string package in required)
            {
                if (json.Contains(package)) Passed.Add("Package declared: " + package);
                else Errors.Add("Required package not declared: " + package);
            }
        }

        private static string BuildReport()
        {
            var lines = new List<string>
            {
                "STRIKORA RELEASE READINESS AUDIT",
                "Generated UTC: " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                "Unity editor: " + Application.unityVersion,
                "",
                "PASS (" + Passed.Count + ")"
            };
            lines.AddRange(Passed.Select(x => "[PASS] " + x));
            lines.Add("");
            lines.Add("WARNINGS (" + Warnings.Count + ")");
            lines.AddRange(Warnings.Select(x => "[WARN] " + x));
            lines.Add("");
            lines.Add("BLOCKERS (" + Errors.Count + ")");
            lines.AddRange(Errors.Select(x => "[BLOCKER] " + x));
            lines.Add("");
            lines.Add(Errors.Count == 0
                ? "Static readiness checks passed. This does not certify gameplay, payments, platform signing or device QA."
                : "NOT READY: resolve every blocker, then compile and test on target devices.");
            return string.Join(Environment.NewLine, lines);
        }
    }
}
#endif
