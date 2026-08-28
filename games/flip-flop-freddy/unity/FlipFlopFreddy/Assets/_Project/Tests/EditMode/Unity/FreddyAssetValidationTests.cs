using System;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FlipFlopFreddy.Unity.Tests
{
    public sealed class FreddyAssetValidationTests
    {
        private const string ModelPath = "Assets/_Project/Art/Characters/Freddy/Models/Unity/Freddy_Rigged.fbx";
        private const string PrefabPath = "Assets/_Project/Art/Characters/Freddy/Prefabs/Freddy_Rigged.prefab";

        [Test]
        public void RiggedFreddy_HasValidHumanoidAvatarSkinnedMeshAndReactionClips()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.That(prefab, Is.Not.Null);

            var animator = prefab.GetComponent<Animator>();
            Assert.That(animator, Is.Not.Null);
            Assert.That(animator.avatar, Is.Not.Null);
            Assert.That(animator.avatar.isValid, Is.True);
            Assert.That(animator.avatar.isHuman, Is.True);
            Assert.That(prefab.GetComponentInChildren<SkinnedMeshRenderer>(true), Is.Not.Null);

            var clipCount = 0;
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(ModelPath))
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                    clipCount++;

            Assert.That(clipCount, Is.EqualTo(9));
        }
    }
}
