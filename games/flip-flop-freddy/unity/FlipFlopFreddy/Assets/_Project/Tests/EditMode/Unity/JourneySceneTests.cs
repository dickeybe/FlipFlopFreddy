using FlipFlopFreddy.EditorTools;
using FlipFlopFreddy.Unity;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlipFlopFreddy.Unity.EditMode.Tests
{
    public sealed class JourneySceneTests
    {
        [Test] public void JourneySceneRetainsPrefabAndShaderReferencesAfterReload()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(JourneyPrototypeBuilder.ScenePath), Is.Not.Null);
            var prior = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.OpenScene(JourneyPrototypeBuilder.ScenePath, OpenSceneMode.Additive);
            try
            {
                var roots = scene.GetRootGameObjects();
                Assert.That(roots.Length, Is.EqualTo(1));
                var view = roots[0].GetComponent<JourneyPrototypeView>();
                Assert.That(view, Is.Not.Null);
                var serialized = new SerializedObject(view);
                Assert.That(serialized.FindProperty("freddyPrefab").objectReferenceValue,
                    Is.EqualTo(AssetDatabase.LoadAssetAtPath<GameObject>(FreddyCharacterIntegration.PrefabPath)));
                Assert.That(serialized.FindProperty("surfaceShader").objectReferenceValue, Is.Not.Null);
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
                if (prior.IsValid() && prior.isLoaded) SceneManager.SetActiveScene(prior);
            }
        }
        [Test] public void LegacyBuildSceneIsStillTheOnlyEnabledScene()
        {
            var scenes = EditorBuildSettings.scenes;
            Assert.That(scenes.Length, Is.EqualTo(1));
            Assert.That(scenes[0].path, Is.EqualTo(BuildUtility.PlayableScenePath));
            Assert.That(scenes[0].enabled, Is.True);
        }
    }
}
