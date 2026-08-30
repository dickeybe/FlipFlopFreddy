using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FlipFlopFreddy.EditorTools
{
    /// <summary>
    /// Deterministic build pipeline for the first playable. Produces development builds only under
    /// the repository-ignored games/flip-flop-freddy/builds/ directory. Validates that the approved
    /// playable scene is included. Fails clearly when a platform/module is unavailable. Never
    /// installs modules or commits binaries.
    /// </summary>
    public static class BuildUtility
    {
        public const string PlayableScenePath = "Assets/Scenes/FlipFlopFreddy.unity";
        public const string WindowsExecutableName = "FlipFlopFreddy.exe";

        [MenuItem("Flip-Flop Freddy/Build/Windows Development Build")]
        public static void BuildWindowsDevelopment()
        {
            var report = BuildWindows();
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Windows build failed: {report.summary.result}");
            Debug.Log($"Windows development build succeeded: {GetWindowsOutputPath()}");
        }

        [MenuItem("Flip-Flop Freddy/Build/WebGL Development Build")]
        public static void BuildWebGLDevelopment()
        {
            var report = BuildWebGL();
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"WebGL build failed: {report.summary.result}");
            Debug.Log($"WebGL development build succeeded: {GetWebGLOutputPath()}");
        }

        /// <summary>Command-line entry point for Windows development build.</summary>
        public static void BuildWindowsFromCommandLine()
        {
            try
            {
                BuildWindowsDevelopment();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        /// <summary>Command-line entry point for WebGL development build.</summary>
        public static void BuildWebGLFromCommandLine()
        {
            try
            {
                BuildWebGLDevelopment();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        public static BuildReport BuildWindows()
        {
            ValidatePlayableSceneIncluded();
            if (!IsWindowsModuleInstalled())
                throw new InvalidOperationException("Windows standalone module is not installed. Install it via Unity Hub before building.");

            var output = GetWindowsOutputPath();
            EnsureContainedInBuildsRoot(output);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var options = new BuildPlayerOptions
            {
                scenes = new[] { PlayableScenePath },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            };
            return BuildPipeline.BuildPlayer(options);
        }

        public static BuildReport BuildWebGL()
        {
            ValidatePlayableSceneIncluded();
            if (!IsWebGLModuleInstalled())
                throw new InvalidOperationException("WebGL module is not installed. Install it via Unity Hub before building, or record WebGL as blocked.");

            var output = GetWebGLOutputPath();
            EnsureContainedInBuildsRoot(output);
            Directory.CreateDirectory(output);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { PlayableScenePath },
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.Development
            };
            return BuildPipeline.BuildPlayer(options);
        }

        /// <summary>
        /// Canonical absolute builds root, resolved from the Unity project location via
        /// Application.dataPath ( Assets), not the process working directory:
        /// &lt;repo&gt;/games/flip-flop-freddy/builds. The Unity project root is
        /// &lt;repo&gt;/games/flip-flop-freddy/unity/FlipFlopFreddy, so the game folder is two
        /// levels up from the project root. No machine-specific prefix is hard-coded and the
        /// process working directory cannot affect the result.
        /// </summary>
        public static string GetBuildsRoot()
        {
            // Application.dataPath is "<project>/Assets" — get the project root first.
            var unityProjectRoot = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, ".."));
            var gameRoot = Path.GetFullPath(Path.Combine(unityProjectRoot, "..", ".."));
            return Path.Combine(gameRoot, "builds");
        }

        /// <summary>Absolute Windows executable path: &lt;builds&gt;/windows-dev/FlipFlopFreddy.exe.</summary>
        public static string GetWindowsOutputPath() =>
            Path.Combine(GetBuildsRoot(), "windows-dev", WindowsExecutableName);

        /// <summary>Absolute WebGL output directory: &lt;builds&gt;/webgl-dev.</summary>
        public static string GetWebGLOutputPath() =>
            Path.Combine(GetBuildsRoot(), "webgl-dev");

        /// <summary>
        /// Containment check: proves the given absolute output path stays inside the resolved
        /// builds root. Throws otherwise.
        /// </summary>
        public static void EnsureContainedInBuildsRoot(string absoluteOutputPath)
        {
            var root = Path.GetFullPath(GetBuildsRoot());
            var output = Path.GetFullPath(absoluteOutputPath);
            var rootWithSeparator = root.EndsWith(Path.DirectorySeparatorChar.ToString())
                ? root
                : root + Path.DirectorySeparatorChar;

            if (!output.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Build output '{output}' escapes the builds root '{root}'. Outputs must stay inside the ignored builds directory.");
        }

        /// <summary>
        /// Validates that the approved playable scene is present and enabled in EditorBuildSettings.
        /// Fails clearly if the build would use the wrong scene.
        /// </summary>
        public static void ValidatePlayableSceneIncluded()
        {
            var scenes = EditorBuildSettings.scenes;
            var found = false;
            foreach (var scene in scenes)
            {
                if (scene.enabled && scene.path == PlayableScenePath)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
                throw new InvalidOperationException(
                    $"Approved playable scene '{PlayableScenePath}' is not enabled in EditorBuildSettings. " +
                    "Add/enable it before building so the build does not use the wrong scene.");
        }

        /// <summary>True when the Windows standalone module is installed.</summary>
        public static bool IsWindowsModuleInstalled() =>
            BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);

        /// <summary>True when the WebGL module is installed.</summary>
        public static bool IsWebGLModuleInstalled() =>
            BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL);
    }
}
