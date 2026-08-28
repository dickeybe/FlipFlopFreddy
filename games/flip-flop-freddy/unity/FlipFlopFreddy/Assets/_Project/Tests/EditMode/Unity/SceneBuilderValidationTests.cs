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

            var freddy3d = GameObject.Find("Freddy3D");
            Assert.That(freddy3d, Is.Not.Null, "Freddy3D must exist in the generated scene");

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

            // Freddy3D exists exactly once, using the corrected prefab at the recorded placement
            var freddy3dObjects = Object.FindObjectsOfType<Animator>();
            var freddy3dCount = 0;
            Animator freddyAnimator = null;
            foreach (var anim in freddy3dObjects)
            {
                if (anim.gameObject.name == "Freddy3D")
                {
                    freddy3dCount++;
                    freddyAnimator = anim;
                }
            }
            Assert.That(freddy3dCount, Is.EqualTo(1), "Freddy3D must exist exactly once in the generated scene.");
            Assert.That(freddyAnimator, Is.Not.Null);

            var freddy3d = freddyAnimator.gameObject;
            Assert.That(freddy3d.transform.position, Is.EqualTo(new Vector3(6.5f, -3.65f, 5f)),
                "Freddy3D must use the recorded initial position.");
            Assert.That(freddy3d.transform.eulerAngles.y, Is.EqualTo(180f),
                "Freddy3D must use the recorded initial Y rotation.");
            Assert.That(freddy3d.transform.localScale, Is.EqualTo(Vector3.one * 1.35f),
                "Freddy3D must use the recorded initial uniform scale.");

            // FreddyView animated character connected and serialized references survive reload
            Assert.That(freddyView.HasAnimatedCharacter, Is.True,
                "FreddyView must have the animated character configured after scene generation.");
            var freddyViewSo = new SerializedObject(freddyView);
            Assert.That(freddyViewSo.FindProperty("freddyAnimator").objectReferenceValue, Is.Not.Null,
                "FreddyView.freddyAnimator must be serialized and survive reload.");
            Assert.That(freddyViewSo.FindProperty("freddyModelRoot").objectReferenceValue, Is.Not.Null,
                "FreddyView.freddyModelRoot must be serialized and survive reload.");

            // Legacy body Image disabled but retained as fallback
            var bodyProp = freddyViewSo.FindProperty("bodyImage");
            Assert.That(bodyProp.objectReferenceValue, Is.Not.Null, "Legacy body image reference retained.");
            var bodyImage = bodyProp.objectReferenceValue as UnityEngine.UI.Image;
            Assert.That(bodyImage, Is.Not.Null);
            Assert.That(bodyImage.enabled, Is.False, "Legacy colored body Image must be disabled; fallback references retained.");

            // Generated Animator Controller contains the nine required logical states
            var controller = freddyAnimator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
            Assert.That(controller, Is.Not.Null, "Freddy3D Animator must use the generated Animator Controller.");
            var stateNames = new System.Collections.Generic.HashSet<string>();
            foreach (var layer in controller.layers)
                foreach (var child in layer.stateMachine.states)
                    stateNames.Add(child.state.name);
            foreach (var expected in FreddyCharacterIntegration.ClipNames)
                Assert.That(stateNames.Contains(expected), Is.True,
                    $"Animator Controller must contain logical state '{expected}'.");
        }
    }
}
