using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public sealed class P1AnimationPreviewPostprocessor : AssetPostprocessor
{
    private const string Folder = "Assets/Model/Character/p1";
    private const string ModelPath = Folder + "/model.FBX";
    private const string PreviewChildName = "__PreviewModel__";

    private void OnPostprocessModel(GameObject root)
    {
        string assetPathValue = assetPath.Replace("\\", "/");
        if (!assetPathValue.StartsWith(Folder + "/", StringComparison.OrdinalIgnoreCase))
            return;

        string fileName = Path.GetFileName(assetPathValue);
        if (fileName.Equals("model.FBX", StringComparison.OrdinalIgnoreCase))
            return;

        if (!fileName.StartsWith("P1@", StringComparison.OrdinalIgnoreCase))
            return;

        if (root.GetComponentsInChildren<Renderer>(true).Any())
            return;

        GameObject sourceModel = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (sourceModel == null)
        {
            Debug.LogWarning("P1 preview postprocessor could not load " + ModelPath);
            return;
        }

        Transform oldPreview = root.transform.Find(PreviewChildName);
        if (oldPreview != null)
            UnityEngine.Object.DestroyImmediate(oldPreview.gameObject);

        var previewRoot = new GameObject(PreviewChildName);
        previewRoot.transform.SetParent(root.transform, false);
        previewRoot.SetActive(false);

        Dictionary<string, Transform> targetBones = root
            .GetComponentsInChildren<Transform>(true)
            .GroupBy(transform => transform.name)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

        SkinnedMeshRenderer[] sourceRenderers = sourceModel.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (SkinnedMeshRenderer sourceRenderer in sourceRenderers)
        {
            GameObject rendererObject = new GameObject(sourceRenderer.name + "_Preview");
            rendererObject.transform.SetParent(previewRoot.transform, false);

            SkinnedMeshRenderer targetRenderer = rendererObject.AddComponent<SkinnedMeshRenderer>();
            targetRenderer.sharedMesh = sourceRenderer.sharedMesh;
            targetRenderer.sharedMaterials = sourceRenderer.sharedMaterials;
            targetRenderer.localBounds = sourceRenderer.localBounds;
            targetRenderer.quality = sourceRenderer.quality;
            targetRenderer.updateWhenOffscreen = sourceRenderer.updateWhenOffscreen;
            targetRenderer.shadowCastingMode = sourceRenderer.shadowCastingMode;
            targetRenderer.receiveShadows = sourceRenderer.receiveShadows;
            targetRenderer.lightProbeUsage = sourceRenderer.lightProbeUsage;
            targetRenderer.reflectionProbeUsage = sourceRenderer.reflectionProbeUsage;

            Transform[] sourceBones = sourceRenderer.bones;
            Transform[] mappedBones = new Transform[sourceBones.Length];
            bool hasAllBones = true;

            for (int i = 0; i < sourceBones.Length; i++)
            {
                if (sourceBones[i] == null)
                {
                    hasAllBones = false;
                    continue;
                }

                if (!targetBones.TryGetValue(sourceBones[i].name, out mappedBones[i]))
                {
                    hasAllBones = false;
                    mappedBones[i] = root.transform;
                    Debug.LogWarning("P1 preview postprocessor missing bone " + sourceBones[i].name + " in " + fileName);
                }
            }

            targetRenderer.bones = mappedBones;

            if (sourceRenderer.rootBone != null && targetBones.TryGetValue(sourceRenderer.rootBone.name, out Transform rootBone))
                targetRenderer.rootBone = rootBone;
            else
                targetRenderer.rootBone = root.transform;

            if (!hasAllBones)
                Debug.LogWarning("P1 preview postprocessor has incomplete bones for " + sourceRenderer.name + " in " + fileName);
        }
    }

    [InitializeOnLoadMethod]
    private static void SchedulePreviewRefresh()
    {
        EditorApplication.delayCall += EnsureAnimationPreviews;
    }

    public static void EnsureAnimationPreviews()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        string folder = Folder.Replace("/", "\\");
        if (!Directory.Exists(folder))
            return;

        string[] animationPaths = Directory.GetFiles(folder, "P1@*.FBX")
            .Select(path => path.Replace("\\", "/"))
            .Where(path => !path.EndsWith("/model.FBX", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        foreach (string animationPath in animationPaths)
        {
            GameObject root = AssetDatabase.LoadAssetAtPath<GameObject>(animationPath);
            if (root == null)
                continue;

            if (root.GetComponentsInChildren<Renderer>(true).Any())
                continue;

            AssetDatabase.ImportAsset(animationPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        }
    }
}


