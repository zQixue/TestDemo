using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows or hides Unity Terrain chunks according to the camera frustum.
/// It uses Terrain holes at chunk granularity and restores the original hole data on disable.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(global::UnityEngine.Terrain))]
[DefaultExecutionOrder(1100)]
public class TerrainChunkCuller : MonoBehaviour
{
    [Header("目标摄像机")]
    [SerializeField] private Camera targetCamera;

    [Header("是否自动使用主摄像机")]
    [SerializeField] private bool useMainCamera = true;

    [Header("是否启用地形视锥剔除")]
    [SerializeField] private bool useFrustumCulling = true;

    [Header("X 方向地形分块数量")]
    [Range(1, 32)]
    [SerializeField] private int chunksX = 8;

    [Header("Z 方向地形分块数量")]
    [Range(1, 32)]
    [SerializeField] private int chunksZ = 8;

    [Header("视锥边缘保留距离")]
    [Min(0.0f)]
    [SerializeField] private float chunkEdgePadding = 2.0f;

    [Header("剔除刷新间隔")]
    [Min(0.05f)]
    [SerializeField] private float updateInterval = 0.15f;

    [Header("刷新所需的最小位移")]
    [Min(0.0f)]
    [SerializeField] private float updateMovementThreshold = 0.35f;

    [Header("刷新所需的摄像机旋转角度")]
    [Min(0.0f)]
    [SerializeField] private float updateAngleThreshold = 0.5f;

    private const int FrustumPlaneCount = 6;

    private UnityEngine.Terrain terrain;
    private TerrainData terrainData;
    private Transform cachedTransform;
    private Vector3 terrainSize;

    private int holesResolutionX;
    private int holesResolutionZ;
    private bool[,] originalHoles;
    private bool originalHolesLoaded;

    private readonly List<RectInt> chunkRects = new List<RectInt>(64);
    private readonly Dictionary<Vector2Int, Bounds> chunkWorldBounds =
        new Dictionary<Vector2Int, Bounds>(64);
    private readonly HashSet<Vector2Int> forcedHiddenChunks = new HashSet<Vector2Int>();

    private readonly Plane[] frustumPlanes = new Plane[FrustumPlaneCount];

    private Camera currentCamera;
    private float nextUpdateTime;
    private Vector3 lastCameraPosition;
    private Quaternion lastCameraRotation;

    public int ForcedHiddenChunkCount => forcedHiddenChunks.Count;
    public int TotalChunkCount => chunkRects.Count;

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
        InitializeHolesAndChunks();
    }

    private void OnEnable()
    {
        nextUpdateTime = 0.0f;
        lastCameraPosition = Vector3.positiveInfinity;
        lastCameraRotation = Quaternion.identity;
    }

    private void OnDisable()
    {
        RestoreOriginalHoles();
    }

    private void LateUpdate()
    {
        currentCamera = targetCamera != null
            ? targetCamera
            : useMainCamera ? Camera.main : null;

        if (currentCamera == null || !originalHolesLoaded || chunkRects.Count == 0)
            return;

        if (!useFrustumCulling)
        {
            RestoreOriginalHoles();
            return;
        }

        float now = Time.realtimeSinceStartup;
        if (now < nextUpdateTime)
            return;

        Vector3 cameraPosition = currentCamera.transform.position;
        Quaternion cameraRotation = currentCamera.transform.rotation;

        bool positionChanged =
            Vector3.SqrMagnitude(cameraPosition - lastCameraPosition) >=
            updateMovementThreshold * updateMovementThreshold;
        bool rotationChanged =
            Quaternion.Angle(cameraRotation, lastCameraRotation) >= updateAngleThreshold;
        bool neverUpdated = forcedHiddenChunks.Count > 0 || nextUpdateTime <= 0.0f;

        if (!neverUpdated && !positionChanged && !rotationChanged)
        {
            nextUpdateTime = now + updateInterval;
            return;
        }

        lastCameraPosition = cameraPosition;
        lastCameraRotation = cameraRotation;
        nextUpdateTime = now + updateInterval;

        GeometryUtility.CalculateFrustumPlanes(currentCamera, frustumPlanes);
        UpdateChunkHoles(cameraPosition);
    }

    public void SetTargetCamera(Camera camera)
    {
        targetCamera = camera;
        nextUpdateTime = 0.0f;
        lastCameraPosition = Vector3.positiveInfinity;
        lastCameraRotation = Quaternion.identity;
    }

    /// <summary>
    /// Restores every Terrain chunk immediately. Call this if you need to edit the original terrain.
    /// </summary>
    public void RestoreOriginalHoles()
    {
        if (!originalHolesLoaded)
            return;

        for (int i = 0; i < chunkRects.Count; i++)
        {
            if (forcedHiddenChunks.Contains(GetChunkKey(chunkRects[i])))
                WriteHolesPatch(chunkRects[i], originalHoles, false);
        }

        forcedHiddenChunks.Clear();

        if (terrain != null)
            terrain.Flush();
    }

    private void InitializeHolesAndChunks()
    {
        holesResolutionX = Mathf.Max(1, terrainData.holesResolution);
        holesResolutionZ = Mathf.Max(1, terrainData.holesResolution);

        originalHoles = terrainData.GetHoles(0, 0, holesResolutionX, holesResolutionZ);
        originalHolesLoaded = true;

        chunksX = Mathf.Max(1, chunksX);
        chunksZ = Mathf.Max(1, chunksZ);
        int chunkWidth = Mathf.CeilToInt((float)holesResolutionX / chunksX);
        int chunkHeight = Mathf.CeilToInt((float)holesResolutionZ / chunksZ);

        chunkRects.Clear();
        chunkWorldBounds.Clear();
        forcedHiddenChunks.Clear();

        for (int z = 0; z < chunksZ; z++)
        {
            int sampleZ = z * chunkHeight;
            int height = Mathf.Min(chunkHeight, holesResolutionZ - sampleZ);
            if (height <= 0)
                break;

            for (int x = 0; x < chunksX; x++)
            {
                int sampleX = x * chunkWidth;
                int width = Mathf.Min(chunkWidth, holesResolutionX - sampleX);
                if (width <= 0)
                    break;

                RectInt rect = new RectInt(sampleX, sampleZ, width, height);
                chunkRects.Add(rect);
                chunkWorldBounds.Add(GetChunkKey(rect), GetChunkWorldBounds(rect));
            }
        }
    }

    private void UpdateChunkHoles(Vector3 cameraPosition)
    {
        HashSet<Vector2Int> visibleChunks = new HashSet<Vector2Int>();
        foreach (RectInt rect in chunkRects)
        {
            Vector2Int key = GetChunkKey(rect);
            if (!chunkWorldBounds.TryGetValue(key, out Bounds bounds))
                continue;

            Bounds paddedBounds = bounds;
            paddedBounds.Expand(chunkEdgePadding * 2.0f);

            if (GeometryUtility.TestPlanesAABB(frustumPlanes, paddedBounds))
                visibleChunks.Add(key);
        }

        bool holesChanged = false;

        // Restore chunks which have entered the camera frustum.
        foreach (RectInt rect in chunkRects)
        {
            Vector2Int key = GetChunkKey(rect);
            if (visibleChunks.Contains(key) && forcedHiddenChunks.Contains(key))
            {
                WriteHolesPatch(rect, originalHoles, false);
                forcedHiddenChunks.Remove(key);
                holesChanged = true;
            }
        }

        // Hide chunks which are outside the camera frustum.
        foreach (RectInt rect in chunkRects)
        {
            Vector2Int key = GetChunkKey(rect);
            bool isInsideFrustum = visibleChunks.Contains(key);
            bool isAlreadyHidden = forcedHiddenChunks.Contains(key);

            if (!isInsideFrustum && !isAlreadyHidden)
            {
                WriteHolesPatch(rect, originalHoles, true);
                forcedHiddenChunks.Add(key);
                holesChanged = true;
            }
        }

        if (holesChanged && terrain != null)
            terrain.Flush();
    }

    private void WriteHolesPatch(RectInt rect, bool[,] source, bool forceHole)
    {
        if (rect.x < 0 || rect.y < 0 ||
            rect.x + rect.width > holesResolutionX ||
            rect.y + rect.height > holesResolutionZ)
            return;

        bool[,] patch = new bool[rect.width, rect.height];
        for (int z = 0; z < rect.height; z++)
        {
            for (int x = 0; x < rect.width; x++)
            {
                patch[x, z] = forceHole || source[rect.x + x, rect.y + z];
            }
        }

        terrainData.SetHoles(rect.x, rect.y, patch);
    }

    private Vector2Int GetChunkKey(RectInt rect)
    {
        return new Vector2Int(rect.x, rect.y);
    }

    private Bounds GetChunkWorldBounds(RectInt rect)
    {
        float cellSizeX = terrainSize.x / Mathf.Max(1, holesResolutionX);
        float cellSizeZ = terrainSize.z / Mathf.Max(1, holesResolutionZ);

        Vector3 min = new Vector3(
            rect.x * cellSizeX,
            0.0f,
            rect.y * cellSizeZ);

        Vector3 max = new Vector3(
            (rect.x + rect.width) * cellSizeX,
            terrainSize.y,
            (rect.y + rect.height) * cellSizeZ);

        Bounds worldBounds = new Bounds();
        bool initialized = false;

        for (int ix = 0; ix < 2; ix++)
        {
            for (int iy = 0; iy < 2; iy++)
            {
                for (int iz = 0; iz < 2; iz++)
                {
                    Vector3 local = new Vector3(
                        ix == 0 ? min.x : max.x,
                        iy == 0 ? min.y : max.y,
                        iz == 0 ? min.z : max.z);
                    Vector3 world = cachedTransform.TransformPoint(local);

                    if (!initialized)
                    {
                        worldBounds = new Bounds(world, Vector3.zero);
                        initialized = true;
                    }
                    else
                    {
                        worldBounds.Encapsulate(world);
                    }
                }
            }
        }

        return worldBounds;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        chunksX = Mathf.Clamp(chunksX, 1, 32);
        chunksZ = Mathf.Clamp(chunksZ, 1, 32);
        chunkEdgePadding = Mathf.Max(0.0f, chunkEdgePadding);
        updateInterval = Mathf.Max(0.05f, updateInterval);
        updateMovementThreshold = Mathf.Max(0.0f, updateMovementThreshold);
        updateAngleThreshold = Mathf.Max(0.0f, updateAngleThreshold);
    }
#endif
}