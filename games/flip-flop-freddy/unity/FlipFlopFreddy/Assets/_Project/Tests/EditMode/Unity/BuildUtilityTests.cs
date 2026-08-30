using System.IO;
using FlipFlopFreddy.EditorTools;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FlipFlopFreddy.Unity.EditMode.Tests
{
    /// <summary>
    /// EditMode coverage for the deterministic build pipeline and standalone usability additions.
    /// Validates scene-inclusion checking, canonical path resolution, containment, and quit-control
    /// safe behavior without running builds. Tests that touch EditorBuildSettings always restore
    /// the complete original scene list.
    /// </summary>
    public sealed class BuildUtilityTests
    {
        [Test]
        public void ValidatePlayableSceneIncluded_PassesWhenSceneEnabled()
        {
            var original = EditorBuildSettings.scenes;
            try
            {
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BuildUtility.PlayableScenePath, true) };
                Assert.DoesNotThrow(() => BuildUtility.ValidatePlayableSceneIncluded(),
                    "Playable scene must validate when enabled.");
            }
            finally
            {
                EditorBuildSettings.scenes = original;
            }
        }

        [Test]
        public void ValidatePlayableSceneIncluded_FailsClearlyWhenSceneMissingOrDisabled()
        {
            var original = EditorBuildSettings.scenes;
            try
            {
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true) };
                var ex = Assert.Throws<System.InvalidOperationException>(() => BuildUtility.ValidatePlayableSceneIncluded());
                Assert.That(ex.Message, Does.Contain(BuildUtility.PlayableScenePath),
                    "Failure must name the approved playable scene.");
            }
            finally
            {
                EditorBuildSettings.scenes = original;
            }
        }

        [Test]
        public void CommittedBuildSettings_ContainExactlyApprovedEnabledPlayableScene()
        {
            // Side-effect-free: reads the committed EditorBuildSettings and asserts the approved
            // playable scene is the only enabled scene. Does not modify settings.
            var scenes = EditorBuildSettings.scenes;
            var enabledCount = 0;
            string enabledPath = null;
            foreach (var scene in scenes)
            {
                if (scene.enabled)
                {
                    enabledCount++;
                    enabledPath = scene.path;
                }
            }

            Assert.That(enabledCount, Is.EqualTo(1), "Exactly one scene must be enabled in committed Build Settings.");
            Assert.That(enabledPath, Is.EqualTo(BuildUtility.PlayableScenePath),
                "The enabled scene must be the approved playable scene.");
        }

        [Test]
        public void BuildsRoot_ResolvesExactlyBeneathGameFolder_WithoutDuplicatedSegment()
        {
            var root = BuildUtility.GetBuildsRoot();
            var normalized = root.Replace('\\', '/');

            Assert.That(normalized, Does.EndWith("games/flip-flop-freddy/builds"),
                "Builds root must resolve exactly to <repo>/games/flip-flop-freddy/builds.");
            Assert.That(normalized, Does.Not.Contain("games/flip-flop-freddy/games/flip-flop-freddy"),
                "The game path segment must not be duplicated.");
            Assert.That(Path.IsPathRooted(root), Is.True, "Builds root must be absolute.");
        }

        [Test]
        public void BuildsRoot_DoesNotDependOnProcessWorkingDirectory()
        {
            var expected = BuildUtility.GetBuildsRoot();
            var originalCwd = Directory.GetCurrentDirectory();
            try
            {
                // Change the process working directory to an unrelated location; the builds root
                // must remain identical because it derives from Application.dataPath.
                Directory.SetCurrentDirectory(Path.GetTempPath());
                var afterChange = BuildUtility.GetBuildsRoot();
                Assert.That(afterChange, Is.EqualTo(expected),
                    "Builds root must not change when the process working directory changes.");
            }
            finally
            {
                Directory.SetCurrentDirectory(originalCwd);
            }
        }

        [Test]
        public void WindowsOutput_ResolvesExactlyBeneathBuildsRoot_WithExecutableName()
        {
            var output = BuildUtility.GetWindowsOutputPath().Replace('\\', '/');
            Assert.That(output, Does.EndWith("games/flip-flop-freddy/builds/windows-dev/" + BuildUtility.WindowsExecutableName));
            Assert.That(BuildUtility.WindowsExecutableName, Is.EqualTo("FlipFlopFreddy.exe"));
            Assert.DoesNotThrow(() => BuildUtility.EnsureContainedInBuildsRoot(BuildUtility.GetWindowsOutputPath()));
        }

        [Test]
        public void WebGLOutput_ResolvesExactlyBeneathBuildsRoot()
        {
            var output = BuildUtility.GetWebGLOutputPath().Replace('\\', '/');
            Assert.That(output, Does.EndWith("games/flip-flop-freddy/builds/webgl-dev"));
            Assert.DoesNotThrow(() => BuildUtility.EnsureContainedInBuildsRoot(BuildUtility.GetWebGLOutputPath()));
        }

        [Test]
        public void EnsureContainedInBuildsRoot_RejectsEscapingPath()
        {
            var outside = Path.GetFullPath(Path.Combine(BuildUtility.GetBuildsRoot(), "..", "outside"));
            Assert.Throws<System.InvalidOperationException>(() => BuildUtility.EnsureContainedInBuildsRoot(outside),
                "Outputs escaping the builds root must be rejected.");
        }

        [Test]
        public void QuitControl_Quit_IsSafeNoOpInEditor()
        {
            var go = new GameObject("QuitControlTest");
            try
            {
                var control = go.AddComponent<QuitControl>();
                Assert.DoesNotThrow(() => control.Quit());
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
