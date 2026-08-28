using System;
using FlipFlopFreddy.EditorTools;
using FlipFlopFreddy.Unity;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

namespace FlipFlopFreddy.Unity.EditMode.Tests
{
    /// <summary>
    /// EditMode coverage for the corrected Freddy character integration (WP-0107).
    /// Asset-presence and mapping tests run without executing the integration menu command.
    /// </summary>
    public sealed class FreddyCharacterIntegrationTests
    {
        [Test]
        public void CorrectedModel_Exists()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(FreddyCharacterIntegration.ModelPath);
            Assert.That(model, Is.Not.Null,
                $"Corrected Freddy model must exist at {FreddyCharacterIntegration.ModelPath}");
        }

        [Test]
        public void CorrectedModel_ContainsExactlyNineExpectedClips()
        {
            // Do not assume AssetDatabase returns unprefixed names: normalize each imported clip
            // by its suffix after the final '|' and validate the logical set.
            var logical = new System.Collections.Generic.Dictionary<string, int>();
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(FreddyCharacterIntegration.ModelPath))
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                {
                    var name = FreddyCharacterIntegration.NormalizeClipName(clip.name);
                    logical[name] = logical.TryGetValue(name, out var n) ? n + 1 : 1;
                }
            }

            Assert.That(logical.Count, Is.EqualTo(9), "Corrected FBX must resolve to exactly nine logical clips.");
            foreach (var expected in FreddyCharacterIntegration.ClipNames)
            {
                Assert.That(logical.ContainsKey(expected), Is.True, $"Missing logical clip '{expected}'.");
                Assert.That(logical[expected], Is.EqualTo(1), $"Exactly one imported clip must resolve to '{expected}'.");
            }
        }

        [Test]
        public void NormalizeClipName_PrefixedAndUnprefixed_ResolveToLogicalName()
        {
            Assert.That(FreddyCharacterIntegration.NormalizeClipName("Freddy_Idle"), Is.EqualTo("Freddy_Idle"));
            Assert.That(FreddyCharacterIntegration.NormalizeClipName("Freddy_Rig|Freddy_Idle"), Is.EqualTo("Freddy_Idle"));
            Assert.That(FreddyCharacterIntegration.NormalizeClipName("Freddy_Rig|Freddy_Anticipation"), Is.EqualTo("Freddy_Anticipation"));
            Assert.That(FreddyCharacterIntegration.NormalizeClipName("Freddy_Rig|Freddy_Empty"), Is.EqualTo("Freddy_Empty"));
            Assert.That(FreddyCharacterIntegration.NormalizeClipName("Armature|Freddy_Win"), Is.EqualTo("Freddy_Win"));
            Assert.That(FreddyCharacterIntegration.NormalizeClipName("A|B|Freddy_Loss"), Is.EqualTo("Freddy_Loss"),
                "Suffix after the final '|' is used.");
        }

        [Test]
        public void ValidateModelAndClips_ResolvesPrefixedOrUnprefixedClips()
        {
            // Whatever prefixing Unity applied at import, validation must succeed and key the
            // clips by logical name.
            var clips = FreddyCharacterIntegration.ValidateModelAndClips();
            Assert.That(clips.Count, Is.EqualTo(9));
            foreach (var expected in FreddyCharacterIntegration.ClipNames)
                Assert.That(clips.ContainsKey(expected), Is.True, $"Logical clip '{expected}' must resolve.");
        }

        [Test]
        public void IntegratedPrefab_Exists()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FreddyCharacterIntegration.PrefabPath);
            Assert.That(prefab, Is.Not.Null,
                $"Integrated prefab must exist at {FreddyCharacterIntegration.PrefabPath}. " +
                "Run the integration menu command first if this fails before integration.");
        }

        [Test]
        public void IntegratedPrefab_HasAnimatorWithControllerAndNineStates()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FreddyCharacterIntegration.PrefabPath);
            Assert.That(prefab, Is.Not.Null);

            var animator = prefab.GetComponent<Animator>();
            Assert.That(animator, Is.Not.Null, "Integrated prefab must have an Animator.");

            var controller = animator.runtimeAnimatorController as AnimatorController;
            Assert.That(controller, Is.Not.Null, "Animator must use the generated Animator Controller.");

            var stateCount = 0;
            foreach (var layer in controller.layers)
                foreach (var child in layer.stateMachine.states)
                    stateCount++;

            Assert.That(stateCount, Is.EqualTo(9), "Animator Controller must contain exactly nine mapped states.");
        }

        [Test]
        public void AnimationMapping_EveryReactionHasAState()
        {
            foreach (FreddyReaction reaction in Enum.GetValues(typeof(FreddyReaction)))
            {
                var state = FreddyView.AnimationStateFor(reaction);
                Assert.That(state, Is.Not.Null.And.Not.Empty, $"Reaction {reaction} must map to an animation state.");
                Assert.That(Array.IndexOf(FreddyCharacterIntegration.ClipNames, state), Is.GreaterThanOrEqualTo(0),
                    $"Mapped state '{state}' for {reaction} must be one of the nine FBX clips.");
            }
        }

        [Test]
        public void AnimationMapping_MatchesRequiredTable()
        {
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.Idle), Is.EqualTo("Freddy_Idle"));
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.FlipAnticipation), Is.EqualTo("Freddy_Anticipation"));
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.EmptyReaction), Is.EqualTo("Freddy_Empty"));
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.ExtraFlipReaction), Is.EqualTo("Freddy_ExtraFlip"));
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.KeyReaction), Is.EqualTo("Freddy_Key"));
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.LockedExitReaction), Is.EqualTo("Freddy_Locked"));
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.ExitUnlockedReaction), Is.EqualTo("Freddy_Unlocked"));
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.WinCelebration), Is.EqualTo("Freddy_Win"));
            Assert.That(FreddyView.AnimationStateFor(FreddyReaction.LossReaction), Is.EqualTo("Freddy_Loss"));
        }

        [Test]
        public void Fallback_WithoutAnimatedCharacter_PlaceholderBehaviorRemainsValid()
        {
            var root = new GameObject("FallbackFreddy");
            try
            {
                var bodyGo = new GameObject("Body");
                bodyGo.transform.SetParent(root.transform, false);
                bodyGo.AddComponent<RectTransform>();
                var image = bodyGo.AddComponent<Image>();

                var labelGo = new GameObject("Label");
                labelGo.transform.SetParent(root.transform, false);
                labelGo.AddComponent<RectTransform>();
                var label = labelGo.AddComponent<Text>();

                var view = root.AddComponent<FreddyView>();
                view.Configure(image, label);

                Assert.That(view.HasAnimatedCharacter, Is.False, "No animated character configured.");

                foreach (FreddyReaction reaction in Enum.GetValues(typeof(FreddyReaction)))
                {
                    view.ShowReaction(reaction);
                    Assert.That(view.CurrentReaction, Is.EqualTo(reaction));
                }

                view.ResetToIdle();
                Assert.That(view.CurrentReaction, Is.EqualTo(FreddyReaction.Idle));
                Assert.That(view.IsKeyPropVisible, Is.False);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ConfigureAnimatedCharacter_NullClearsAnimatedCharacter()
        {
            var root = new GameObject("ClearAnimFreddy");
            try
            {
                var bodyGo = new GameObject("Body");
                bodyGo.transform.SetParent(root.transform, false);
                bodyGo.AddComponent<RectTransform>();
                var image = bodyGo.AddComponent<Image>();

                var labelGo = new GameObject("Label");
                labelGo.transform.SetParent(root.transform, false);
                labelGo.AddComponent<RectTransform>();
                var label = labelGo.AddComponent<Text>();

                var view = root.AddComponent<FreddyView>();
                view.Configure(image, label);

                var animGo = new GameObject("Anim");
                animGo.transform.SetParent(root.transform, false);
                var animator = animGo.AddComponent<Animator>();

                view.ConfigureAnimatedCharacter(animator, animGo);
                Assert.That(view.HasAnimatedCharacter, Is.True);

                view.ConfigureAnimatedCharacter(null);
                Assert.That(view.HasAnimatedCharacter, Is.False, "Null animator clears the animated character.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }
    }
}
