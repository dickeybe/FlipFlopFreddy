using System;
using System.IO;
using FlipFlopFreddy.Unity;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlipFlopFreddy.EditorTools
{
    public static class DiscoveryPrototypeBuilder
    {
        public const string ScenePath = "Assets/Scenes/FreddyDiscovery.unity";

        [MenuItem("Flip-Flop Freddy/Discovery/Open Hidden Discovery Prototype")]
        public static void OpenPrototype()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null) CreateScene();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        /// <summary>Only generates the new scene. Never rebuilds Freddy or changes legacy build settings.</summary>
        public static void CreateScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
                throw new InvalidOperationException("Discovery scene already exists; refusing to overwrite user work.");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FreddyCharacterIntegration.PrefabPath);
            if (prefab == null) throw new InvalidOperationException("Accepted Freddy prefab is missing; no art regeneration performed.");
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit shader missing.");
            var previous = SceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(previous.path))
            {
                if (previous.isDirty) throw new InvalidOperationException("Save the untitled scene before creating the discovery prototype.");
                previous = EditorSceneManager.OpenScene(BuildUtility.PlayableScenePath, OpenSceneMode.Single);
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                var root = new GameObject("WP-0109 Hidden Discovery");
                SceneManager.MoveGameObjectToScene(root, scene);
                root.AddComponent<DiscoveryPrototypeView>().Configure(prefab, shader);
                if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new InvalidOperationException("Discovery scene save failed.");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
                if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            }
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Flip-Flop Freddy/Discovery/Build Local WebGL Prototype")]
        public static void BuildWebGL()
        {
            if (!BuildUtility.IsWebGLModuleInstalled()) throw new InvalidOperationException("WebGL module is not installed.");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null) CreateScene();
            var output = Path.Combine(BuildUtility.GetBuildsRoot(), "discovery-webgl");
            BuildUtility.EnsureContainedInBuildsRoot(output);
            var oldCompression = PlayerSettings.WebGL.compressionFormat;
            var oldFallback = PlayerSettings.WebGL.decompressionFallback;
            try
            {
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
                PlayerSettings.WebGL.decompressionFallback = true;
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath }, locationPathName = output,
                    target = BuildTarget.WebGL, options = BuildOptions.None
                });
                if (report.summary.result != BuildResult.Succeeded) throw new InvalidOperationException("Discovery WebGL build failed: " + report.summary.result);
                // Override Unity's fixed desktop canvas without changing its loader or
                // fullscreen control. Keep this reproducible on every local build.
                File.AppendAllText(Path.Combine(output, "TemplateData", "style.css"), @"
html, body { margin: 0; width: 100%; height: 100%; overflow: hidden; background: #071e29; }
#unity-container.unity-desktop, #unity-container.unity-mobile { position: absolute; left: 0; top: 0; transform: none; width: 100%; height: 100%; }
#unity-canvas { display: block; width: 100% !important; height: calc(100% - 38px) !important; }
#unity-container.unity-mobile #unity-canvas { height: 100% !important; }
#unity-footer { height: 38px; color: white; background: #071e29; }
#unity-logo-title-footer { display: none; }
");
                Debug.Log("Discovery WebGL build succeeded: " + output);
                var indexPath = Path.Combine(output, "index.html");
                var html = File.ReadAllText(indexPath);
                // Scope suppression to the game canvas; normal browser menus elsewhere remain available.
                html = html.Replace("</body>", "<script>document.getElementById('unity-canvas').addEventListener('contextmenu', function(event) { event.preventDefault(); });</script></body>");
                File.WriteAllText(indexPath, html);
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = oldCompression;
                PlayerSettings.WebGL.decompressionFallback = oldFallback;
            }
        }
    }
}
