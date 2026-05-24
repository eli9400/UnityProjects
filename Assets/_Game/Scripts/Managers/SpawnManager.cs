using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [Header("Track")]
    [SerializeField] private float segmentLength = 18f;
    [SerializeField] private int warmSegmentCount = 8;
    [SerializeField] private float laneWidth = 2.2f;
    [SerializeField] private float despawnZ = -20f;

    [Header("Generation")]
    [SerializeField, Range(0f, 1f)] private float obstacleChance = 0.42f;
    [SerializeField, Range(0f, 1f)] private float coinChance = 0.65f;

    private readonly List<PooledItem> activeSegments = new List<PooledItem>();
    private readonly List<PooledItem> activeObstacles = new List<PooledItem>();
    private readonly List<PooledItem> activeCoins = new List<PooledItem>();
    private readonly List<PooledItem> activeProps = new List<PooledItem>();

    private float spawnCursorZ;
    private bool poolsReady;
    private bool runActive;

    private Transform worldRoot;

    private Material roadMat;
    private Material obstacleMat;
    private Material coinMat;
    private Material propMat;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        EnsureWorldRoot();
        EnsureMaterials();
        EnsurePools();
        ResetWorld();
    }

    private void Update()
    {
        if (!runActive || GameManager.Instance == null || !GameManager.Instance.IsGameplayRunning)
        {
            return;
        }

        float speed = GameManager.Instance.CurrentForwardSpeed;
        float delta = speed * Time.deltaTime;

        MoveAndRecycle(activeSegments, delta, "segment");
        MoveAndRecycle(activeObstacles, delta, "obstacle");
        MoveAndRecycle(activeCoins, delta, "coin");
        MoveAndRecycle(activeProps, delta, "prop");

        // שומרים תמיד מספיק מקטעים קדימה
        while (spawnCursorZ < segmentLength * (warmSegmentCount - 1))
        {
            SpawnSegment(spawnCursorZ);
            spawnCursorZ += segmentLength;
        }

        FillMissingSegments();
    }

    public void StartRun()
    {
        runActive = true;
    }

    public void ResetWorld()
    {
        EnsureWorldRoot();
        EnsureMaterials();
        EnsurePools();

        runActive = false;

        ReturnAll(activeSegments);
        ReturnAll(activeObstacles);
        ReturnAll(activeCoins);
        ReturnAll(activeProps);

        spawnCursorZ = 0f;

        for (int i = 0; i < warmSegmentCount; i++)
        {
            SpawnSegment(spawnCursorZ);
            spawnCursorZ += segmentLength;
        }
    }

    public void ClearImmediateDanger()
    {
        for (int i = activeObstacles.Count - 1; i >= 0; i--)
        {
            PooledItem obstacle = activeObstacles[i];
            if (obstacle == null)
            {
                continue;
            }

            if (obstacle.transform.position.z < 10f)
            {
                activeObstacles.RemoveAt(i);
                PoolManager.Instance.ReturnUsingMarker(obstacle);
            }
        }
    }

    private void EnsurePools()
    {
        if (poolsReady)
        {
            return;
        }

        PoolManager.Instance.RegisterFactory("segment", CreateRoadSegment, warmSegmentCount + 2);
        PoolManager.Instance.RegisterFactory("obstacle", CreateObstacle, 18);
        PoolManager.Instance.RegisterFactory("coin", CreateCoin, 36);
        PoolManager.Instance.RegisterFactory("prop", CreateSideProp, 14);

        poolsReady = true;
    }

    private void SpawnSegment(float z)
    {
        GameObject segObj = PoolManager.Instance.GetFromPool("segment", new Vector3(0f, 0f, z), Quaternion.identity, worldRoot);
        if (segObj == null)
        {
            return;
        }

        PooledItem marker = segObj.GetComponent<PooledItem>();
        activeSegments.Add(marker);

        // תוכן פרוצדורלי בכל מקטע
        SpawnLaneContent(z + segmentLength * 0.45f);
        SpawnProps(z + segmentLength * 0.5f);
    }

    private void SpawnLaneContent(float z)
    {
        float difficulty01 = 0f;
        if (GameManager.Instance != null)
        {
            difficulty01 = GameManager.Instance.Difficulty01;
        }

        float dynamicObstacleChance = Mathf.Lerp(obstacleChance, Mathf.Min(0.78f, obstacleChance + 0.25f), difficulty01);
        float dynamicCoinChance = Mathf.Lerp(coinChance, Mathf.Max(0.25f, coinChance - 0.25f), difficulty01);

        for (int lane = -1; lane <= 1; lane++)
        {
            float laneX = lane * laneWidth;

            bool placeObstacle = Random.value < dynamicObstacleChance;
            bool placeCoin = !placeObstacle && Random.value < dynamicCoinChance;

            if (placeObstacle)
            {
                SpawnObstacle(laneX, z + Random.Range(-3f, 3f));
            }
            else if (placeCoin)
            {
                SpawnCoinLine(laneX, z + Random.Range(-2f, 2f));
            }
        }
    }

    private void SpawnObstacle(float x, float z)
    {
        GameObject obstacle = PoolManager.Instance.GetFromPool("obstacle", new Vector3(x, 0.55f, z), Quaternion.identity, worldRoot);
        if (obstacle == null)
        {
            return;
        }

        PooledItem marker = obstacle.GetComponent<PooledItem>();
        activeObstacles.Add(marker);
    }

    private void SpawnCoinLine(float x, float startZ)
    {
        int count = Random.Range(2, 5);
        for (int i = 0; i < count; i++)
        {
            GameObject coin = PoolManager.Instance.GetFromPool("coin", new Vector3(x, 1f + (i % 2) * 0.2f, startZ + i * 1.25f), Quaternion.identity, worldRoot);
            if (coin == null)
            {
                continue;
            }

            PooledItem marker = coin.GetComponent<PooledItem>();
            activeCoins.Add(marker);
        }
    }

    private void SpawnProps(float z)
    {
        for (int i = 0; i < 2; i++)
        {
            float side = i == 0 ? -1f : 1f;
            float x = side * (laneWidth * 2.4f);
            GameObject prop = PoolManager.Instance.GetFromPool("prop", new Vector3(x, 0.6f, z + Random.Range(-2f, 2f)), Quaternion.identity, worldRoot);
            if (prop == null)
            {
                continue;
            }

            PooledItem marker = prop.GetComponent<PooledItem>();
            activeProps.Add(marker);
        }
    }

    private void MoveAndRecycle(List<PooledItem> items, float deltaZ, string key)
    {
        for (int i = items.Count - 1; i >= 0; i--)
        {
            PooledItem item = items[i];
            if (item == null)
            {
                items.RemoveAt(i);
                continue;
            }

            Vector3 pos = item.transform.position;
            pos.z -= deltaZ;
            item.transform.position = pos;

            if (pos.z < despawnZ)
            {
                items.RemoveAt(i);
                PoolManager.Instance.ReturnToPool(key, item.gameObject);
            }
        }
    }

    private void FillMissingSegments()
    {
        float farthest = -999f;
        for (int i = 0; i < activeSegments.Count; i++)
        {
            if (activeSegments[i] != null)
            {
                farthest = Mathf.Max(farthest, activeSegments[i].transform.position.z);
            }
        }

        if (farthest < segmentLength * (warmSegmentCount - 2))
        {
            SpawnSegment(spawnCursorZ);
            spawnCursorZ += segmentLength;
        }
    }

    private void ReturnAll(List<PooledItem> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] != null)
            {
                PoolManager.Instance.ReturnUsingMarker(list[i]);
            }
        }

        list.Clear();
    }

    private void EnsureWorldRoot()
    {
        if (worldRoot != null)
        {
            return;
        }

        GameObject root = GameObject.Find("WorldRoot");
        if (root == null)
        {
            root = new GameObject("WorldRoot");
        }

        worldRoot = root.transform;
    }

    private void EnsureMaterials()
    {
        if (roadMat == null)
        {
            roadMat = CreateLitMaterial(new Color(0.19f, 0.22f, 0.28f));
            obstacleMat = CreateLitMaterial(new Color(1f, 0.33f, 0.42f));
            coinMat = CreateLitMaterial(new Color(1f, 0.9f, 0.2f));
            propMat = CreateLitMaterial(new Color(0.39f, 0.78f, 1f));
        }
    }

    private Material CreateLitMaterial(Color color)
    {
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = color;
        return mat;
    }

    private GameObject CreateRoadSegment()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "RoadSegment";
        go.transform.localScale = new Vector3(laneWidth * 3.4f, 1f, segmentLength);
        go.transform.position = Vector3.zero;
        go.tag = "Ground";

        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = roadMat;
        }

        return go;
    }

    private GameObject CreateObstacle()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Obstacle";
        go.transform.localScale = new Vector3(1f, 1.1f, 1f);
        go.tag = "Obstacle";

        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = obstacleMat;
        }

        go.AddComponent<Obstacle>();
        return go;
    }

    private GameObject CreateCoin()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Coin";
        go.transform.localScale = new Vector3(0.45f, 0.45f, 0.14f);
        go.tag = "Coin";

        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = coinMat;
        }

        Collider col = go.GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        if (go.GetComponent<Coin>() == null)
        {
            go.AddComponent<Coin>();
        }

        if (go.GetComponent<RuntimeRotator>() == null)
        {
            go.AddComponent<RuntimeRotator>();
        }

        return go;
    }

    private GameObject CreateSideProp()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "SideProp";
        go.transform.localScale = new Vector3(0.5f, Random.Range(0.8f, 1.8f), 0.5f);

        Collider col = go.GetComponent<Collider>();
        if (col != null)
        {
            Destroy(col);
        }

        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = propMat;
        }

        return go;
    }
}
