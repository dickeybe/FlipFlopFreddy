using FlipFlopFreddy.EditorTools;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FlipFlopFreddy.Unity.EditMode.Tests
{
    public sealed class SceneBuilderValidationTests
    {
        [Test]
        public void SceneBuilder_CreatesValidScene()
        {
            // Build the scene
            SceneBuilder.BuildScene();

            // Load and validate
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/FlipFlopFreddy.unity");
            Assert.That(scene.IsValid(), Is.True);

            // Verify required components exist
            var bootstrapper = Object.FindObjectOfType<GameBootstrapper>();
            Assert.That(bootstrapper, Is.Not.Null, "GameBootstrapper must exist in scene");

            var boardView = Object.FindObjectOfType<BoardView>();
            Assert.That(boardView, Is.Not.Null, "BoardView must exist in scene");

            var hudView = Object.FindObjectOfType<HudView>();
            Assert.That(hudView, Is.Not.Null, "HudView must exist in scene");

            var presenter = Object.FindObjectOfType<PuzzlePresenter>();
            Assert.That(presenter, Is.Not.Null, "PuzzlePresenter must exist in scene");

            var freddyView = Object.FindObjectOfType<FreddyView>();
            Assert.That(freddyView, Is.Not.Null, "FreddyView must exist in scene");

            var reactionPlayer = Object.FindObjectOfType<ReactionSequencePlayer>();
            Assert.That(reactionPlayer, Is.Not.Null, "ReactionSequencePlayer must exist in scene");

            var canvas = Object.FindObjectOfType<Canvas>();
            Assert.That(canvas, Is.Not.Null, "Canvas must exist in scene");

            var eventSystem = Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
            Assert.That(eventSystem, Is.Not.Null, "EventSystem must exist in scene");
        }

        [Test]
        public void SceneBuilder_SerializedReferences_SurviveReload()
        {
            // Build and save
            SceneBuilder.BuildScene();
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/FlipFlopFreddy.unity");
            EditorSceneManager.CloseScene(scene, true);

            // Reopen
            scene = EditorSceneManager.OpenScene("Assets/Scenes/FlipFlopFreddy.unity");
            Assert.That(scene.IsValid(), Is.True);

            // Verify GameBootstrapper's serialized references
            var bootstrapper = Object.FindObjectOfType<GameBootstrapper>();
            Assert.That(bootstrapper, Is.Not.Null);

            var so = new SerializedObject(bootstrapper);
            Assert.That(so.FindProperty("levelJson").objectReferenceValue, Is.Not.Null, "levelJson must be assigned");
            Assert.That(so.FindProperty("panelPrefab").objectReferenceValue, Is.Not.Null, "panelPrefab must be assigned");
            Assert.That(so.FindProperty("panelContainer").objectReferenceValue, Is.Not.Null, "panelContainer must be assigned");
            Assert.That(so.FindProperty("boardView").objectReferenceValue, Is.Not.Null, "boardView must be assigned");
            Assert.That(so.FindProperty("hudView").objectReferenceValue, Is.Not.Null, "hudView must be assigned");
            Assert.That(so.FindProperty("puzzlePresenter").objectReferenceValue, Is.Not.Null, "puzzlePresenter must be assigned");
            Assert.That(so.FindProperty("freddyView").objectReferenceValue, Is.Not.Null, "freddyView must be assigned");
            Assert.That(so.FindProperty("reactionPlayer").objectReferenceValue, Is.Not.Null, "reactionPlayer must be assigned");

            // Verify level TextAsset is the approved asset
            var levelJson = so.FindProperty("levelJson").objectReferenceValue as TextAsset;
            Assert.That(levelJson, Is.Not.Null);
            Assert.That(levelJson.name, Is.EqualTo("first-flip-001"));

            // Verify PanelView prefab configuration survived serialization
            var panelPrefab = AssetDatabase.LoadAssetAtPath<PanelView>("Assets/_Project/Presentation/PanelView.prefab");
            Assert.That(panelPrefab, Is.Not.Null, "PanelView prefab must exist");
            Assert.That(panelPrefab.IsConfigured, Is.True, "PanelView prefab must have Image, Text, and Button configured");

            // Verify HudView references survived scene reload
            var hudView = Object.FindObjectOfType<HudView>();
            Assert.That(hudView, Is.Not.Null);
            Assert.That(hudView.IsConfigured, Is.True, "HudView must have all references configured");

            // Verify FreddyView references survived scene reload
            var freddyView = Object.FindObjectOfType<FreddyView>();
            Assert.That(freddyView, Is.Not.Null);
            Assert.That(freddyView.IsConfigured, Is.True, "FreddyView must have body/label references configured");
            Assert.That(freddyView.CurrentReaction, Is.EqualTo(FreddyReaction.Idle), "FreddyView must start Idle");
            Assert.That(freddyView.IsKeyPropVisible, Is.False, "Key prop must start hidden");

            // Verify ReactionSequencePlayer serialized Freddy reference survived reload
            var reactionPlayer = Object.FindObjectOfType<ReactionSequencePlayer>();
            Assert.That(reactionPlayer, Is.Not.Null);
            var playerSo = new SerializedObject(reactionPlayer);
            Assert.That(playerSo.FindProperty("freddyView").objectReferenceValue, Is.Not.Null,
                "ReactionSequencePlayer.freddyView must be assigned and survive reload");
        }
    }
}
