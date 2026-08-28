using System;
using System.Collections.Generic;
using FlipFlopFreddy.Unity;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FlipFlopFreddy.EditorTools
{
    /// <summary>
    /// Integrates the corrected colored Freddy model into the playable scene.
    /// Validates the FBX and its nine clips, builds a reusable Animator Controller and prefab,
    /// adds/replaces only the generated scene object "Freddy3D", connects it to the existing
    /// FreddyView, and disables only the old colored placeholder body image (fallback retained).
    /// Does not reconstruct or overwrite unrelated scene content.
    /// </summary>
    public static class FreddyCharacterIntegration
    {
        public const string ModelPath = "Assets/_Project/Art/Characters/Freddy/Models/Unity/Freddy_SelectedPlaceholder_UnityCorrected.fbx";
        public const string ControllerPath = "Assets/_Project/Art/Characters/Freddy/Animation/Freddy_SelectedPlaceholder.controller";
        public const string PrefabPath = "Assets/_Project/Art/Characters/Freddy/Prefabs/Freddy_SelectedPlaceholder.prefab";
        public const string ScenePath = "Assets/Scenes/FlipFlopFreddy.unity";
        public const string SceneObjectName = "Freddy3D";

        // Initial reversible placement for visual review — not final art direction.
        public static readonly Vector3 InitialPosition = new Vector3(6.5f, -3.65f, 5f);
        public const float InitialYRotation = 180f;
        public const float InitialUniformScale = 1.35f;

        /// <summary>
        /// Logical Animator state names — exactly these nine, regardless of FBX clip prefixes.
        /// </summary>
        public static readonly string[] ClipNames =
        {
            "Freddy_Idle", "Freddy_Anticipation", "Freddy_Empty", "Freddy_ExtraFlip",
            "Freddy_Key", "Freddy_Locked", "Freddy_Unlocked", "Freddy_Win", "Freddy_Loss"
        };

        /// <summary>
        /// Normalizes an imported clip name to its logical name: the suffix after the final '|'.
        /// Both "Freddy_Idle" and "Freddy_Rig|Freddy_Idle" resolve to "Freddy_Idle".
        /// </summary>
        public static string NormalizeClipName(string importedName)
        {
            if (string.IsNullOrEmpty(importedName)) return importedName;
            var pipe = importedName.LastIndexOf('|');
            return pipe >= 0 ? importedName.Substring(pipe + 1) : importedName;
        }

        [MenuItem("Flip-Flop Freddy/Art/Integrate Corrected Freddy Character")]
        public static void Integrate()
        {
            var prefab = EnsureAssets();

            var scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // Integrate into the now-open scene. The scene remains open afterward — no
            // close-last-loaded-scene behavior. The manual menu path owns marking/saving here;
            // IntegrateIntoOpenScene deliberately does not save because SceneBuilder owns that
            // lifecycle when it calls the same method during scene generation.
            IntegrateIntoOpenScene(prefab, scene);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"Freddy character integration complete: {PrefabPath} -> {ScenePath} ({SceneObjectName})");
        }

        /// <summary>
        /// Validates the corrected FBX and its nine clips, then creates/updates the reusable
        /// Animator Controller and prefab. Returns the prefab. Reused by SceneBuilder so scene
        /// generation and manual integration share one asset pipeline.
        /// </summary>
        public static GameObject EnsureAssets()
        {
            var clips = ValidateModelAndClips();
            var controller = CreateOrUpdateController(clips);
            return CreateOrUpdatePrefab(controller);
        }

        /// <summary>
        /// Adds or replaces only the generated scene object Freddy3D inside an already-open scene,
        /// connects its Animator to the scene's FreddyView, and disables only the old colored
        /// placeholder body image (fallback references retained). Does not open, close, rebuild,
        /// or save any scene; callers manage scene lifecycle.
        /// </summary>
        public static void IntegrateIntoOpenScene(GameObject prefab, Scene scene)
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            if (!scene.IsValid()) throw new InvalidOperationException("Target scene is not valid.");

            // Add or replace only the generated scene object named Freddy3D.
            var existing = GameObject.Find(SceneObjectName);
            if (existing != null)
                UnityEngine.Object.DestroyImmediate(existing);

            var freddy3d = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            freddy3d.name = SceneObjectName;
            freddy3d.transform.position = InitialPosition;
            freddy3d.transform.rotation = Quaternion.Euler(0f, InitialYRotation, 0f);
            freddy3d.transform.localScale = Vector3.one * InitialUniformScale;

            var animator = freddy3d.GetComponent<Animator>();
            if (animator == null)
                throw new InvalidOperationException("Freddy3D prefab instance has no Animator.");

            // Connect the Animator to the existing FreddyView; disable only the old colored
            // placeholder body image while retaining all fallback references.
            var freddyView = UnityEngine.Object.FindObjectOfType<FreddyView>();
            if (freddyView == null)
                throw new InvalidOperationException("No FreddyView found in the target scene.");

            freddyView.ConfigureAnimatedCharacter(animator, freddy3d);

            var so = new SerializedObject(freddyView);
            var bodyProp = so.FindProperty("bodyImage");
            if (bodyProp != null && bodyProp.objectReferenceValue is Image bodyImage && bodyImage != null)
                bodyImage.enabled = false;
        }

        /// <summary>
        /// Validates the corrected FBX exists and that exactly one imported clip resolves to each
        /// of the nine required logical names (normalized suffix after the final '|'). Fails with a
        /// clear error on missing logical clips, duplicate normalized names, or unexpected
        /// additional non-preview clips. Returns the clips keyed by logical name.
        /// </summary>
        public static Dictionary<string, AnimationClip> ValidateModelAndClips()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model == null)
                throw new InvalidOperationException($"Corrected Freddy model not found: {ModelPath}");

            var clips = new Dictionary<string, AnimationClip>();
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(ModelPath))
            {
                if (!(asset is AnimationClip clip) || clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                    continue;

                var logical = NormalizeClipName(clip.name);
                if (clips.ContainsKey(logical))
                    throw new InvalidOperationException(
                        $"Duplicate normalized clip name '{logical}' in {ModelPath} " +
                        $"(from '{clips[logical].name}' and '{clip.name}'). Exactly one imported clip must resolve to each logical name.");
                clips[logical] = clip;
            }

            var missing = new List<string>();
            foreach (var expected in ClipNames)
                if (!clips.ContainsKey(expected))
                    missing.Add(expected);
            if (missing.Count > 0)
                throw new InvalidOperationException(
                    $"Missing logical clips in {ModelPath}: {string.Join(", ", missing)}. " +
                    $"Found: {string.Join(", ", clips.Keys)}");

            var unexpected = new List<string>();
            foreach (var key in clips.Keys)
                if (Array.IndexOf(ClipNames, key) < 0)
                    unexpected.Add(key);
            if (unexpected.Count > 0)
                throw new InvalidOperationException(
                    $"Unexpected additional non-preview clips in {ModelPath}: {string.Join(", ", unexpected)}. " +
                    $"Expected exactly: {string.Join(", ", ClipNames)}");

            return clips;
        }

        private static AnimatorController CreateOrUpdateController(Dictionary<string, AnimationClip> clips)
        {
            EnsureFolder("Assets/_Project/Art/Characters/Freddy/Animation");

            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            var sm = controller.layers[0].stateMachine;
            var existing = new Dictionary<string, AnimatorState>();
            foreach (var child in sm.states)
                if (child.state != null)
                    existing[child.state.name] = child.state;

            foreach (var name in ClipNames)
            {
                if (existing.TryGetValue(name, out var state))
                {
                    state.motion = clips[name];
                }
                else
                {
                    var added = sm.AddState(name);
                    added.motion = clips[name];
                }
            }

            // Idle is the default state.
            foreach (var child in sm.states)
                if (child.state.name == "Freddy_Idle")
                    sm.defaultState = child.state;

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static GameObject CreateOrUpdatePrefab(AnimatorController controller)
        {
            EnsureFolder("Assets/_Project/Art/Characters/Freddy/Prefabs");

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            if (instance == null)
                throw new InvalidOperationException("Could not instantiate the corrected Freddy model.");

            try
            {
                instance.name = "Freddy_SelectedPlaceholder";
                var animator = instance.GetComponent<Animator>();
                if (animator == null)
                    animator = instance.AddComponent<Animator>();
                animator.runtimeAnimatorController = controller;

                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
                AssetDatabase.SaveAssets();
                return prefab;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            var leaf = System.IO.Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
