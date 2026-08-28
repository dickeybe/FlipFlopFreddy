using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace FlipFlopFreddy.Editor
{
    public static class FreddyAssetBuilder
    {
        private const string Root = "Assets/_Project/Art/Characters/Freddy";
        private const string ModelPath = Root + "/Models/Unity/Freddy_Optimized.obj";
        private const string MaterialPath = Root + "/Materials/Freddy_Prototype.mat";
        private const string PrefabPath = Root + "/Prefabs/Freddy_Static.prefab";
        private const string RiggedModelPath = Root + "/Models/Unity/Freddy_Rigged.fbx";
        private const string RiggedPrefabPath = Root + "/Prefabs/Freddy_Rigged.prefab";

        [MenuItem("Flip-Flop Freddy/Art/Build Freddy Static Prototype")]
        public static void Build()
        {
            EnsureFolder(Root + "/Materials");
            EnsureFolder(Root + "/Prefabs");

            AssetDatabase.ImportAsset(ModelPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            ConfigureModelImporter();

            var material = CreateOrUpdateMaterial();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model == null)
                throw new InvalidOperationException($"Freddy model was not imported: {ModelPath}");

            var instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
            if (instance == null)
                throw new InvalidOperationException("Could not instantiate the imported Freddy model.");

            try
            {
                instance.name = "Freddy_Static";
                foreach (var renderer in instance.GetComponentsInChildren<MeshRenderer>(true))
                    renderer.sharedMaterial = material;

                PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Freddy static prototype built: {PrefabPath}");
            BuildRiggedPrototype();
        }

        public static void BuildFromCommandLine()
        {
            try
            {
                Build();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        private static void ConfigureModelImporter()
        {
            var importer = AssetImporter.GetAtPath(ModelPath) as ModelImporter;
            if (importer == null)
                throw new InvalidOperationException($"No ModelImporter was created for {ModelPath}");

            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importAnimation = false;
            importer.importBlendShapes = false;
            importer.isReadable = false;
            importer.meshCompression = ModelImporterMeshCompression.Medium;
            importer.importNormals = ModelImporterNormals.Calculate;
            importer.normalCalculationMode = ModelImporterNormalCalculationMode.AngleWeighted;
            importer.normalSmoothingAngle = 60f;
            importer.globalScale = 1f;
            importer.SaveAndReimport();
        }

        private static void BuildRiggedPrototype()
        {
            AssetDatabase.ImportAsset(RiggedModelPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(RiggedModelPath) as ModelImporter;
            if (importer == null)
                throw new InvalidOperationException($"No ModelImporter was created for {RiggedModelPath}");

            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.importAnimation = true;
            importer.importBlendShapes = false;
            importer.isReadable = false;
            importer.meshCompression = ModelImporterMeshCompression.Medium;
            importer.importNormals = ModelImporterNormals.Import;
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.globalScale = 1f;
            importer.SaveAndReimport();

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(RiggedModelPath);
            if (model == null)
                throw new InvalidOperationException($"Freddy rigged model was not imported: {RiggedModelPath}");

            var avatar = Array.Find(
                AssetDatabase.LoadAllAssetsAtPath(RiggedModelPath),
                asset => asset is Avatar) as Avatar;
            if (avatar == null || !avatar.isValid || !avatar.isHuman)
                throw new InvalidOperationException("Freddy FBX did not produce a valid Unity humanoid Avatar.");

            var clipCount = 0;
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(RiggedModelPath))
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                    clipCount++;
            if (clipCount < 9)
                throw new InvalidOperationException($"Expected at least 9 Freddy reaction clips, but imported {clipCount}.");

            var instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
            if (instance == null)
                throw new InvalidOperationException("Could not instantiate the imported rigged Freddy model.");
            try
            {
                instance.name = "Freddy_Rigged";
                PrefabUtility.SaveAsPrefabAsset(instance, RiggedPrefabPath);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"Freddy rigged prototype built: {RiggedPrefabPath}; humanoid avatar valid; clips: {clipCount}");
        }

        private static Material CreateOrUpdateMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    throw new InvalidOperationException("URP Lit shader was not found.");

                material = new Material(shader) { name = "Freddy_Prototype" };
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.color = new Color(0.94f, 0.31f, 0.10f, 1f);
            material.SetFloat("_Smoothness", 0.2f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
                return;

            var parent = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            var name = Path.GetFileName(assetPath);
            if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(name))
                throw new InvalidOperationException($"Invalid asset folder: {assetPath}");

            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
