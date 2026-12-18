using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class BlenderTreeImporterPaths
{
    public const string MaterialFolder = "Assets/Materials/BlenderTree";
    public const string PrefabFolder = "Assets/Prefabs/Blender";
    public const string LowPolyFbx = "Assets/Model/BlenderTree/LowPolyTree.fbx";
    public const string LowPolyPrefab = PrefabFolder + "/LowPolyTree.prefab";
    public const string HighPolyFbx = "Assets/Model/BlenderTree/HighPolyTree.fbx";
    public const string HighPolyPrefab = PrefabFolder + "/HighPolyTree.prefab";
    public const string HighBarkTexture = "Assets/Textures/BlenderTree/TreeBark_High_2K.png";
    public const string HighLeafTexture = "Assets/Textures/BlenderTree/TreeLeaf_High_2K.png";
}

public sealed class BlenderTreeAssetImporter : AssetPostprocessor
{
    private void OnPreprocessModel()
    {
        var normalizedPath = Normalize(assetPath);
        var isLow = normalizedPath.EndsWith("LowPolyTree.fbx", StringComparison.OrdinalIgnoreCase);
        var isHigh = normalizedPath.EndsWith("HighPolyTree.fbx", StringComparison.OrdinalIgnoreCase);
        if (!isLow && !isHigh)
            return;

        Directory.CreateDirectory(BlenderTreeImporterPaths.MaterialFolder);

        if (isLow)
        {
            GetOrCreateTreeMaterial("TreeBark", new Color(0.252f, 0.147f, 0.086f), 0.80f);
            GetOrCreateTreeMaterial("TreeLeaves", new Color(0.160f, 0.430f, 0.136f), 0.62f);
        }
        else
        {
            GetOrCreateTreeMaterial("TreeBarkHigh", new Color(1f, 1f, 1f), 0.78f, BlenderTreeImporterPaths.HighBarkTexture, false);
            GetOrCreateTreeMaterial("TreeLeavesHigh", Color.white, 0.68f, BlenderTreeImporterPaths.HighLeafTexture, true);
        }

        var importer = (ModelImporter)assetImporter;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        importer.importAnimation = false;
        importer.importBlendShapes = false;
        importer.globalScale = 1.0f;
        importer.weldVertices = true;
        importer.generateSecondaryUV = true;
        importer.addCollider = false;
        importer.optimizeGameObjects = false;
    }

    private Material OnAssignMaterialModel(Material currentMaterial, Renderer renderer)
    {
        var normalizedPath = Normalize(assetPath);
        var isLow = normalizedPath.EndsWith("LowPolyTree.fbx", StringComparison.OrdinalIgnoreCase);
        var isHigh = normalizedPath.EndsWith("HighPolyTree.fbx", StringComparison.OrdinalIgnoreCase);
        if (!isLow && !isHigh)
            return null;

        var sourceName = currentMaterial != null ? currentMaterial.name : renderer != null ? renderer.gameObject.name : "Material";

        if (isHigh)
        {
            if (sourceName.IndexOf("Leaf", StringComparison.OrdinalIgnoreCase) >= 0)
                return GetOrCreateTreeMaterial("TreeLeavesHigh", Color.white, 0.68f, BlenderTreeImporterPaths.HighLeafTexture, true);
            if (sourceName.IndexOf("Bark", StringComparison.OrdinalIgnoreCase) >= 0 || sourceName.IndexOf("Trunk", StringComparison.OrdinalIgnoreCase) >= 0)
                return GetOrCreateTreeMaterial("TreeBarkHigh", new Color(1f, 1f, 1f), 0.78f, BlenderTreeImporterPaths.HighBarkTexture, false);
            return null;
        }

        if (sourceName.IndexOf("Leaf", StringComparison.OrdinalIgnoreCase) >= 0)
            return GetOrCreateTreeMaterial("TreeLeaves", new Color(0.160f, 0.430f, 0.136f), 0.62f);
        if (sourceName.IndexOf("Bark", StringComparison.OrdinalIgnoreCase) >= 0 || sourceName.IndexOf("Trunk", StringComparison.OrdinalIgnoreCase) >= 0)
            return GetOrCreateTreeMaterial("TreeBark", new Color(0.252f, 0.147f, 0.086f), 0.80f);

        return null;
    }

    private static string Normalize(string path)
    {
        return path.Replace('\\', '/');
    }

    private static Material GetOrCreateTreeMaterial(
        string materialName,
        Color baseColor,
        float smoothness,
        string texturePath = null,
        bool alphaClip = false)
    {
        Directory.CreateDirectory(BlenderTreeImporterPaths.MaterialFolder);
        var materialPath = BlenderTreeImporterPaths.MaterialFolder + "/" + materialName + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);

        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Standard");

            material = new Material(shader) { name = materialName };
            AssetDatabase.CreateAsset(material, materialPath);
        }

        material.SetColor("_BaseColor", baseColor);
        material.SetColor("_Color", baseColor);
        material.SetFloat("_Smoothness", smoothness);
        material.enableInstancing = true;

        if (!string.IsNullOrEmpty(texturePath))
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (texture != null)
            {
                material.SetTexture("_BaseMap", texture);
                material.SetTexture("_MainTex", texture);
            }
        }

        if (alphaClip)
        {
            material.EnableKeyword("_ALPHATEST_ON");
            material.SetFloat("_AlphaClip", 1.0f);
            material.SetFloat("_Cutoff", 0.42f);
            material.SetFloat("_Cull", 0.0f);
            material.SetOverrideTag("RenderType", "TransparentCutout");
        }
        else
        {
            material.DisableKeyword("_ALPHATEST_ON");
            material.SetFloat("_AlphaClip", 0.0f);
            material.SetFloat("_Cull", 2.0f);
            material.SetOverrideTag("RenderType", "Opaque");
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
    {
        if (importedAssets == null)
            return;

        foreach (var imported in importedAssets)
        {
            var normalized = Normalize(imported);
            if (normalized.EndsWith("LowPolyTree.fbx", StringComparison.OrdinalIgnoreCase))
                CreatePrefab(BlenderTreeImporterPaths.LowPolyFbx, BlenderTreeImporterPaths.LowPolyPrefab);
            else if (normalized.EndsWith("HighPolyTree.fbx", StringComparison.OrdinalIgnoreCase))
                CreatePrefab(BlenderTreeImporterPaths.HighPolyFbx, BlenderTreeImporterPaths.HighPolyPrefab);
        }
    }

    private static void CreatePrefab(string sourcePath, string destinationPath)
    {
        var source = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
        if (source == null)
            return;

        Directory.CreateDirectory(BlenderTreeImporterPaths.PrefabFolder);
        var instance = PrefabUtility.InstantiatePrefab(source) as GameObject;
        try
        {
            PrefabUtility.SaveAsPrefabAsset(instance, destinationPath);
            AssetDatabase.SaveAssets();
            Debug.Log("Imported Blender tree into URP-ready prefab: " + destinationPath);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(instance);
        }
    }
}