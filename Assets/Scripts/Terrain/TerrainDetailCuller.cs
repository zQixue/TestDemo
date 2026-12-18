using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Distance + camera-frustum culling for Unity Terrain painted details and tree instances.
/// Original TerrainData arrays are cached in memory and restored when this component is disabled.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(global::UnityEngine.Terrain))]
[DefaultExecutionOrder(1000)]
public class TerrainDetailCuller : MonoBehaviour
{
    [Header("目标摄像机")]
    [SerializeField] private Camera targetCamera;

    [Header("是否自动使用主摄像机")]
    [SerializeField] private bool useMainCamera = true;

    [Header("草地剔除距离：摄像机周围保留草的范围")]
    [Min(0.0f)]
    [SerializeField] private float grassCullDistance = 100.0f;

    [Header("树木剔除距离：摄像机周围保留树的范围")]
    [Min(0.0f)]
    [SerializeField] private float treeCullDistance = 250.0f;

    [Header("树木碰撞保留距离：防止玩家附近树碰撞消失")]
    [Min(0.0f)]
    [SerializeField] private float treeCollisionDistance = 250.0f;

    [Header("是否启用视锥剔除")]
    [SerializeField] private bool useFrustumCulling = true;

    [Header("草地视锥边缘保留半径")]
    [Min(0.0f)]
    [SerializeField] private float detailFrustumPadding = 1.0f;

    [Header("树木视锥边缘保留半径")]
    [Min(0.0f)]
    [SerializeField] private float treeFrustumRadius = 1.5f;

    [Header("剔除刷新间隔")]
    [Min(0.05f)]
    [SerializeField] private float updateInterval = 0.20f;

    [Header("刷新所需的最小位移")]
    [Min(0.0f)]
    [SerializeField] private float updateMovementThreshold = 0.75f;

    [Header("刷新所需的摄像机旋转角度")]
    [Min(0.0f)]
    [SerializeField] private float updateAngleThreshold = 0.75f;

    [Header("是否启用树木剔除")]
    [SerializeField] private bool cullTrees = true;

    [Header("是否启用草剔除")]
    [SerializeField] private bool cullDetails = true;

    [Header("树木空间分块大小")]
    [Min(1.0f)]
    [SerializeField] private float treeChunkSize = 32.0f;

    private const int FrustumPlaneCount = 6;

    private UnityEngine.Terrain terrain;
    private TerrainData terrainData;
    private Transform cachedTransform;
    private Vector3 terrainSize;

    private int heightmapResolution;
    private float[,] cachedHeights;
    private int cachedHeightResolutionX;
    private int cachedHeightResolutionZ;

    private TreeInstance[] allTrees;
    private TreeInstance[] activeTrees;
    private Vector3[] cachedTreeWorldPositions;

    private readonly Dictionary<Vector2Int, List<int>> treeChunks =
        new Dictionary<Vector2Int, List<int>>(128);
    private readonly Dictionary<Vector2Int, Bounds> treeChunkBounds =
        new Dictionary<Vector2Int, Bounds>(128);
    private int lastActiveTreeHash = int.MinValue;

    private int detailLayerCount;
    private int detailResolutionX;
    private int detailResolutionZ;
    private int[][,] allDetails;
    private RectInt activeDetailRect;
    private bool activeDetailRectValid;

    private readonly Plane[] frustumPlanes = new Plane[FrustumPlaneCount];
    private readonly Vector3[] frustumCorners = new Vector3[4];
    private bool frustumPlanesValid;
    private Bounds frustumWorldBounds;

    private Camera currentCamera;
    private float nextUpdateTime;
    private Vector3 lastCameraLocalPosition;
    private Vector3 lastFrustumCameraPosition;
    private Quaternion lastFrustumCameraRotation;
    private float lastFrustumFieldOfView = -1.0f;
    private float lastFrustumAspect = -1.0f;
    private float lastFrustumNearClipPlane = -1.0f;
    private float lastFrustumFarClipPlane = -1.0f;

    public int VisibleTreeCount { get; private set; }
    public int TotalTreeCount => allTrees != null ? allTrees.Length : 0;
    public bool IsFrustumValid => frustumPlanesValid;

    private void Awake()
    {
        cachedTransform = transform;
        terrain = GetComponent<global::UnityEngine.Terrain>();
        terrainData = terrain != null ? terrain.terrainData : null;

        if (terrainData == null)
        {
            enabled = false;
            return;
        }

        terrainSize = terrainData.size;
        InitializeHeightmap();
        InitializeTrees();
        InitializeDetails();
    }

    private void OnEnable()
    {
        nextUpdateTime = 0.0f;
        lastCameraLocalPosition = Vector3.positiveInfinity;
        frustumPlanesValid = false;
    }

    private void OnDisable()
    {
        RestoreTrees();
        RestoreDetails();
        frustumPlanesValid = false;
    }

    private void LateUpdate()
    {
        currentCamera = targetCamera != null
            ? targetCamera
            : useMainCamera ? Camera.main : null;

        if (currentCamera == null)
            return;

        float now = Time.realtimeSinceStartup;
        if (now < nextUpdateTime)
            return;

        Vector3 cameraWorldPosition = currentCamera.transform.position;
        Vector3 cameraLocalPosition = cachedTransform.InverseTransformPoint(cameraWorldPosition);

        bool positionChanged = Vector3.SqrMagnitude(cameraLocalPosition - lastCameraLocalPosition) >=
                               updateMovementThreshold * updateMovementThreshold;
        bool rotationChanged = Quaternion.Angle(currentCamera.transform.rotation, lastFrustumCameraRotation) >
                               updateAngleThreshold;
        bool frustumChanged = UpdateFrustumPlanes(currentCamera);
        bool neverUpdated = !activeDetailRectValid || activeTrees == null;

        if (!neverUpdated && !positionChanged && !rotationChanged && !frustumChanged)
        {
            nextUpdateTime = now + updateInterval;
            return;
        }

        lastCameraLocalPosition = cameraLocalPosition;
        nextUpdateTime = now + updateInterval;

        if (cullTrees)
            UpdateTreeCulling(cameraWorldPosition);

        if (cullDetails)
            UpdateDetailCulling(cameraLocalPosition);

        if (terrain != null)
            terrain.Flush();
    }

    public void SetTargetCamera(Camera camera)
    {
        targetCamera = camera;
        frustumPlanesValid = false;
        nextUpdateTime = 0.0f;
        lastCameraLocalPosition = Vector3.positiveInfinity;
    }

    /// <summary>
    /// Recaptures current TerrainData trees/details. Use only after terrain editing.
    /// </summary>
    public void RefreshOriginalInstances()
    {
        InitializeTrees();
        InitializeDetails();
        activeDetailRectValid = false;
        frustumPlanesValid = false;
        nextUpdateTime = 0.0f;
        lastCameraLocalPosition = Vector3.positiveInfinity;
    }

    private void InitializeHeightmap()
    {
        if (cachedHeights != null || terrainData == null)
            return;

        heightmapResolution = terrainData.heightmapResolution;
        if (heightmapResolution < 2)
        {
            heightmapResolution = 0;
            return;
        }

        cachedHeights = terrainData.GetHeights(0, 0, heightmapResolution, heightmapResolution);
        cachedHeightResolutionX = cachedHeights.GetLength(1);
        cachedHeightResolutionZ = cachedHeights.GetLength(0);
    }

    private float GetApproximateHeight(float normalizedX, float normalizedZ)
    {
        if (cachedHeights == null)
            InitializeHeightmap();

        normalizedX = Mathf.Clamp01(normalizedX);
        normalizedZ = Mathf.Clamp01(normalizedZ);

        if (cachedHeights == null || cachedHeightResolutionX < 2 || cachedHeightResolutionZ < 2)
            return terrainData.GetInterpolatedHeight(normalizedX, normalizedZ);

        int maxX = cachedHeightResolutionX - 1;
        int maxZ = cachedHeightResolutionZ - 1;
        float fx = normalizedX * maxX;
        float fz = normalizedZ * maxZ;

        int x0 = Mathf.Min((int)fx, maxX - 1);
        int z0 = Mathf.Min((int)fz, maxZ - 1);
        int x1 = x0 + 1;
        int z1 = z0 + 1;

        float tx = fx - x0;
        float tz = fz - z0;
        float h00 = cachedHeights[z0, x0];
        float h10 = cachedHeights[z0, x1];
        float h01 = cachedHeights[z1, x0];
        float h11 = cachedHeights[z1, x1];

        float top = Mathf.Lerp(h00, h10, tx);
        float bottom = Mathf.Lerp(h01, h11, tx);
        return Mathf.Lerp(top, bottom, tz) * terrainSize.y;
    }

    private void InitializeTrees()
    {
        if (!cullTrees || terrainData == null)
            return;

        allTrees = terrainData.treeInstances;
        cachedTreeWorldPositions = new Vector3[allTrees.Length];
        treeChunks.Clear();
        treeChunkBounds.Clear();

        float chunkSize = Mathf.Max(1.0f, treeChunkSize);
        bool hasFirstPosition = false;
        Vector3 firstPosition = Vector3.zero;

        for (int i = 0; i < allTrees.Length; i++)
        {
            TreeInstance tree = allTrees[i];
            float normalizedX = Mathf.Clamp01(tree.position.x);
            float normalizedZ = Mathf.Clamp01(tree.position.z);
            float height = GetApproximateHeight(normalizedX, normalizedZ);

            Vector3 localPosition = new Vector3(
                normalizedX * terrainSize.x,
                height,
                normalizedZ * terrainSize.z);
            Vector3 worldPosition = cachedTransform.TransformPoint(localPosition);
            cachedTreeWorldPositions[i] = worldPosition;

            if (!hasFirstPosition)
            {
                firstPosition = worldPosition;
                hasFirstPosition = true;
            }

            Vector2Int chunk = new Vector2Int(
                Mathf.FloorToInt(worldPosition.x / chunkSize),
                Mathf.FloorToInt(worldPosition.z / chunkSize));

            if (!treeChunks.TryGetValue(chunk, out List<int> indices))
            {
                indices = new List<int>(16);
                treeChunks.Add(chunk, indices);
            }

            indices.Add(i);
        }

        foreach (KeyValuePair<Vector2Int, List<int>> chunk in treeChunks)
        {
            List<int> indices = chunk.Value;
            if (indices.Count == 0)
                continue;

            Bounds bounds = new Bounds(cachedTreeWorldPositions[indices[0]], Vector3.zero);
            for (int i = 1; i < indices.Count; i++)
                bounds.Encapsulate(cachedTreeWorldPositions[indices[i]]);

            treeChunkBounds.Add(chunk.Key, bounds);
        }

        activeTrees = null;
        lastActiveTreeHash = int.MinValue;
        VisibleTreeCount = 0;

        if (hasFirstPosition)
            lastFrustumCameraPosition = firstPosition;
    }

    private bool UpdateFrustumPlanes(Camera camera)
    {
        if (camera == null || camera.aspect <= 0.0f)
            return false;

        GeometryUtility.CalculateFrustumPlanes(camera, frustumPlanes);

        bool changed = !frustumPlanesValid ||
                       (camera.transform.position - lastFrustumCameraPosition).sqrMagnitude > 0.001f ||
                       Quaternion.Angle(camera.transform.rotation, lastFrustumCameraRotation) > 0.05f ||
                       Mathf.Abs(camera.fieldOfView - lastFrustumFieldOfView) > 0.001f ||
                       Mathf.Abs(camera.aspect - lastFrustumAspect) > 0.001f ||
                       Mathf.Abs(camera.nearClipPlane - lastFrustumNearClipPlane) > 0.001f ||
                       Mathf.Abs(camera.farClipPlane - lastFrustumFarClipPlane) > 0.001f;

        lastFrustumCameraPosition = camera.transform.position;
        lastFrustumCameraRotation = camera.transform.rotation;
        lastFrustumFieldOfView = camera.fieldOfView;
        lastFrustumAspect = camera.aspect;
        lastFrustumNearClipPlane = camera.nearClipPlane;
        lastFrustumFarClipPlane = camera.farClipPlane;

        frustumWorldBounds = GetFrustumWorldBounds(camera);
        frustumPlanesValid = true;
        return changed;
    }

    private Bounds GetFrustumWorldBounds(Camera camera)
    {
        camera.CalculateFrustumCorners(
            new Rect(0.0f, 0.0f, 1.0f, 1.0f),
            camera.farClipPlane,
            camera.stereoActiveEye,
            frustumCorners);

        Bounds bounds = new Bounds(camera.transform.position, Vector3.zero);
        for (int i = 0; i < frustumCorners.Length; i++)
        {
            Vector3 worldCorner = camera.transform.TransformPoint(frustumCorners[i]);
            bounds.Encapsulate(worldCorner);
        }

        return bounds;
    }

    private void UpdateTreeCulling(Vector3 cameraWorldPosition)
    {
        if (!cullTrees || allTrees == null || cachedTreeWorldPositions == null || !frustumPlanesValid)
            return;

        float keepDistance = Mathf.Max(treeCullDistance, treeCollisionDistance);
        float sqrKeepDistance = keepDistance * keepDistance;
        float collisionDistance = Mathf.Max(0.0f, treeCollisionDistance);
        float sqrCollisionDistance = collisionDistance * collisionDistance;

        float chunkSize = Mathf.Max(1.0f, treeChunkSize);
        int chunkRadius = Mathf.CeilToInt(keepDistance / chunkSize);
        Vector2Int cameraChunk = new Vector2Int(
            Mathf.FloorToInt(cameraWorldPosition.x / chunkSize),
            Mathf.FloorToInt(cameraWorldPosition.z / chunkSize));

        List<int> visibleIndices = new List<int>(256);
        int hash = 17;

        for (int chunkZ = cameraChunk.y - chunkRadius; chunkZ <= cameraChunk.y + chunkRadius; chunkZ++)
        {
            for (int chunkX = cameraChunk.x - chunkRadius; chunkX <= cameraChunk.x + chunkRadius; chunkX++)
            {
                Vector2Int chunk = new Vector2Int(chunkX, chunkZ);
                if (!treeChunks.TryGetValue(chunk, out List<int> indices))
                    continue;

                if (!treeChunkBounds.TryGetValue(chunk, out Bounds chunkBounds))
                    continue;

                // Distance rejection for the whole tree chunk.
                if (chunkBounds.SqrDistance(cameraWorldPosition) > sqrKeepDistance)
                    continue;

                // Frustum rejection for the whole tree chunk.
                Bounds paddedChunkBounds = chunkBounds;
                paddedChunkBounds.Expand(treeFrustumRadius * 2.0f);
                bool chunkInFrustum = !useFrustumCulling ||
                    GeometryUtility.TestPlanesAABB(frustumPlanes, paddedChunkBounds);

                if (!chunkInFrustum)
                    continue;

                for (int i = 0; i < indices.Count; i++)
                {
                    int treeIndex = indices[i];
                    Vector3 treePosition = cachedTreeWorldPositions[treeIndex];

                    float dx = treePosition.x - cameraWorldPosition.x;
                    float dz = treePosition.z - cameraWorldPosition.z;
                    float sqrHorizontalDistance = dx * dx + dz * dz;

                    bool isNearCollisionTree = sqrHorizontalDistance <= sqrCollisionDistance;
                    bool isInRange = sqrHorizontalDistance <= sqrKeepDistance;
                    bool isInFrustum = !useFrustumCulling ||
                        ContainsPoint(frustumPlanes, treePosition, treeFrustumRadius);

                    // Near collision trees stay active even if just outside the view.
                    if (isInRange && (isNearCollisionTree || isInFrustum))
                    {
                        visibleIndices.Add(treeIndex);
                        hash = unchecked(hash * 31 + treeIndex);
                    }
                }
            }
        }

        // Avoid writing the same visible-index set every update.
        if (hash == lastActiveTreeHash && activeTrees != null && activeTrees.Length == visibleIndices.Count)
        {
            VisibleTreeCount = activeTrees.Length;
            return;
        }

        activeTrees = new TreeInstance[visibleIndices.Count];
        for (int i = 0; i < visibleIndices.Count; i++)
            activeTrees[i] = allTrees[visibleIndices[i]];

        terrainData.SetTreeInstances(activeTrees, false);
        lastActiveTreeHash = hash;
        VisibleTreeCount = activeTrees.Length;
    }

    private void InitializeDetails()
    {
        if (!cullDetails || terrainData == null)
            return;

        detailLayerCount = terrainData.detailPrototypes != null ? terrainData.detailPrototypes.Length : 0;
        if (detailLayerCount <= 0)
            return;

        detailResolutionX = terrainData.detailWidth;
        detailResolutionZ = terrainData.detailHeight;
        allDetails = new int[detailLayerCount][,];

        for (int layer = 0; layer < detailLayerCount; layer++)
            allDetails[layer] = terrainData.GetDetailLayer(0, 0, detailResolutionX, detailResolutionZ, layer);
    }

    private void UpdateDetailCulling(Vector3 cameraLocalPosition)
    {
        if (!cullDetails || allDetails == null || detailLayerCount <= 0 || !frustumPlanesValid)
            return;

        RectInt nextRect = GetDetailRect(cameraLocalPosition, grassCullDistance);
        if (nextRect.width <= 0 || nextRect.height <= 0)
        {
            RestoreActiveDetailRect();
            return;
        }

        // Restore the previous active rectangle to original painted density,
        // then apply the latest distance/frustum mask.
        if (activeDetailRectValid)
            WriteDetailPatch(activeDetailRect, allDetails, null);

        WriteDetailPatch(nextRect, allDetails, (x, z) => IsDetailVisible(x, z, cameraLocalPosition));
        activeDetailRect = nextRect;
        activeDetailRectValid = true;
    }

    private RectInt GetDetailRect(Vector3 cameraLocalPosition, float cullDistance)
    {
        float sizeX = Mathf.Max(0.001f, terrainSize.x);
        float sizeZ = Mathf.Max(0.001f, terrainSize.z);

        int minX = Mathf.FloorToInt((cameraLocalPosition.x - cullDistance) / sizeX * detailResolutionX);
        int maxX = Mathf.CeilToInt((cameraLocalPosition.x + cullDistance) / sizeX * detailResolutionX);
        int minZ = Mathf.FloorToInt((cameraLocalPosition.z - cullDistance) / sizeZ * detailResolutionZ);
        int maxZ = Mathf.CeilToInt((cameraLocalPosition.z + cullDistance) / sizeZ * detailResolutionZ);

        minX = Mathf.Clamp(minX, 0, detailResolutionX);
        maxX = Mathf.Clamp(maxX, 0, detailResolutionX);
        minZ = Mathf.Clamp(minZ, 0, detailResolutionZ);
        maxZ = Mathf.Clamp(maxZ, 0, detailResolutionZ);

        return new RectInt(minX, minZ, maxX - minX, maxZ - minZ);
    }

    private bool IsDetailVisible(int detailX, int detailZ, Vector3 cameraLocalPosition)
    {
        float normalizedX = (detailX + 0.5f) / detailResolutionX;
        float normalizedZ = (detailZ + 0.5f) / detailResolutionZ;

        float cellX = normalizedX * terrainSize.x;
        float cellZ = normalizedZ * terrainSize.z;
        float cellY = GetApproximateHeight(normalizedX, normalizedZ);

        Vector3 worldPosition = cachedTransform.TransformPoint(new Vector3(cellX, cellY, cellZ));

        float dx = cellX - cameraLocalPosition.x;
        float dz = cellZ - cameraLocalPosition.z;
        if (dx * dx + dz * dz > grassCullDistance * grassCullDistance)
            return false;

        if (!useFrustumCulling || !frustumPlanesValid)
            return true;

        return ContainsPoint(frustumPlanes, worldPosition, detailFrustumPadding);
    }

    private void WriteDetailPatch(RectInt rect, int[][,] source, Func<int, int, bool> visibilityPredicate)
    {
        for (int layer = 0; layer < detailLayerCount; layer++)
        {
            int[,] original = source[layer];
            int[,] patch = new int[rect.width, rect.height];

            for (int z = 0; z < rect.height; z++)
            {
                int sourceZ = rect.y + z;
                for (int x = 0; x < rect.width; x++)
                {
                    int sourceX = rect.x + x;
                    bool visible = visibilityPredicate == null || visibilityPredicate(sourceX, sourceZ);
                    patch[x, z] = visible ? original[sourceX, sourceZ] : 0;
                }
            }

            terrainData.SetDetailLayer(rect.x, rect.y, layer, patch);
        }
    }

    private void RestoreActiveDetailRect()
    {
        if (activeDetailRectValid)
        {
            WriteDetailPatch(activeDetailRect, allDetails, null);
            activeDetailRectValid = false;
        }
    }

    private bool ContainsPoint(Plane[] planes, Vector3 point, float radius)
    {
        for (int i = 0; i < planes.Length; i++)
        {
            // Keep objects partially entering the camera frustum.
            if (planes[i].GetDistanceToPoint(point) < -radius)
                return false;
        }

        return true;
    }

    private void RestoreTrees()
    {
        if (terrainData != null && allTrees != null && terrainData.treeInstances != null)
        {
            if (terrainData.treeInstances.Length != allTrees.Length)
                terrainData.SetTreeInstances(allTrees, false);
            else
                terrainData.treeInstances = allTrees;
        }
    }

    private void RestoreDetails()
    {
        if (terrainData == null || allDetails == null)
            return;

        for (int layer = 0; layer < detailLayerCount; layer++)
            terrainData.SetDetailLayer(0, 0, layer, allDetails[layer]);

        activeDetailRectValid = false;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        grassCullDistance = Mathf.Max(0.0f, grassCullDistance);
        treeCullDistance = Mathf.Max(0.0f, treeCullDistance);
        treeCollisionDistance = Mathf.Max(0.0f, treeCollisionDistance);
        detailFrustumPadding = Mathf.Max(0.0f, detailFrustumPadding);
        treeFrustumRadius = Mathf.Max(0.0f, treeFrustumRadius);
        updateInterval = Mathf.Max(0.05f, updateInterval);
        updateMovementThreshold = Mathf.Max(0.0f, updateMovementThreshold);
        updateAngleThreshold = Mathf.Max(0.0f, updateAngleThreshold);
        treeChunkSize = Mathf.Max(1.0f, treeChunkSize);
    }
#endif
}